using System.Collections.Generic;
using UnityEngine;

// W06 Water Balloon (GDD P48, WS08): each balloon lands on the densest enemy cluster inside Targeting Range. Every
// valid enemy position is a candidate landing point, scored by the enemies inside the real Explosion Radius; ties go
// to the point nearer the Hero. More balloons prefer separate clusters (centers at least two radii apart); with no
// separate cluster left, the extra balloon lands on the densest cluster again and its damage stacks.
// No enemy in range: the attack waits and is not used up (WPN-6).
// Cost: O(candidates × enemies near them) per balloon, once per Attack Interval (TDD 5-WEAPON)
public class WaterBalloonWeapon : SubWeaponBehaviour
{
    // Flight time at base Projectile Speed (GDD P48 provisional); Projectile Speed divides it
    const float k_BaseFlightSeconds = 0.8f;

    readonly List<DamageReceiverControl> _nearby = new();
    readonly List<Vector2> _landings = new();
    AttackTimer _timer;
    bool _hasWarnedMissingPrefab;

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
        // Area raises the Explosion Radius only, never the Targeting Range (GDD P48)
        float range = Runtime.Definition.TargetRange;
        float radius = Runtime.Get(StatType.Area);
        // Enemies up to one radius outside the range still count for a cluster at its edge
        EnemyRegistry.CollectInRange(origin, range + radius, _nearby);
        if (!this.HasTarget(origin, range))
        {
            _timer.HoldReady(interval);
            return;
        }

        int attacks = _timer.Consume(interval);
        for (int i = 0; i < attacks; i++)
        {
            if (i > 0) EnemyRegistry.CollectInRange(origin, range + radius, _nearby);
            this.Attack(origin, range, radius);
        }
    }

    bool HasTarget(Vector2 origin, float range)
    {
        float rangeSqr = range * range;
        for (int i = 0; i < _nearby.Count; i++)
        {
            if (((Vector2)_nearby[i].transform.position - origin).sqrMagnitude <= rangeSqr) return true;
        }
        return false;
    }

    void Attack(Vector2 origin, float range, float radius)
    {
        WaterBalloon prefab = CombatPrefabLibrary.Instance != null ? CombatPrefabLibrary.Instance.WaterBalloon : null;
        if (prefab == null)
        {
            if (!_hasWarnedMissingPrefab)
            {
                _hasWarnedMissingPrefab = true;
                Debug.LogError("[WaterBalloonWeapon] Missing Water Balloon prefab in CombatPrefabLibrary");
            }
            return;
        }

        this.PickLandings(origin, range, radius, Runtime.GetProjectileCount());
        // Values are taken when the balloon is thrown (GDD WS06)
        float damage = Runtime.Get(StatType.Damage);
        float knockback = Runtime.Get(StatType.Knockback);
        float flight = k_BaseFlightSeconds / Mathf.Max(0.01f, Runtime.Get(StatType.ProjectileSpeed));
        float scale = Runtime.IsPowered ? Runtime.Definition.PoweredVisualScale : 1f;
        for (int i = 0; i < _landings.Count; i++)
        {
            GameObject balloon = ObjectPooling.Instant.GetObjects(prefab.gameObject);
            balloon.GetComponent<WaterBalloon>().Launch(Runtime.Definition, Owner, origin, _landings[i], flight,
                damage, radius, knockback, scale);
        }
    }

    void PickLandings(Vector2 origin, float range, float radius, int count)
    {
        _landings.Clear();
        for (int i = 0; i < count; i++)
        {
            // No separate cluster left: land on the densest cluster again (GDD WS08)
            Vector2 landing = this.TryPickSeparate(origin, range, radius, out Vector2 best) ? best : _landings[0];
            _landings.Add(landing);
        }
    }

    // Densest candidate at least two radii from every landing already picked, so blasts do not overlap
    bool TryPickSeparate(Vector2 origin, float range, float radius, out Vector2 best)
    {
        float rangeSqr = range * range;
        float radiusSqr = radius * radius;
        float spacingSqr = 4f * radiusSqr;
        int bestCount = 0;
        float bestDistanceSqr = float.MaxValue;
        best = origin;
        for (int i = 0; i < _nearby.Count; i++)
        {
            Vector2 candidate = _nearby[i].transform.position;
            float distanceSqr = (candidate - origin).sqrMagnitude;
            if (distanceSqr > rangeSqr || this.IsNearLanding(candidate, spacingSqr)) continue;

            int count = 0;
            for (int j = 0; j < _nearby.Count; j++)
            {
                if (((Vector2)_nearby[j].transform.position - candidate).sqrMagnitude <= radiusSqr) count++;
            }
            if (count < bestCount || (count == bestCount && distanceSqr >= bestDistanceSqr)) continue;
            bestCount = count;
            bestDistanceSqr = distanceSqr;
            best = candidate;
        }
        return bestCount > 0;
    }

    bool IsNearLanding(Vector2 point, float spacingSqr)
    {
        for (int i = 0; i < _landings.Count; i++)
        {
            if ((point - _landings[i]).sqrMagnitude < spacingSqr) return true;
        }
        return false;
    }
}
