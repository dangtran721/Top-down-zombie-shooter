using System.Collections.Generic;
using UnityEngine;

// W02 Fireball: mỗi lượt bắn N quả về N địch gần nhất (P27 Provisional)
public class FireballWeapon : SubWeaponBehaviour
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
        float range = Runtime.Definition.TargetRange;
        EnemyRegistry.FindNearest(origin, range, count, _targets);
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
                this.Launch(origin, target - origin, range);
            }
        }
    }

    void Launch(Vector2 origin, Vector2 direction, float range)
    {
        FireballProjectile prefab = CombatPrefabLibrary.Get(library => library.Fireball, "Fireball");
        if (prefab == null) return;
        GameObject projectile = ObjectPooling.Instant.GetObjects(prefab.gameObject);
        projectile.transform.position = origin;
        projectile.GetComponent<FireballProjectile>().Setup(Runtime.Definition, Owner, direction,
            Runtime.Get(StatType.Damage),
            Runtime.Get(StatType.ProjectileSpeed),
            range,
            Runtime.Get(StatType.Area),
            Runtime.Get(StatType.Knockback));
        projectile.SetActive(true);
    }
}
