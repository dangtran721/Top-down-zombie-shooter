using System.Collections.Generic;
using UnityEngine;

// Danh sách địch đang active, cho vũ khí tự nhắm tìm mục tiêu gần nhất (GDD WPN-6, TDD 6-QUERY).
// Duyệt tuyến tính: N ≤ 300 và vài lần tìm mỗi giây; đổi sang spatial hash khi số đo cần
public static class EnemyRegistry
{
    static readonly List<DamageReceiverControl> _enemies = new();

    public static int Count => _enemies.Count;

    public static void Register(DamageReceiverControl enemy)
    {
        if (!_enemies.Contains(enemy)) _enemies.Add(enemy);
    }

    public static void Unregister(DamageReceiverControl enemy)
    {
        _enemies.Remove(enemy);
    }

    // Every living enemy within range, in registry order (W05 picks random targets from it)
    public static void CollectInRange(Vector2 origin, float range, List<DamageReceiverControl> results)
    {
        results.Clear();
        float rangeSqr = range * range;
        for (int i = 0; i < _enemies.Count; i++)
        {
            DamageReceiverControl enemy = _enemies[i];
            if (enemy == null || enemy.Hp <= 0) continue;
            if (((Vector2)enemy.transform.position - origin).sqrMagnitude <= rangeSqr) results.Add(enemy);
        }
    }

    public static DamageReceiverControl FindNearest(Vector2 origin, float range)
    {
        DamageReceiverControl nearest = null;
        float bestSqr = range * range;
        for (int i = 0; i < _enemies.Count; i++)
        {
            DamageReceiverControl enemy = _enemies[i];
            if (enemy == null || enemy.Hp <= 0) continue;
            float sqr = ((Vector2)enemy.transform.position - origin).sqrMagnitude;
            if (sqr <= bestSqr)
            {
                bestSqr = sqr;
                nearest = enemy;
            }
        }
        return nearest;
    }

    // Địch gần nhất không nằm trong exclude (Lightning chọn mục tiêu truyền kế tiếp, GDD W04)
    public static DamageReceiverControl FindNearest(Vector2 origin, float range,
        HashSet<DamageReceiverControl> exclude)
    {
        DamageReceiverControl nearest = null;
        float bestSqr = range * range;
        for (int i = 0; i < _enemies.Count; i++)
        {
            DamageReceiverControl enemy = _enemies[i];
            if (enemy == null || enemy.Hp <= 0 || exclude.Contains(enemy)) continue;
            float sqr = ((Vector2)enemy.transform.position - origin).sqrMagnitude;
            if (sqr <= bestSqr)
            {
                bestSqr = sqr;
                nearest = enemy;
            }
        }
        return nearest;
    }

    // Lấy tối đa count địch gần nhất trong tầm, gần trước; results được xóa trước khi điền
    public static void FindNearest(Vector2 origin, float range, int count, List<DamageReceiverControl> results)
    {
        results.Clear();
        float rangeSqr = range * range;
        for (int i = 0; i < _enemies.Count; i++)
        {
            DamageReceiverControl enemy = _enemies[i];
            if (enemy == null || enemy.Hp <= 0) continue;
            float sqr = ((Vector2)enemy.transform.position - origin).sqrMagnitude;
            if (sqr > rangeSqr) continue;

            int index = results.Count;
            while (index > 0 && SqrDistance(results[index - 1], origin) > sqr)
            {
                index--;
            }
            if (index >= count) continue;
            results.Insert(index, enemy);
            if (results.Count > count) results.RemoveAt(results.Count - 1);
        }
    }

    static float SqrDistance(DamageReceiverControl enemy, Vector2 origin)
    {
        return ((Vector2)enemy.transform.position - origin).sqrMagnitude;
    }
}
