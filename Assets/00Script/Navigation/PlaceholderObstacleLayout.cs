using UnityEngine;

// Vật cản placeholder cho map chưa có vật cản thật. Layout cố định theo Map ID (cùng seed mỗi lượt, không
// random mỗi lượt, GDD MAP-1). Mật độ là giá trị thử (B40); chừa vùng quanh điểm xuất phát và mép map
public static class PlaceholderObstacleLayout
{
    const float k_SpawnClearRadius = 4f;
    const int k_MaxAttempts = 4000;

    public static float GetDensity(string mapId)
    {
        switch (mapId)
        {
            case "jungle":
                return 0.12f;
            case "desert":
                return 0.07f;
            case "dungeon":
                return 0.25f;
            default:
                return 0.1f;
        }
    }

    public static Color GetColor(string mapId)
    {
        switch (mapId)
        {
            case "jungle":
                return new Color(0.2f, 0.45f, 0.2f);
            case "desert":
                return new Color(0.6f, 0.5f, 0.35f);
            default:
                return new Color(0.35f, 0.35f, 0.4f);
        }
    }

    // Đánh dấu ô vật cản lên grid; dựng GameObject sau khi đã chặn các vùng kín (MapRuntime).
    // edgeMarginCells keeps obstacles out of the Ink River band along the map edge (TDD 6-SPAWN)
    public static void Generate(NavGrid grid, string mapId, Vector2 spawn, int edgeMarginCells)
    {
        // Map quá nhỏ thì không đặt vật cản
        if (grid.Width < edgeMarginCells * 2 + 3 || grid.Height < edgeMarginCells * 2 + 3) return;
        System.Random random = new(GetSeed(mapId));
        int total = grid.Width * grid.Height;
        int target = Mathf.RoundToInt(total * GetDensity(mapId));
        int blocked = 0;
        for (int attempt = 0; attempt < k_MaxAttempts && blocked < target; attempt++)
        {
            int width = random.Next(1, 3);
            int height = random.Next(1, 3);
            int x = random.Next(edgeMarginCells, grid.Width - edgeMarginCells - width);
            int y = random.Next(edgeMarginCells, grid.Height - edgeMarginCells - height);
            if (!CanPlace(grid, x, y, width, height, spawn)) continue;

            for (int dx = 0; dx < width; dx++)
            {
                for (int dy = 0; dy < height; dy++)
                {
                    grid.SetBlocked(x + dx, y + dy, true);
                    blocked++;
                }
            }
        }
    }

    // Không đặt sát vật cản khác (chừa một ô) để luôn có lối đi; không đặt gần điểm xuất phát
    static bool CanPlace(NavGrid grid, int x, int y, int width, int height, Vector2 spawn)
    {
        for (int dx = -1; dx <= width; dx++)
        {
            for (int dy = -1; dy <= height; dy++)
            {
                if (grid.IsInside(x + dx, y + dy) && grid.IsBlocked(x + dx, y + dy)) return false;
            }
        }
        Vector2 center = grid.CellToWorld(x, y) + new Vector2(width - 1, height - 1) * grid.CellSize * 0.5f;
        return (center - spawn).sqrMagnitude > k_SpawnClearRadius * k_SpawnClearRadius;
    }

    // Seed ổn định giữa các lần chạy (string.GetHashCode không ổn định giữa các nền tảng)
    static int GetSeed(string mapId)
    {
        int seed = 17;
        foreach (char c in mapId)
        {
            seed = seed * 31 + c;
        }
        return seed;
    }
}
