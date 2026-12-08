using System.Collections.Generic;
using UnityEngine;

// W01 Boomerang: nhắm địch gần nhất, mỗi lượt phóng N boomerang vào N địch gần nhất (P27 Provisional)
public class BoomerangWeapon : SubWeaponBehaviour
{
    readonly List<DamageReceiverControl> _targets = new();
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
        int count = Runtime.GetProjectileCount();
        EnemyRegistry.FindNearest(origin, Runtime.Definition.TargetRange, count, _targets);
        if (_targets.Count == 0)
        {
            _timer.HoldReady(interval);
            return;
        }

        int volleys = _timer.Consume(interval);
        for (int volley = 0; volley < volleys; volley++)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 target = _targets[i % _targets.Count].transform.position;
                this.Launch(origin, target - origin);
            }
        }
    }

    void Launch(Vector2 origin, Vector2 direction)
    {
        BoomerangProjectile prefab = CombatPrefabLibrary.Get(library => library.Boomerang, "Boomerang");
        if (prefab == null) return;
        GameObject projectile = ObjectPooling.Instant.GetObjects(prefab.gameObject);
        projectile.transform.position = origin;
        projectile.GetComponent<BoomerangProjectile>().Setup(Runtime.Definition, Owner, direction,
            Runtime.Get(StatType.Damage),
            Runtime.Get(StatType.ProjectileSpeed),
            Runtime.Get(StatType.TravelDistance),
            Runtime.Get(StatType.Knockback));
        projectile.SetActive(true);
    }
}
