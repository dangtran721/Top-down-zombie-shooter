using System.Collections.Generic;
using UnityEngine;

// W03 Magic Aura: vùng tròn quanh player, đi theo player, gây sát thương theo nhịp lên mọi địch trong vùng.
// Không chọn mục tiêu nên luôn đếm nhịp (GDD W03). Knockback has its own per-enemy cooldown, independent of the
// damage tick and of Attack Speed, and only fires on a damage tick (GDD WR03)
public class MagicAuraWeapon : SubWeaponBehaviour
{
    readonly List<DamageReceiverControl> _hits = new();
    // Enemy -> time (scaled) from which it can be knocked back again; pooled enemies keep their entry
    readonly Dictionary<DamageReceiverControl, float> _knockbackReadyAt = new();
    Transform _visual;
    AttackTimer _timer;

    protected override void OnInit()
    {
        Transform prefab = CombatPrefabLibrary.Get(library => library.AuraVisual, "AuraVisual");
        if (prefab != null) _visual = Instantiate(prefab, this.transform, false);
        _timer.SetReady(Runtime.GetInterval());
    }

    void Update()
    {
        float radius = Runtime.Get(StatType.Area);
        // Player lật scale.x khi quay mặt; hình tròn đối xứng nên chỉ cần độ lớn
        if (_visual != null) _visual.localScale = Vector3.one * radius * 2f / Mathf.Max(0.0001f, Mathf.Abs(Owner.lossyScale.x));

        float interval = Runtime.GetInterval();
        _timer.Advance(Time.deltaTime);
        int ticks = _timer.Consume(interval);
        for (int i = 0; i < ticks; i++)
        {
            Vector2 center = Owner.position;
            WeaponHit.DealArea(center, radius, Runtime.Get(StatType.Damage), 0f, Runtime.Definition, _hits);
            this.KnockBack(center, Runtime.Get(StatType.Knockback));
        }
    }

    void KnockBack(Vector2 center, float force)
    {
        if (force <= 0f) return;
        float now = Time.time;
        float cooldown = Runtime.Definition.KnockbackCooldown;
        for (int i = 0; i < _hits.Count; i++)
        {
            DamageReceiverControl enemy = _hits[i];
            if (_knockbackReadyAt.TryGetValue(enemy, out float readyAt) && now < readyAt) continue;
            _knockbackReadyAt[enemy] = now + cooldown;
            KnockbackReceiver.Push(enemy, (Vector2)enemy.transform.position - center, force);
        }
    }
}
