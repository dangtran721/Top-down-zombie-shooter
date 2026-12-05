using UnityEngine;

// Mọi công thức stat gom về đây (GDD STAT-1, chốt tạm ở R2.09; P26, P27 còn Provisional).
// Đổi công thức sau playtest thì chỉ sửa file này, không sửa nơi gọi
public static class StatFormula
{
    public static float Evaluate(StatType stat, float baseValue, StatModifiers modifiers)
    {
        return Evaluate(stat, baseValue, modifiers.GetFlat(stat), modifiers.GetPercent(stat));
    }

    // Stat = (Base + tổng Flat) × (1 + tổng %); Dash Cooldown = Base / (1 + tổng %), không sàn, không âm
    public static float Evaluate(StatType stat, float baseValue, float flat, float percent)
    {
        float value = baseValue + flat;
        if (stat == StatType.DashCooldown)
        {
            return InverseScale(Mathf.Max(0f, value), percent);
        }
        return value * (1f + percent);
    }

    // Attack Interval = Base Interval / (1 + tổng % Attack Speed)
    public static float AttackInterval(float baseInterval, float attackSpeedPercent)
    {
        return InverseScale(baseInterval, attackSpeedPercent);
    }

    // Số projectile: gốc + tổng Flat, số nguyên (P27 Provisional)
    public static int ProjectileCount(float baseCount, float flat)
    {
        return Mathf.Max(0, Mathf.FloorToInt(baseCount + flat));
    }

    // Count stats are floored to whole numbers (projectiles, chain count, explosion count)
    public static bool IsCount(StatType stat)
    {
        return stat == StatType.ProjectileCount || stat == StatType.ChainCount || stat == StatType.ExplosionCount;
    }

    static float InverseScale(float value, float percent)
    {
        return value / (1f + Mathf.Max(0f, percent));
    }
}
