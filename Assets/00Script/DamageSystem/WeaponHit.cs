using System.Collections.Generic;
using UnityEngine;

// Gây sát thương từ vũ khí của player lên địch: đánh một mục tiêu hoặc cả vùng tròn
public static class WeaponHit
{
    // Mảng dựng sẵn để OverlapCircle không cấp phát mỗi lần
    static readonly Collider2D[] _overlapBuffer = new Collider2D[256];
    static readonly List<DamageReceiverControl> _hitThisQuery = new();
    static ContactFilter2D _filter = CreateFilter();

    public static bool IsEnemy(Collider2D collider, out DamageReceiverControl enemy)
    {
        return collider.TryGetComponent(out enemy) && enemy.faction == Faction.Enemy && enemy.Hp > 0;
    }

    // weapon: the weapon credited with the hit, used for the death presentation (GDD R11)
    public static void Deal(DamageReceiverControl enemy, float damage, Vector2 source, float knockback,
        WeaponDefinition weapon)
    {
        Vector2 position = enemy.transform.position;
        enemy.takeDamage(damage, weapon);
        FXManager.Instance.FXSpawner("Blood", position);
        KnockbackReceiver.Push(enemy, position - source, knockback);
    }

    // Sát thương đồng đều cho mọi địch trong vùng, mỗi địch một lần dù có nhiều collider (GDD W02, W03)
    public static int DealArea(Vector2 center, float radius, float damage, float knockback, WeaponDefinition weapon)
    {
        int found = Physics2D.OverlapCircle(center, radius, _filter, _overlapBuffer);
        _hitThisQuery.Clear();
        for (int i = 0; i < found; i++)
        {
            if (!IsEnemy(_overlapBuffer[i], out DamageReceiverControl enemy)) continue;
            if (_hitThisQuery.Contains(enemy)) continue;
            _hitThisQuery.Add(enemy);
            Deal(enemy, damage, center, knockback, weapon);
        }
        return _hitThisQuery.Count;
    }

    static ContactFilter2D CreateFilter()
    {
        ContactFilter2D filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
        return filter;
    }
}
