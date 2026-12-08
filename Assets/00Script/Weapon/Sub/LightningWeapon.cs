using System.Collections.Generic;
using UnityEngine;

// W04 Lightning: đánh địch gần player nhất trong Targeting Range rồi truyền sang địch kế tiếp, không trùng
// trong một chuỗi; dừng khi đủ Chain Count hoặc hết mục tiêu (GDD W04). Địch kế tiếp: địch chưa bị đánh
// gần địch vừa bị đánh nhất, trong Chain Range (Provisional). Không giảm sát thương qua mỗi lần truyền (P39)
public class LightningWeapon : SubWeaponBehaviour
{
    const float k_BoltSeconds = 0.12f;

    readonly HashSet<DamageReceiverControl> _hitInChain = new();
    AttackTimer _timer;

    protected override void OnInit()
    {
        _timer.SetReady(Runtime.GetInterval());
    }

    void Update()
    {
        float interval = Runtime.GetInterval();
        _timer.Advance(Time.deltaTime);
        if (!_timer.IsReady(interval)) return;

        Vector2 origin = Owner.position;
        if (EnemyRegistry.FindNearest(origin, Runtime.Definition.TargetRange) == null)
        {
            _timer.HoldReady(interval);
            return;
        }

        int strikes = _timer.Consume(interval);
        for (int i = 0; i < strikes; i++)
        {
            this.Strike(origin);
        }
    }

    void Strike(Vector2 origin)
    {
        DamageReceiverControl target = EnemyRegistry.FindNearest(origin, Runtime.Definition.TargetRange);
        if (target == null) return;

        float damage = Runtime.Get(StatType.Damage);
        float knockback = Runtime.Get(StatType.Knockback);
        float chainRange = Runtime.Get(StatType.ChainRange);
        int jumpsLeft = Runtime.GetCount(StatType.ChainCount);
        Color color = Runtime.Definition.PlaceholderColor;

        _hitInChain.Clear();
        Vector2 from = origin;
        while (target != null)
        {
            // Lấy vị trí trước khi gây sát thương vì địch chết sẽ bị tắt
            Vector2 position = target.transform.position;
            _hitInChain.Add(target);
            Placeholder.ShowBolt(from, position, color, k_BoltSeconds);
            WeaponHit.Deal(target, damage, from, knockback, Runtime.Definition);

            if (jumpsLeft <= 0) break;
            jumpsLeft--;
            from = position;
            target = EnemyRegistry.FindNearest(position, chainRange, _hitInChain);
        }
    }
}
