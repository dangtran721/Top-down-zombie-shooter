// Trạng thái một vũ khí trong lượt: cấp, các lần nâng thuộc tính, stat đã tính (GDD WPN-7, STAT-1)
public class WeaponRuntime
{
    readonly StatModifiers _upgrades = new();
    readonly int[] _upgradeCounts = new int[StatModifiers.k_Size];
    readonly float[] _baseOverrides = new float[StatModifiers.k_Size];
    readonly bool[] _hasBaseOverride = new bool[StatModifiers.k_Size];
    readonly PlayerStats _playerStats;
    float _baseIntervalOverride = -1f;

    public WeaponDefinition Definition { get; }
    public int Level { get; private set; } = 1;
    public bool IsPowered { get; private set; }

    public WeaponRuntime(WeaponDefinition definition, PlayerStats playerStats)
    {
        Definition = definition;
        _playerStats = playerStats;
    }

    public int GetUpgradeCount(StatType stat) => _upgradeCounts[(int)stat];

    public float Get(StatType stat) => this.Get(stat, this.GetBase(stat));

    // Main Weapon truyền giá trị gốc từ WeaponStats của Pistol (GDD WPN-4)
    public float Get(StatType stat, float baseValue) => this.Evaluate(stat, baseValue, 0f, 0f);

    public float GetInterval() => this.GetInterval(this.GetBaseInterval());

    public float GetInterval(float baseInterval) => this.EvaluateInterval(baseInterval, 0f);

    public int GetProjectileCount() => this.GetCount(StatType.ProjectileCount);

    // Stat đếm (số viên, Chain Count, số lần nổ): gốc + Flat, Powered cộng sau cùng, số nguyên
    public int GetCount(StatType stat) => this.EvaluateCount(stat, 0f);

    // Base value from outside the definition (main weapon: WeaponStats of the held form), shown on level-up cards
    public void SetBase(StatType stat, float value)
    {
        _baseOverrides[(int)stat] = value;
        _hasBaseOverride[(int)stat] = true;
    }

    public void SetBaseInterval(float seconds)
    {
        _baseIntervalOverride = seconds;
    }

    // Value shown on upgrade cards: rate stat = attack interval (s), count stats = whole number, else the stat
    public float GetDisplayValue(StatType stat)
    {
        if (stat == Definition.RateStat) return this.GetInterval();
        if (StatFormula.IsCount(stat)) return this.GetCount(stat);
        return this.Get(stat);
    }

    // Like GetDisplayValue after one more upgrade, without changing state (the UI does not compute, UI-Contract)
    public float PreviewDisplayValue(UpgradeAttribute attribute)
    {
        StatType stat = attribute.Stat;
        float flat = attribute.IsPercent ? 0f : attribute.Amount;
        float percent = attribute.IsPercent ? attribute.Amount : 0f;
        if (stat == Definition.RateStat) return this.EvaluateInterval(this.GetBaseInterval(), percent);
        if (StatFormula.IsCount(stat)) return this.EvaluateCount(stat, flat);
        return this.Evaluate(stat, this.GetBase(stat), flat, percent);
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

    void AddBonus(StatType stat, float amount, bool isPercent)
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

    float GetBase(StatType stat)
    {
        return _hasBaseOverride[(int)stat] ? _baseOverrides[(int)stat] : Definition.GetBase(stat);
    }

    float GetBaseInterval()
    {
        return _baseIntervalOverride > 0f ? _baseIntervalOverride : Definition.BaseInterval;
    }

    float Evaluate(StatType stat, float baseValue, float extraFlat, float extraPercent)
    {
        this.GetModifiers(stat, out float flat, out float percent);
        float value = StatFormula.Evaluate(stat, baseValue, flat + extraFlat, percent + extraPercent);
        if (!IsPowered) return value;

        // Star Power nhân sau cùng (GDD STAT-1)
        this.GetPoweredModifiers(stat, out float poweredFlat, out float poweredPercent);
        return (value + poweredFlat) * (1f + poweredPercent);
    }

    float EvaluateInterval(float baseInterval, float extraPercent)
    {
        this.GetModifiers(Definition.RateStat, out _, out float percent);
        float interval = StatFormula.AttackInterval(baseInterval, percent + extraPercent);
        if (!IsPowered) return interval;

        this.GetPoweredModifiers(Definition.RateStat, out _, out float poweredPercent);
        return StatFormula.AttackInterval(interval, poweredPercent);
    }

    int EvaluateCount(StatType stat, float extraFlat)
    {
        this.GetModifiers(stat, out float flat, out _);
        flat += extraFlat;
        if (IsPowered)
        {
            this.GetPoweredModifiers(stat, out float poweredFlat, out _);
            flat += poweredFlat;
        }
        return StatFormula.ProjectileCount(this.GetBase(stat), flat);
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
        StatType tomeStat = Definition.GetTomeSource(stat);
        if (_playerStats == null || !Definition.IsCompatible(tomeStat)) return;

        // Tome áp lên mọi vũ khí tương thích, kể cả Main Weapon (GDD TOM-3)
        flat += _playerStats.Modifiers.GetFlat(tomeStat);
        percent += _playerStats.Modifiers.GetPercent(tomeStat);
    }
}
