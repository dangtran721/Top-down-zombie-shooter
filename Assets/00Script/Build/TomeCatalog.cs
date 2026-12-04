// 12 Tome T01–T12 dựng trong code tới khi có asset TomeDefinition.
// Mức tăng là giá trị thử theo ví dụ của R2 (GDD B34), không phải số chốt
public static class TomeCatalog
{
    static TomeDefinition[] _all;

    public static TomeDefinition[] All
    {
        get
        {
            if (_all == null) _all = Build();
            return _all;
        }
    }

    public static TomeDefinition Find(string id)
    {
        foreach (TomeDefinition tome in All)
        {
            if (tome.Id == id) return tome;
        }
        return null;
    }

    static TomeDefinition[] Build()
    {
        return new[]
        {
            TomeDefinition.Create("T01", "Damage Tome", StatType.Damage, 0.1f, true, "Damage of compatible weapons."),
            TomeDefinition.Create("T02", "Attack Speed Tome", StatType.AttackSpeed, 0.1f, true, "Attack speed of compatible weapons."),
            TomeDefinition.Create("T03", "Projectile Tome", StatType.ProjectileCount, 1f, false, "Projectiles of compatible weapons."),
            TomeDefinition.Create("T04", "Knockback Tome", StatType.Knockback, 0.1f, true, "Knockback strength of compatible weapons."),
            TomeDefinition.Create("T05", "Area Tome", StatType.Area, 0.1f, true, "Area of compatible weapons."),
            TomeDefinition.Create("T06", "Projectile Speed Tome", StatType.ProjectileSpeed, 0.1f, true, "Projectile speed of compatible weapons."),
            TomeDefinition.Create("T07", "Max HP Tome", StatType.MaxHp, 0.1f, true, "Maximum HP."),
            TomeDefinition.Create("T08", "Regen Tome", StatType.HpRegen, 10f, false, "HP regenerated per second."),
            TomeDefinition.Create("T09", "Speed Tome", StatType.MoveSpeed, 0.1f, true, "Movement speed."),
            TomeDefinition.Create("T10", "Dash Tome", StatType.DashCooldown, 0.1f, true, "Shorter dash cooldown."),
            TomeDefinition.Create("T11", "Magnet Tome", StatType.MagnetRange, 0.1f, true, "Pickup range."),
            TomeDefinition.Create("T12", "EXP Tome", StatType.ExpGain, 0.1f, true, "EXP gained."),
        };
    }
}
