using UnityEngine;

// Định nghĩa vũ khí dựng trong code tới khi có asset WeaponDefinition.
// Mọi con số là giá trị thử (GDD B33, B35–B37, P16 Provisional), không phải số chốt
public static class WeaponCatalog
{
    static WeaponDefinition _main;
    static WeaponDefinition[] _subWeapons;

    public static WeaponDefinition Main
    {
        get
        {
            if (_main == null) Build();
            return _main;
        }
    }

    // Chỉ gồm Sub Weapon đã có cơ chế; Lightning, Orbiting Blade, Bomb chờ P19–P21
    public static WeaponDefinition[] SubWeapons
    {
        get
        {
            if (_subWeapons == null) Build();
            return _subWeapons;
        }
    }

    public static WeaponDefinition FindSub(WeaponKind kind)
    {
        foreach (WeaponDefinition definition in SubWeapons)
        {
            if (definition.Kind == kind) return definition;
        }
        return null;
    }

    static void Build()
    {
        // Sát thương, nhịp, tốc độ đạn của Main Weapon lấy từ WeaponStats của Pistol / Rifle
        _main = WeaponDefinition.Create("main", "Pistol", WeaponKind.Main, 0.4f, StatType.AttackSpeed,
            new[]
            {
                new StatValue(StatType.ProjectileCount, 1f),
                new StatValue(StatType.Knockback, 0f),
            },
            new[]
            {
                new UpgradeAttribute(StatType.Damage, 10f, false),
                new UpgradeAttribute(StatType.AttackSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.ProjectileCount, 1f, false),
                new UpgradeAttribute(StatType.ProjectileSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.Knockback, 1f, false),
            },
            true, Color.white, "Manual aim. Becomes a Rifle during Star Power.");

        WeaponDefinition boomerang = WeaponDefinition.Create("W01", "Boomerang", WeaponKind.Boomerang, 1.5f,
            StatType.AttackSpeed,
            new[]
            {
                new StatValue(StatType.Damage, 30f),
                new StatValue(StatType.ProjectileCount, 1f),
                new StatValue(StatType.ProjectileSpeed, 8f),
                new StatValue(StatType.Knockback, 2f),
                new StatValue(StatType.TravelDistance, 5f),
            },
            new[]
            {
                new UpgradeAttribute(StatType.Damage, 10f, false),
                new UpgradeAttribute(StatType.AttackSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.ProjectileCount, 1f, false),
                new UpgradeAttribute(StatType.ProjectileSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.Knockback, 1f, false),
                new UpgradeAttribute(StatType.TravelDistance, 0.1f, true),
            },
            false, new Color(1f, 0.85f, 0.2f), "Flies out and returns to you, piercing enemies.");

        WeaponDefinition fireball = WeaponDefinition.Create("W02", "Fireball", WeaponKind.Fireball, 2f,
            StatType.AttackSpeed,
            new[]
            {
                new StatValue(StatType.Damage, 40f),
                new StatValue(StatType.ProjectileCount, 1f),
                new StatValue(StatType.ProjectileSpeed, 7f),
                new StatValue(StatType.Knockback, 3f),
                new StatValue(StatType.Area, 1.5f),
            },
            new[]
            {
                new UpgradeAttribute(StatType.Damage, 10f, false),
                new UpgradeAttribute(StatType.AttackSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.Area, 0.1f, true),
                new UpgradeAttribute(StatType.ProjectileCount, 1f, false),
                new UpgradeAttribute(StatType.ProjectileSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.Knockback, 1f, false),
            },
            true, new Color(1f, 0.4f, 0.1f), "Explodes on impact, damaging all enemies in the blast.");

        WeaponDefinition aura = WeaponDefinition.Create("W03", "Magic Aura", WeaponKind.MagicAura, 0.5f,
            StatType.TickRate,
            new[]
            {
                new StatValue(StatType.Damage, 10f),
                new StatValue(StatType.Area, 2f),
                new StatValue(StatType.Knockback, 0.5f),
            },
            new[]
            {
                new UpgradeAttribute(StatType.Damage, 3f, false),
                new UpgradeAttribute(StatType.TickRate, 0.1f, true),
                new UpgradeAttribute(StatType.Area, 0.1f, true),
                new UpgradeAttribute(StatType.Knockback, 0.5f, false),
            },
            false, new Color(0.6f, 0.3f, 1f), "Damages nearby enemies over time.");

        _subWeapons = new[] { boomerang, fireball, aura };
    }
}
