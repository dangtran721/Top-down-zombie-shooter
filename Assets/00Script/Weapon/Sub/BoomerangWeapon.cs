using UnityEngine;

// W01 Splash Boomerang: every attack sends all Projectile Count boomerangs at the single nearest enemy in range
// (GDD WR04, replaces the old N nearest targets)
public class BoomerangWeapon : SubWeaponBehaviour
{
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
        DamageReceiverControl nearest = EnemyRegistry.FindNearest(origin, Runtime.Definition.TargetRange);
        if (nearest == null)
        {
            _timer.HoldReady(interval);
            return;
        }

        int volleys = _timer.Consume(interval);
        for (int volley = 0; volley < volleys; volley++)
        {
            Vector2 target = nearest.transform.position;
            for (int i = 0; i < count; i++)
            {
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
