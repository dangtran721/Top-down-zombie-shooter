// Thuộc tính chung cho Player, Weapon và Tome (GDD PLY-6, TOM).
// Giá trị số được lưu trong asset (WeaponDefinition, TomeDefinition): không đánh số lại, chỉ thêm ở cuối
public enum StatType
{
    Damage = 0,
    AttackSpeed = 1,
    ProjectileCount = 2,
    Knockback = 3,
    Area = 4,
    ProjectileSpeed = 5,
    MaxHp = 6,
    HpRegen = 7,
    MoveSpeed = 8,
    DashCooldown = 9,
    MagnetRange = 10,
    ExpGain = 11,
    TravelDistance = 12,
    TickRate = 13,
    Duration = 14,
    ChainCount = 15,
    ChainRange = 16,
    ExplosionCount = 17,
    RotationSpeed = 18,
    FuseDuration = 19,
    // Targeting Range as an upgradable stat (W05 Erasing Hand, GDD R14); base from WeaponDefinition.TargetRange
    TargetRange = 20
}
