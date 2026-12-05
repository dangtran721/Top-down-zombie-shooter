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
        // Players see Tomes as Stickers (GDD TOM-5); each Sticker's own name is not decided yet
        return new[]
        {
            TomeDefinition.Create("T01", "Damage Sticker", StatType.Damage, 0.1f, true, "Damage of compatible weapons."),
            TomeDefinition.Create("T02", "Attack Speed Sticker", StatType.AttackSpeed, 0.1f, true, "Attack speed of compatible weapons."),
            TomeDefinition.Create("T03", "Projectile Sticker", StatType.ProjectileCount, 1f, false, "Projectiles of compatible weapons."),
            TomeDefinition.Create("T04", "Knockback Sticker", StatType.Knockback, 0.1f, true, "Knockback strength of compatible weapons."),
            TomeDefinition.Create("T05", "Area Sticker", StatType.Area, 0.1f, true, "Area of compatible weapons."),
            TomeDefinition.Create("T06", "Projectile Speed Sticker", StatType.ProjectileSpeed, 0.1f, true, "Projectile speed of compatible weapons."),
            TomeDefinition.Create("T07", "Max HP Sticker", StatType.MaxHp, 0.1f, true, "Maximum HP."),
            TomeDefinition.Create("T08", "Regen Sticker", StatType.HpRegen, 10f, false, "HP regenerated per second."),
            TomeDefinition.Create("T09", "Speed Sticker", StatType.MoveSpeed, 0.1f, true, "Movement speed."),
            TomeDefinition.Create("T10", "Dash Sticker", StatType.DashCooldown, 0.1f, true, "Shorter dash cooldown."),
            TomeDefinition.Create("T11", "Magnet Sticker", StatType.MagnetRange, 0.1f, true, "Pickup range."),
            TomeDefinition.Create("T12", "EXP Sticker", StatType.ExpGain, 0.1f, true, "EXP gained."),
        };
    }
}
