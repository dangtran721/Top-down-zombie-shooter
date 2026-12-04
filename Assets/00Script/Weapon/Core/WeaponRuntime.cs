// Trạng thái một vũ khí trong lượt: cấp, các lần nâng thuộc tính, stat đã tính (GDD WPN-7, STAT-1)
public class WeaponRuntime
{
    readonly StatModifiers _upgrades = new();
    readonly int[] _upgradeCounts = new int[StatModifiers.k_Size];
    readonly PlayerStats _playerStats;

    public WeaponDefinition Definition { get; }
    public int Level { get; private set; } = 1;

    public WeaponRuntime(WeaponDefinition definition, PlayerStats playerStats)
    {
        Definition = definition;
        _playerStats = playerStats;
    }

    public int GetUpgradeCount(StatType stat) => _upgradeCounts[(int)stat];

    public float Get(StatType stat) => this.Get(stat, Definition.GetBase(stat));

    // Main Weapon truyền giá trị gốc của dạng đang cầm (Pistol / Rifle dùng chung nâng cấp, GDD WPN-4)
    public float Get(StatType stat, float baseValue)
    {
        this.GetModifiers(stat, out float flat, out float percent);
        return StatFormula.Evaluate(stat, baseValue, flat, percent);
    }

    public float GetInterval() => this.GetInterval(Definition.BaseInterval);

    public float GetInterval(float baseInterval)
    {
        this.GetModifiers(Definition.RateStat, out _, out float percent);
        return StatFormula.AttackInterval(baseInterval, percent);
    }

    public int GetProjectileCount()
    {
        this.GetModifiers(StatType.ProjectileCount, out float flat, out _);
        return StatFormula.ProjectileCount(Definition.GetBase(StatType.ProjectileCount), flat);
    }

    // Một lần nâng cấp: +1 cấp, tăng đúng một thuộc tính (GDD WPN-7)
    public void ApplyUpgrade(UpgradeAttribute attribute)
    {
        Level++;
        _upgradeCounts[(int)attribute.Stat]++;
        this.AddBonus(attribute.Stat, attribute.Amount, attribute.IsPercent);
    }

    // Cộng thêm mà không lên cấp; chỉ dùng cho nâng cấp cũ còn lại tới khi Upgrade Pool thay (B25)
    public void AddBonus(StatType stat, float amount, bool isPercent)
    {
        if (isPercent)
        {
            _upgrades.AddPercent(stat, amount);
        }
        else
        {
            _upgrades.AddFlat(stat, amount);
        }
    }

    void GetModifiers(StatType stat, out float flat, out float percent)
    {
        flat = _upgrades.GetFlat(stat);
        percent = _upgrades.GetPercent(stat);
        if (_playerStats == null || !Definition.IsCompatible(stat)) return;

        // Tome áp lên mọi vũ khí tương thích, kể cả Main Weapon (GDD TOM-3)
        flat += _playerStats.Modifiers.GetFlat(stat);
        percent += _playerStats.Modifiers.GetPercent(stat);
    }
}
