using System.Collections.Generic;
using UnityEngine;

// W02 Fireball: mỗi lượt bắn N quả về N địch gần nhất (P27 Provisional)
public class FireballWeapon : SubWeaponBehaviour
{
    static FireballProjectile _template;

    readonly List<DamageReceiverControl> _targets = new();
    AttackTimer _timer;

    protected override void OnInit()
    {
        if (_template == null)
        {
            _template = Placeholder.CreateProjectileTemplate<FireballProjectile>("Fireball",
                Runtime.Definition.PlaceholderColor, 0.4f);
        }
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
        GameObject projectile = ObjectPooling.Instant.GetObjects(_template.gameObject);
        projectile.transform.position = origin;
        projectile.GetComponent<FireballProjectile>().Setup(Owner, direction,
            Runtime.Get(StatType.Damage),
            Runtime.Get(StatType.ProjectileSpeed),
            range,
            Runtime.Get(StatType.Area),
            Runtime.Get(StatType.Knockback));
        projectile.SetActive(true);
    }
}
