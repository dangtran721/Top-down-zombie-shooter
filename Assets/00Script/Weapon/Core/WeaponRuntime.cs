// Trạng thái một vũ khí trong lượt: cấp, các lần nâng thuộc tính, stat đã tính (GDD WPN-7, STAT-1)
public class WeaponRuntime
{
    readonly StatModifiers _upgrades = new();
    readonly int[] _upgradeCounts = new int[StatModifiers.k_Size];
    readonly PlayerStats _playerStats;

    public WeaponDefinition Definition { get; }
    public int Level { get; private set; } = 1;
    public bool IsPowered { get; private set; }

    public WeaponRuntime(WeaponDefinition definition, PlayerStats playerStats)
    {
        Definition = definition;
        _playerStats = playerStats;
    }

    public int GetUpgradeCount(StatType stat) => _upgradeCounts[(int)stat];

    public float Get(StatType stat) => this.Get(stat, Definition.GetBase(stat));

    // Main Weapon truyền giá trị gốc từ WeaponStats của Pistol (GDD WPN-4)
    public float Get(StatType stat, float baseValue)
    {
        this.GetModifiers(stat, out float flat, out float percent);
        float value = StatFormula.Evaluate(stat, baseValue, flat, percent);
        if (!IsPowered) return value;

        // Star Power nhân sau cùng (GDD STAT-1)
        this.GetPoweredModifiers(stat, out float poweredFlat, out float poweredPercent);
        return (value + poweredFlat) * (1f + poweredPercent);
    }

    public float GetInterval() => this.GetInterval(Definition.BaseInterval);

    public float GetInterval(float baseInterval)
    {
        this.GetModifiers(Definition.RateStat, out _, out float percent);
        float interval = StatFormula.AttackInterval(baseInterval, percent);
        if (!IsPowered) return interval;

        this.GetPoweredModifiers(Definition.RateStat, out _, out float poweredPercent);
        return StatFormula.AttackInterval(interval, poweredPercent);
    }

    public int GetProjectileCount() => this.GetCount(StatType.ProjectileCount);

    // Stat đếm (số viên, Chain Count, số lần nổ): gốc + Flat, Powered cộng sau cùng, số nguyên
    public int GetCount(StatType stat)
    {
        this.GetModifiers(stat, out float flat, out _);
        if (IsPowered)
        {
            this.GetPoweredModifiers(stat, out float poweredFlat, out _);
            flat += poweredFlat;
        }
        return StatFormula.ProjectileCount(Definition.GetBase(stat), flat);
    }

    // Bật / tắt cường hóa; gọi lại cùng trạng thái không có tác dụng nên refresh không cộng dồn (GDD STP-5)
    public void SetPowered(bool isPowered)
    {
        IsPowered = isPowered;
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

    void GetPoweredModifiers(StatType stat, out float flat, out float percent)
    {
        flat = 0f;
        percent = 0f;
        UpgradeAttribute[] modifiers = Definition.PoweredModifiers;
        for (int i = 0; i < modifiers.Length; i++)
        {
            if (modifiers[i].Stat != stat) continue;
            if (modifiers[i].IsPercent)
            {
                percent += modifiers[i].Amount;
            }
            else
            {
                flat += modifiers[i].Amount;
            }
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
