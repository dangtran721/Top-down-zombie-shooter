using UnityEngine;

// Mọi công thức stat gom về đây. Tất cả là Provisional (GDD P22, P24, P25, P27):
// chốt công thức khác thì chỉ sửa file này, không sửa nơi gọi
public static class StatFormula
{
    public static float Evaluate(StatType stat, float baseValue, StatModifiers modifiers)
    {
        float value = baseValue + modifiers.GetFlat(stat);
        float percent = modifiers.GetPercent(stat);

        switch (stat)
        {
            // Rút ngắn theo hàm nghịch đảo nên không bao giờ âm dù cấp Tome không giới hạn (P25)
            case StatType.DashCooldown:
                return InverseScale(Mathf.Max(0f, value), percent);
            default:
                return value * (1f + percent);
        }
    }

    // Nhịp tấn công: nhịp gốc / (1 + tổng % Attack Speed) (P24)
    public static float AttackInterval(float baseInterval, StatModifiers modifiers)
    {
        return InverseScale(baseInterval, modifiers.GetPercent(StatType.AttackSpeed));
    }

    // Số projectile: gốc + tổng cộng thẳng, số nguyên (P27)
    public static int ProjectileCount(int baseCount, StatModifiers modifiers)
    {
        return Mathf.Max(0, baseCount + Mathf.FloorToInt(modifiers.GetFlat(StatType.ProjectileCount)));
    }

    static float InverseScale(float value, float percent)
    {
        return value / (1f + Mathf.Max(0f, percent));
    }
}
