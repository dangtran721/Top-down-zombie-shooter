using System.Collections.Generic;
using UnityEngine;

// W05 Erasing Hand (GDD R14): each attack picks random enemies inside Targeting Range, never the same enemy twice
// in one attack; hands = Projectile Count, fewer when there are fewer targets. A hand appears on its target,
// follows it and deals damage once at impact. No target in range: the attack waits and is not used up (WPN-6)
public class ErasingHandWeapon : SubWeaponBehaviour
{
    readonly List<DamageReceiverControl> _candidates = new();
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
        float range = Runtime.Get(StatType.TargetRange);
        EnemyRegistry.CollectInRange(origin, range, _candidates);
        if (_candidates.Count == 0)
        {
            _timer.HoldReady(interval);
            return;
        }

        int attacks = _timer.Consume(interval);
        for (int i = 0; i < attacks; i++)
        {
            if (i > 0) EnemyRegistry.CollectInRange(origin, range, _candidates);
            this.Attack();
        }
    }

    // Range is only checked here; a target that walks out of range afterwards is still followed and erased
    void Attack()
    {
        ErasingHand prefab = CombatPrefabLibrary.Instance != null ? CombatPrefabLibrary.Instance.ErasingHand : null;
        if (prefab == null)
        {
            if (!_hasWarnedMissingPrefab)
            {
                _hasWarnedMissingPrefab = true;
                Debug.LogError("[ErasingHandWeapon] Missing Erasing Hand prefab in CombatPrefabLibrary");
            }
            return;
        }

        int hands = Mathf.Min(Runtime.GetProjectileCount(), _candidates.Count);
        // Values are taken when the hand appears (GDD P38 provisional)
        float damage = Runtime.Get(StatType.Damage);
        float scale = Runtime.IsPowered ? Runtime.Definition.PoweredVisualScale : 1f;
        for (int i = 0; i < hands; i++)
        {
            int pick = Random.Range(i, _candidates.Count);
            (_candidates[i], _candidates[pick]) = (_candidates[pick], _candidates[i]);
            GameObject hand = ObjectPooling.Instant.GetObjects(prefab.gameObject);
            hand.GetComponent<ErasingHand>().Begin(Runtime.Definition, _candidates[i], damage,
                Runtime.Definition.ImpactDelay, scale);
        }
    }
}
