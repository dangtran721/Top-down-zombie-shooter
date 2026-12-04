using System.Collections.Generic;
using UnityEngine;

// W05 Orbiting Blade: các lưỡi chia đều quỹ đạo quanh player, quay liên tục. Mỗi địch có hồi chiêu nhận
// sát thương riêng với vũ khí này, dùng chung cho mọi lưỡi (GDD W05, Provisional). Hit Cooldown là nhịp
// gốc của vũ khí, Attack Speed rút ngắn nó (P40 Provisional)
public class OrbitingBladeWeapon : SubWeaponBehaviour
{
    const int k_PruneThreshold = 256;

    readonly List<OrbitBlade> _blades = new();
    readonly Dictionary<DamageReceiverControl, float> _nextHitTime = new();
    readonly List<DamageReceiverControl> _expired = new();
    float _angle;

    void Update()
    {
        // Số lưỡi đổi ngay khi nâng cấp hoặc Powered (P38 Provisional)
        this.SyncBladeCount(Runtime.GetProjectileCount());
        if (_blades.Count == 0) return;

        _angle += Runtime.Get(StatType.RotationSpeed) * Time.deltaTime;
        float radius = Runtime.Get(StatType.Area);
        float step = 360f / _blades.Count;
        Vector2 center = Owner.position;
        for (int i = 0; i < _blades.Count; i++)
        {
            float radians = (_angle + step * i) * Mathf.Deg2Rad;
            _blades[i].SetTarget(center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius);
        }
    }

    void OnDestroy()
    {
        foreach (OrbitBlade blade in _blades)
        {
            if (blade != null) Destroy(blade.gameObject);
        }
    }

    public void TryHit(DamageReceiverControl enemy, Vector2 bladePosition)
    {
        float now = Time.time;
        if (_nextHitTime.TryGetValue(enemy, out float next) && now < next) return;

        if (_nextHitTime.Count > k_PruneThreshold) this.PruneExpired(now);
        _nextHitTime[enemy] = now + Runtime.GetInterval();
        WeaponHit.Deal(enemy, Runtime.Get(StatType.Damage), bladePosition, Runtime.Get(StatType.Knockback));
    }

    void SyncBladeCount(int count)
    {
        while (_blades.Count < count)
        {
            _blades.Add(OrbitBlade.Create(this, Runtime.Definition.PlaceholderColor, Owner.position));
        }
        while (_blades.Count > count)
        {
            OrbitBlade last = _blades[_blades.Count - 1];
            _blades.RemoveAt(_blades.Count - 1);
            Destroy(last.gameObject);
        }
    }

    // Địch đã chết hoặc quay lại pool giữ khóa cũ; dọn bớt khi danh sách lớn
    void PruneExpired(float now)
    {
        _expired.Clear();
        foreach (KeyValuePair<DamageReceiverControl, float> entry in _nextHitTime)
        {
            if (entry.Value <= now) _expired.Add(entry.Key);
        }
        foreach (DamageReceiverControl enemy in _expired)
        {
            _nextHitTime.Remove(enemy);
        }
    }
}
