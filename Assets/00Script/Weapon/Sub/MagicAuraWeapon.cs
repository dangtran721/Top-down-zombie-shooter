using UnityEngine;

// W03 Magic Aura: vùng tròn quanh player, đi theo player, gây sát thương theo nhịp lên mọi địch trong vùng.
// Không chọn mục tiêu nên luôn đếm nhịp (GDD W03)
public class MagicAuraWeapon : SubWeaponBehaviour
{
    Transform _visual;
    AttackTimer _timer;

    protected override void OnInit()
    {
        GameObject visual = new("AuraVisual");
        visual.transform.SetParent(this.transform, false);
        Color color = Runtime.Definition.PlaceholderColor;
        color.a = 0.25f;
        Placeholder.AddCircle(visual, color, 1f, -2);
        _visual = visual.transform;
        _timer.SetReady(Runtime.GetInterval());
    }

    void Update()
    {
        float radius = Runtime.Get(StatType.Area);
        // Player lật scale.x khi quay mặt; hình tròn đối xứng nên chỉ cần độ lớn
        _visual.localScale = Vector3.one * radius * 2f / Mathf.Max(0.0001f, Mathf.Abs(Owner.lossyScale.x));

        float interval = Runtime.GetInterval();
        _timer.Advance(Time.deltaTime);
        int ticks = _timer.Consume(interval);
        for (int i = 0; i < ticks; i++)
        {
            WeaponHit.DealArea(Owner.position, radius, Runtime.Get(StatType.Damage), Runtime.Get(StatType.Knockback));
        }
    }
}
