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

    // Sticker × Weapon baseline (GDD TOM-6, R15)
    static readonly StatType[] s_StickersNoArea =
        { StatType.Damage, StatType.AttackSpeed, StatType.ProjectileCount, StatType.Knockback, StatType.ProjectileSpeed };
    static readonly StatType[] s_StickersAll =
    {
        StatType.Damage, StatType.AttackSpeed, StatType.ProjectileCount, StatType.Knockback, StatType.Area,
        StatType.ProjectileSpeed
    };

    static void Build()
    {
        // Sát thương, nhịp, tốc độ đạn của Main Weapon lấy từ WeaponStats của Pistol / Rifle
        _main = WeaponDefinition.Create("main", "Water Gun", WeaponKind.Main, 0.4f, StatType.AttackSpeed,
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
            true, Color.white, "Manual aim. Grows stronger during Star Power.")
            .WithShotInterval(0.05f)
            .WithStickers(s_StickersNoArea)
            .WithPoweredVisualScale(1.5f)
            .WithPowered(
                new UpgradeAttribute(StatType.Damage, 0.5f, true),
                new UpgradeAttribute(StatType.AttackSpeed, 0.5f, true));

        WeaponDefinition boomerang = WeaponDefinition.Create("W01", "Splash Boomerang", WeaponKind.Boomerang, 1.5f,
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
            false, new Color(1f, 0.85f, 0.2f), "Flies out and returns to you, piercing enemies.")
            .WithTargetRange(8f)
            .WithStickers(s_StickersNoArea)
            // Powered direction from GDD WS05; amounts are trial values (B39)
            .WithPowered(
                new UpgradeAttribute(StatType.Damage, 0.5f, true),
                new UpgradeAttribute(StatType.ProjectileCount, 1f, false));

        WeaponDefinition fireball = WeaponDefinition.Create("W02", "Eraser", WeaponKind.Fireball, 2f,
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
            true, new Color(1f, 0.4f, 0.1f), "Explodes on impact, damaging all enemies in the blast.")
            .WithTargetRange(10f)
            .WithStickers(s_StickersAll)
            .WithDeathStyle(EnemyDeathStyle.EraseAway)
            .WithPowered(
                new UpgradeAttribute(StatType.Damage, 0.5f, true),
                new UpgradeAttribute(StatType.Area, 0.5f, true));

        WeaponDefinition aura = WeaponDefinition.Create("W03", "Water Zone", WeaponKind.MagicAura, 0.5f,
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
            false, new Color(0.6f, 0.3f, 1f), "Damages nearby enemies over time.")
            // Knockback per enemy at most every 0.5 s, on a valid damage tick, not scaled by speed (GDD WR03, trial)
            .WithKnockbackCooldown(0.5f)
            // The Attack Speed sticker raises Tick Rate (GDD WS01)
            .WithStickers(StatType.Damage, StatType.AttackSpeed, StatType.Knockback, StatType.Area)
            .WithStickerAliases(new StatAlias(StatType.AttackSpeed, StatType.TickRate))
            .WithPowered(
                new UpgradeAttribute(StatType.Damage, 0.5f, true),
                new UpgradeAttribute(StatType.Area, 0.3f, true));

        WeaponDefinition lightning = WeaponDefinition.Create("W04", "Splash Chain", WeaponKind.Lightning, 1.8f,
            StatType.AttackSpeed,
            new[]
            {
                new StatValue(StatType.Damage, 25f),
                new StatValue(StatType.ChainCount, 3f),
                new StatValue(StatType.ChainRange, 3f),
                new StatValue(StatType.Knockback, 0.5f),
            },
            new[]
            {
                new UpgradeAttribute(StatType.Damage, 8f, false),
                new UpgradeAttribute(StatType.AttackSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.ChainCount, 1f, false),
                new UpgradeAttribute(StatType.ChainRange, 0.1f, true),
                new UpgradeAttribute(StatType.Knockback, 0.5f, false),
            },
            false, new Color(0.5f, 0.9f, 1f), "Strikes the nearest enemy and chains to others.")
            .WithTargetRange(7f)
            // Does not reach targets behind more than 1 unit of wall along the line (GDD WPN-8, R18; trial B58)
            .WithMaxWallThickness(1f)
            // Area raises Chain Range only, Projectile Count raises targets per chain (GDD WS02, WS03). The Knockback
            // sticker does not apply even though Knockback is an upgrade attribute (GDD P63)
            .WithStickers(StatType.Damage, StatType.AttackSpeed, StatType.ProjectileCount, StatType.Area)
            .WithStickerAliases(
                new StatAlias(StatType.Area, StatType.ChainRange),
                new StatAlias(StatType.ProjectileCount, StatType.ChainCount))
            .WithPowered(
                new UpgradeAttribute(StatType.Damage, 0.5f, true),
                new UpgradeAttribute(StatType.ChainCount, 2f, false));

        // W05 Erasing Hand (GDD R14, B54 trial values): Projectile Count is the number of hands, Targeting Range is
        // an upgradable stat and the Area tome (T05) raises it; no knockback, damage once at impact
        WeaponDefinition hand = WeaponDefinition.Create("W05", "Erasing Hand", WeaponKind.ErasingHand, 2f,
            StatType.AttackSpeed,
            new[]
            {
                new StatValue(StatType.Damage, 25f),
                new StatValue(StatType.ProjectileCount, 1f),
            },
            new[]
            {
                new UpgradeAttribute(StatType.Damage, 10f, false),
                new UpgradeAttribute(StatType.AttackSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.ProjectileCount, 1f, false),
                new UpgradeAttribute(StatType.TargetRange, 0.1f, true),
            },
            false, new Color(0.95f, 0.75f, 0.8f), "Hands with erasers rub out random enemies nearby.")
            .WithTargetRange(4f)
            .WithImpactDelay(0.2f)
            .WithDeathStyle(EnemyDeathStyle.EraseAway)
            .WithStickers(StatType.Damage, StatType.AttackSpeed, StatType.ProjectileCount, StatType.Area)
            .WithStickerAliases(new StatAlias(StatType.Area, StatType.TargetRange))
            .WithPoweredVisualScale(1.5f)
            .WithPowered(
                new UpgradeAttribute(StatType.ProjectileCount, 2f, false),
                new UpgradeAttribute(StatType.Damage, 0.5f, true));

        // W06 Water Balloon (GDD P48 provisional values): Projectile Count is balloons per attack, Area is the
        // Explosion Radius, Projectile Speed shortens the flight (base 1 = 0.8 s). Knockback force is not decided yet
        WeaponDefinition balloon = WeaponDefinition.Create("W06", "Water Balloon", WeaponKind.WaterBalloon, 3f,
            StatType.AttackSpeed,
            new[]
            {
                new StatValue(StatType.Damage, 30f),
                new StatValue(StatType.ProjectileCount, 1f),
                new StatValue(StatType.Area, 1.5f),
                new StatValue(StatType.ProjectileSpeed, 1f),
                new StatValue(StatType.Knockback, 3f),
            },
            new[]
            {
                new UpgradeAttribute(StatType.Damage, 12f, false),
                new UpgradeAttribute(StatType.AttackSpeed, 0.1f, true),
                new UpgradeAttribute(StatType.ProjectileCount, 1f, false),
                new UpgradeAttribute(StatType.Knockback, 1f, false),
                new UpgradeAttribute(StatType.Area, 0.1f, true),
                new UpgradeAttribute(StatType.ProjectileSpeed, 0.1f, true),
            },
            false, new Color(0.3f, 0.6f, 1f), "Lobs water balloons onto the biggest crowd nearby.")
            .WithTargetRange(5f)
            .WithStickers(s_StickersAll)
            .WithPoweredVisualScale(1.5f)
            .WithPowered(
                new UpgradeAttribute(StatType.Damage, 0.5f, true),
                new UpgradeAttribute(StatType.Area, 0.5f, true));

        _subWeapons = new[] { boomerang, fireball, aura, lightning, hand, balloon };
    }
}
