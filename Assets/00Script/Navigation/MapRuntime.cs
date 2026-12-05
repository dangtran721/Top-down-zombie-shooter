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
    NavGrid _grid;
    Transform _player;
    Vector2Int _lastPlayerCell = new(int.MinValue, int.MinValue);
    float _recomputeTimer;

    public static MapRuntime Active { get; private set; }

    public string MapId { get; private set; }
    public Bounds Bounds { get; private set; }
    public IReadOnlyList<Collider2D> ObstacleColliders => _obstacleColliders;

    public static MapRuntime Create(Transform mapRoot, Transform player, Bounds bounds, string mapId)
    {
        MapRuntime map = mapRoot.gameObject.AddComponent<MapRuntime>();
        map.Setup(player, bounds, mapId);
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
        Vector3 min = Bounds.min;
        Vector3 max = Bounds.max;
        position.x = Mathf.Clamp(position.x, min.x + k_CellSize * 0.5f, max.x - k_CellSize * 0.5f);
        position.y = Mathf.Clamp(position.y, min.y + k_CellSize * 0.5f, max.y - k_CellSize * 0.5f);

        Vector2Int cell = _grid.WorldToCell(position);
        if (!_grid.IsBlocked(cell.x, cell.y)) return position;
        for (int radius = 1; radius <= k_SpawnSearchRadius; radius++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (Mathf.Abs(dx) != radius && Mathf.Abs(dy) != radius) continue;
                    if (!_grid.IsBlocked(cell.x + dx, cell.y + dy)) return _grid.CellToWorld(cell.x + dx, cell.y + dy);
                }
            }
        }
        return position;
    }

    void Setup(Transform player, Bounds bounds, string mapId)
    {
        Active = this;
        _player = player;
        Bounds = bounds;
        MapId = mapId;
        _grid = new NavGrid(bounds, k_CellSize);
        Vector2Int spawnCell = _grid.WorldToCell(player.position);

        Obstacle[] authored = this.GetComponentsInChildren<Obstacle>();
        if (authored.Length > 0)
        {
            this.MarkAuthored(authored);
            _grid.BlockUnreachable(spawnCell);
            return;
        }

        PlaceholderObstacleLayout.Generate(_grid, mapId, player.position);
        _grid.BlockUnreachable(spawnCell);
        this.BuildPlaceholderObstacles(PlaceholderObstacleLayout.GetColor(mapId));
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
        GameObject obstacle = new("Obstacle");
        obstacle.transform.SetParent(parent, true);
        obstacle.transform.position = (left + right) * 0.5f;
        obstacle.transform.localScale = new Vector3((toX - fromX + 1) * k_CellSize, k_CellSize, 1f);

        SpriteRenderer renderer = obstacle.AddComponent<SpriteRenderer>();
        renderer.sprite = Placeholder.Square;
        renderer.color = color;
        renderer.sortingOrder = k_ObstacleSortingOrder;

        BoxCollider2D collider = obstacle.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
        obstacle.AddComponent<Obstacle>();
        _obstacleColliders.Add(collider);
    }
}
