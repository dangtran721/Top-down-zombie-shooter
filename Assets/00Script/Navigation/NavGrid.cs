using UnityEngine;

// Lưới điều hướng của một map và flow field tới player (GDD NAV-2, NAV-3; TDD 6-NAV).
// BFS 8 hướng từ ô của player, không cắt góc qua vật cản; mảng dựng sẵn nên tính lại không cấp phát
public class NavGrid
{
    const int k_Unreached = int.MaxValue;

    static readonly Vector2Int[] _neighbours =
    {
        new(1, 0), new(-1, 0), new(0, 1), new(0, -1),
        new(1, 1), new(1, -1), new(-1, 1), new(-1, -1),
    };

    readonly bool[] _blocked;
    readonly int[] _distance;
    readonly Vector2[] _direction;
    readonly int[] _queue;

    public Vector2 Origin { get; }
    public float CellSize { get; }
    public int Width { get; }
    public int Height { get; }

    public NavGrid(Bounds bounds, float cellSize)
    {
        CellSize = cellSize;
        Origin = bounds.min;
        Width = Mathf.Max(1, Mathf.CeilToInt(bounds.size.x / cellSize));
        Height = Mathf.Max(1, Mathf.CeilToInt(bounds.size.y / cellSize));
        int count = Width * Height;
        _blocked = new bool[count];
        _distance = new int[count];
        _direction = new Vector2[count];
        _queue = new int[count];
    }

    public bool IsInside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
    public bool IsBlocked(int x, int y) => !IsInside(x, y) || _blocked[y * Width + x];
    public int GetDistance(int x, int y) => IsInside(x, y) ? _distance[y * Width + x] : k_Unreached;
    public bool IsReachable(int x, int y) => this.GetDistance(x, y) != k_Unreached;

    public void SetBlocked(int x, int y, bool blocked)
    {
        if (IsInside(x, y)) _blocked[y * Width + x] = blocked;
    }

    public Vector2Int WorldToCell(Vector2 position)
    {
        Vector2 local = (position - Origin) / CellSize;
        return new Vector2Int(Mathf.FloorToInt(local.x), Mathf.FloorToInt(local.y));
    }

    public Vector2 CellToWorld(int x, int y)
    {
        return Origin + new Vector2((x + 0.5f) * CellSize, (y + 0.5f) * CellSize);
    }

    public Vector2 GetDirection(Vector2Int cell)
    {
        return IsInside(cell.x, cell.y) ? _direction[cell.y * Width + cell.x] : Vector2.zero;
    }

    // Đánh dấu các ô từ start không tới được là vật cản, để không còn vùng kín an toàn (GDD MAP-2)
    public void BlockUnreachable(Vector2Int start)
    {
        this.Compute(start);
        for (int i = 0; i < _blocked.Length; i++)
        {
            if (!_blocked[i] && _distance[i] == k_Unreached) _blocked[i] = true;
        }
    }

    // Flow field: mỗi ô trỏ về ô kề có khoảng cách nhỏ nhất tới target
    public void Compute(Vector2Int target)
    {
        for (int i = 0; i < _distance.Length; i++)
        {
            _distance[i] = k_Unreached;
            _direction[i] = Vector2.zero;
        }
        if (IsBlocked(target.x, target.y)) return;

        int head = 0;
        int tail = 0;
        int targetIndex = target.y * Width + target.x;
        _distance[targetIndex] = 0;
        _queue[tail++] = targetIndex;
        while (head < tail)
        {
            int index = _queue[head++];
            int x = index % Width;
            int y = index / Width;
            for (int n = 0; n < _neighbours.Length; n++)
            {
                int nx = x + _neighbours[n].x;
                int ny = y + _neighbours[n].y;
                if (!this.CanStep(x, y, nx, ny)) continue;
                int next = ny * Width + nx;
                if (_distance[next] != k_Unreached) continue;
                _distance[next] = _distance[index] + 1;
                _queue[tail++] = next;
            }
        }

        for (int index = 0; index < _distance.Length; index++)
        {
            if (_distance[index] == k_Unreached || _distance[index] == 0) continue;
            this.PointDownhill(index);
        }
    }

    void PointDownhill(int index)
    {
        int x = index % Width;
        int y = index / Width;
        int best = _distance[index];
        Vector2 direction = Vector2.zero;
        for (int n = 0; n < _neighbours.Length; n++)
        {
            int nx = x + _neighbours[n].x;
            int ny = y + _neighbours[n].y;
            if (!this.CanStep(x, y, nx, ny)) continue;
            int distance = _distance[ny * Width + nx];
            if (distance < best)
            {
                best = distance;
                direction = new Vector2(_neighbours[n].x, _neighbours[n].y);
            }
        }
        _direction[index] = direction.normalized;
    }

    // Đi chéo chỉ khi cả hai ô cạnh đều trống, để quái không cắt góc vật cản
    bool CanStep(int x, int y, int nx, int ny)
    {
        if (IsBlocked(nx, ny)) return false;
        if (nx != x && ny != y) return !IsBlocked(nx, y) && !IsBlocked(x, ny);
        return true;
    }
}
