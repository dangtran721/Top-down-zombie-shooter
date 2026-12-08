using System.Collections.Generic;
using UnityEngine;

// Trạng thái map của lượt: Map ID, biên, vật cản, flow field tới player (GDD MAP, NAV; TDD 6-NAV).
// Thêm lúc chạy lên gốc map prefab nên bị hủy cùng map. Map chưa có Obstacle thì dựng vật cản placeholder
public class MapRuntime : MonoBehaviour
{
    const float k_CellSize = 1f;
    // Tính lại flow field theo chu kỳ hoặc khi player đổi ô (PERF-PATHFINDING)
    const float k_RecomputeInterval = 0.2f;
    const int k_SpawnSearchRadius = 6;
    const int k_ObstacleSortingOrder = 3;

    readonly List<Collider2D> _obstacleColliders = new();
    readonly List<Vector2Int> _riverCells = new();
    readonly List<Vector2> _bossGates = new();
    NavGrid _grid;
    Transform _player;
    Vector2Int _lastPlayerCell = new(int.MinValue, int.MinValue);
    float _recomputeTimer;

    public static MapRuntime Active { get; private set; }

    public string MapId { get; private set; }
    public Bounds Bounds { get; private set; }
    public IReadOnlyList<Collider2D> ObstacleColliders => _obstacleColliders;
    // Width of the Ink River band inside the map edge; equals the hero's clamp distance (GDD MAP-1, B53)
    public float RiverWidth { get; private set; }
    // Valid Boss Gate positions, checked once at setup (GDD SPW-7)
    public IReadOnlyList<Vector2> BossGates => _bossGates;

    public static MapRuntime Create(Transform mapRoot, Transform player, Bounds bounds, string mapId,
        float riverWidth)
    {
        MapRuntime map = mapRoot.gameObject.AddComponent<MapRuntime>();
        map.Setup(player, bounds, mapId, riverWidth);
        return map;
    }

    void OnDestroy()
    {
        if (Active == this) Active = null;
    }

    void Update()
    {
        if (_player == null) return;
        Vector2Int cell = _grid.WorldToCell(_player.position);
        _recomputeTimer -= Time.deltaTime;
        if (cell == _lastPlayerCell && _recomputeTimer > 0f) return;

        _recomputeTimer = k_RecomputeInterval;
        _lastPlayerCell = cell;
        _grid.Compute(cell);
    }

    // Hướng đi vòng vật cản; false khi đã kề player hoặc không có đường (quái giữ hướng thẳng của mình)
    public bool TryGetDirection(Vector2 position, out Vector2 direction)
    {
        Vector2Int cell = _grid.WorldToCell(position);
        int distance = _grid.GetDistance(cell.x, cell.y);
        direction = _grid.GetDirection(cell);
        return distance > 1 && direction != Vector2.zero;
    }

    // Kẹp vị trí spawn vào trong biên và ra khỏi vật cản (GDD NAV-2, P07 Provisional (b))
    public Vector2 ToValidSpawn(Vector2 position)
    {
        this.TryGetValidSpawn(position, out Vector2 valid);
        return valid;
    }

    // Like ToValidSpawn, but reports when no free cell is near (the caller then skips the spawn, TDD 6-SPAWN)
    public bool TryGetValidSpawn(Vector2 position, out Vector2 valid)
    {
        Vector3 min = Bounds.min;
        Vector3 max = Bounds.max;
        position.x = Mathf.Clamp(position.x, min.x + k_CellSize * 0.5f, max.x - k_CellSize * 0.5f);
        position.y = Mathf.Clamp(position.y, min.y + k_CellSize * 0.5f, max.y - k_CellSize * 0.5f);
        valid = position;

        Vector2Int cell = _grid.WorldToCell(position);
        if (!_grid.IsBlocked(cell.x, cell.y)) return true;
        for (int radius = 1; radius <= k_SpawnSearchRadius; radius++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (Mathf.Abs(dx) != radius && Mathf.Abs(dy) != radius) continue;
                    if (_grid.IsBlocked(cell.x + dx, cell.y + dy)) continue;
                    valid = _grid.CellToWorld(cell.x + dx, cell.y + dy);
                    return true;
                }
            }
        }
        return false;
    }

    // Random Ink River cell inside the camera view, free, reachable by the flow field and within maxDistance of
    // the hero; no minimum distance (GDD SPW-5 River). Reservoir pick, so no allocation
    public bool TryGetRiverSpawn(Rect view, Vector2 hero, float maxDistance, out Vector2 position)
    {
        position = default;
        float maxDistanceSqr = maxDistance * maxDistance;
        int count = 0;
        foreach (Vector2Int cell in _riverCells)
        {
            Vector2 world = _grid.CellToWorld(cell.x, cell.y);
            if (!view.Contains(world) || (world - hero).sqrMagnitude > maxDistanceSqr) continue;
            if (_grid.IsBlocked(cell.x, cell.y) || !_grid.IsReachable(cell.x, cell.y)) continue;
            count++;
            if (Random.Range(0, count) == 0) position = world;
        }
        return count > 0;
    }

    void Setup(Transform player, Bounds bounds, string mapId, float riverWidth)
    {
        Active = this;
        _player = player;
        Bounds = bounds;
        MapId = mapId;
        RiverWidth = Mathf.Max(0f, riverWidth);
        _grid = new NavGrid(bounds, k_CellSize);
        Vector2Int spawnCell = _grid.WorldToCell(player.position);

        Obstacle[] authored = this.GetComponentsInChildren<Obstacle>();
        if (authored.Length > 0)
        {
            this.MarkAuthored(authored);
            _grid.BlockUnreachable(spawnCell);
        }
        else
        {
            int riverCells = Mathf.Max(1, Mathf.CeilToInt(RiverWidth / k_CellSize));
            PlaceholderObstacleLayout.Generate(_grid, mapId, player.position, riverCells);
            _grid.BlockUnreachable(spawnCell);
            this.BuildPlaceholderObstacles(PlaceholderObstacleLayout.GetColor(mapId));
        }
        this.CollectRiverCells();
        this.CollectBossGates();
    }

    // A gate must stand on a free cell the flow field reaches; unreachable cells are already blocked here.
    // Enemies or the hero standing on a gate do not make it invalid (GDD SPW-7)
    void CollectBossGates()
    {
        foreach (BossGate gate in this.GetComponentsInChildren<BossGate>())
        {
            Vector2 position = gate.transform.position;
            Vector2Int cell = _grid.WorldToCell(position);
            if (_grid.IsBlocked(cell.x, cell.y))
            {
                Debug.LogWarning($"[MapRuntime] Boss Gate '{gate.name}' on {MapId} is blocked or unreachable", gate);
                continue;
            }
            _bossGates.Add(position);
        }
    }

    // Ink River R1: free cells outside the hero's clamp rect. Enemies walk there and reach land through the
    // flow field; the hero cannot enter (GDD MAP-1, TDD 6-SPAWN)
    void CollectRiverCells()
    {
        Rect land = Rect.MinMaxRect(Bounds.min.x + RiverWidth, Bounds.min.y + RiverWidth,
            Bounds.max.x - RiverWidth, Bounds.max.y - RiverWidth);
        for (int y = 0; y < _grid.Height; y++)
        {
            for (int x = 0; x < _grid.Width; x++)
            {
                if (_grid.IsBlocked(x, y) || land.Contains(_grid.CellToWorld(x, y))) continue;
                _riverCells.Add(new Vector2Int(x, y));
            }
        }
    }

    void MarkAuthored(Obstacle[] obstacles)
    {
        foreach (Obstacle obstacle in obstacles)
        {
            foreach (Collider2D collider in obstacle.GetComponentsInChildren<Collider2D>())
            {
                if (collider.isTrigger) continue;
                _obstacleColliders.Add(collider);
                Bounds area = collider.bounds;
                Vector2Int from = _grid.WorldToCell(area.min);
                Vector2Int to = _grid.WorldToCell(area.max);
                for (int x = from.x; x <= to.x; x++)
                {
                    for (int y = from.y; y <= to.y; y++)
                    {
                        _grid.SetBlocked(x, y, true);
                    }
                }
            }
        }
    }

    // Gộp các ô vật cản liền nhau theo hàng thành một collider để giảm số collider
    void BuildPlaceholderObstacles(Color color)
    {
        GameObject root = new("PlaceholderObstacles");
        root.transform.SetParent(this.transform, false);
        for (int y = 0; y < _grid.Height; y++)
        {
            int x = 0;
            while (x < _grid.Width)
            {
                if (!_grid.IsBlocked(x, y))
                {
                    x++;
                    continue;
                }
                int start = x;
                while (x < _grid.Width && _grid.IsBlocked(x, y))
                {
                    x++;
                }
                this.CreateObstacle(root.transform, start, x - 1, y, color);
            }
        }
    }

    void CreateObstacle(Transform parent, int fromX, int toX, int y, Color color)
    {
        Vector2 left = _grid.CellToWorld(fromX, y);
        Vector2 right = _grid.CellToWorld(toX, y);
        Obstacle prefab = CombatPrefabLibrary.Get(library => library.PlaceholderObstacle, "PlaceholderObstacle");
        if (prefab == null) return;
        // Unit box (sprite and BoxCollider2D size 1) scaled to the merged row of cells
        Obstacle obstacle = Instantiate(prefab, parent);
        obstacle.transform.position = (left + right) * 0.5f;
        obstacle.transform.localScale = new Vector3((toX - fromX + 1) * k_CellSize, k_CellSize, 1f);

        SpriteRenderer renderer = obstacle.GetComponentInChildren<SpriteRenderer>();
        renderer.color = color;
        renderer.sortingOrder = k_ObstacleSortingOrder;
        _obstacleColliders.Add(obstacle.GetComponent<BoxCollider2D>());
    }
}
