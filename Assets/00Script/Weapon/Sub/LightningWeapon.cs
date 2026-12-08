using System.Collections.Generic;
using UnityEngine;

// W04 Lightning: đánh địch gần player nhất trong Targeting Range rồi truyền sang địch kế tiếp, không trùng
// trong một chuỗi; dừng khi đủ Chain Count hoặc hết mục tiêu (GDD W04). Địch kế tiếp: địch chưa bị đánh
// gần địch vừa bị đánh nhất, trong Chain Range (R17). Không giảm sát thương qua mỗi lần truyền (WS04).
// A target behind a wall thicker than MaxWallThickness along the line is out of sight and skipped (GDD WPN-8, R18)
public class LightningWeapon : SubWeaponBehaviour
{
    const float k_BoltSeconds = 0.12f;

    readonly HashSet<DamageReceiverControl> _hitInChain = new();
    readonly List<DamageReceiverControl> _candidates = new();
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
        _hitInChain.Clear();
        if (this.FindNearestInSight(origin, Runtime.Definition.TargetRange) == null)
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
        _hitInChain.Clear();
        DamageReceiverControl target = this.FindNearestInSight(origin, Runtime.Definition.TargetRange);
        if (target == null) return;

        float damage = Runtime.Get(StatType.Damage);
        float knockback = Runtime.Get(StatType.Knockback);
        float chainRange = Runtime.Get(StatType.ChainRange);
        int jumpsLeft = Runtime.GetCount(StatType.ChainCount);
        Color color = Runtime.Definition.PlaceholderColor;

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
            target = this.FindNearestInSight(position, chainRange);
        }
    }

    // Nearest enemy not yet hit in this chain whose line from origin is not blocked by a thick wall.
    // Candidates are tested nearest first, so the line check usually runs once or twice
    DamageReceiverControl FindNearestInSight(Vector2 origin, float range)
    {
        EnemyRegistry.CollectInRange(origin, range, _candidates);
        float maxWall = Runtime.Definition.MaxWallThickness;
        while (_candidates.Count > 0)
        {
            int nearest = -1;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < _candidates.Count; i++)
            {
                if (_hitInChain.Contains(_candidates[i])) continue;
                float sqr = ((Vector2)_candidates[i].transform.position - origin).sqrMagnitude;
                if (sqr >= bestSqr) continue;
                bestSqr = sqr;
                nearest = i;
            }
            if (nearest < 0) return null;

            DamageReceiverControl candidate = _candidates[nearest];
            if (float.IsPositiveInfinity(maxWall)
                || ObstacleSight.ThicknessBetween(origin, candidate.transform.position) <= maxWall)
            {
                return candidate;
            }
            _candidates[nearest] = _candidates[_candidates.Count - 1];
            _candidates.RemoveAt(_candidates.Count - 1);
        }
        return null;
    }
}
