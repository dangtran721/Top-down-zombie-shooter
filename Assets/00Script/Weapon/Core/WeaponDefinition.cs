using System;
using UnityEngine;

// Giá trị số được lưu trong asset: không đánh số lại, chỉ thêm ở cuối
public enum WeaponKind
{
    Main = 0,
    Boomerang = 1,
    Fireball = 2,
    MagicAura = 3,
    Lightning = 4,
    ErasingHand = 5,
    Bomb = 6
}

[Serializable]
public struct StatValue
{
    public StatType Stat;
    public float Value;

    public StatValue(StatType stat, float value)
    {
        Stat = stat;
        Value = value;
    }
}

// Một thuộc tính có thể tăng khi nâng cấp vũ khí và mức tăng mỗi lần (GDD WPN-7, B33)
[Serializable]
public struct UpgradeAttribute
{
    public StatType Stat;
    public float Amount;
    public bool IsPercent;

    public UpgradeAttribute(StatType stat, float amount, bool isPercent)
    {
        Stat = stat;
        Amount = amount;
        IsPercent = isPercent;
    }
}

// Định nghĩa một vũ khí (Main Weapon hoặc W01–W06). Chưa có asset thì dùng bản dựng trong WeaponCatalog
[CreateAssetMenu(menuName = "Config/WeaponDefinition")]
public class WeaponDefinition : ScriptableObject
{
    [SerializeField] string _id;
    [SerializeField] string _displayName;
    [SerializeField] WeaponKind _kind;
    [Tooltip("Nhịp đánh gốc (s). Main Weapon lấy từ WeaponStats của từng dạng")]
    [Min(0.01f)]
    [SerializeField] float _baseInterval = 1f;
    [Tooltip("Stat chỉnh nhịp đánh: AttackSpeed, hoặc TickRate với Magic Aura")]
    [SerializeField] StatType _rateStat = StatType.AttackSpeed;
    [Tooltip("Targeting Range riêng của vũ khí cần mục tiêu (GDD WPN-6, B43)")]
    [SerializeField] float _targetRange = 9f;
    [SerializeField] StatValue[] _baseStats = new StatValue[0];
    [SerializeField] UpgradeAttribute[] _upgrades = new UpgradeAttribute[0];
    [Tooltip("Projectile bị vật cản chặn (GDD WPN-8, P17 Provisional)")]
    [SerializeField] bool _blockedByObstacles;
    [Tooltip("Modifier khi Star Power, riêng từng vũ khí (GDD STP-4, B39)")]
    [SerializeField] UpgradeAttribute[] _poweredModifiers = new UpgradeAttribute[0];
    [Tooltip("Tỉ lệ phóng to hình khi Powered; chỉ hình ảnh, không đổi collider (GDD STP-2)")]
    [SerializeField] float _poweredVisualScale = 1f;
    [Tooltip("Main Weapon: nhịp giữa hai viên trong một lượt (GDD WPN-9, B47)")]
    [SerializeField] float _shotInterval = 0.05f;
    [Tooltip("Seconds from a hit appearing to its damage (W05 wind-up, GDD B54)")]
    [Min(0f)]
    [SerializeField] float _impactDelay;
    [Tooltip("Weapon stat that the Area tome (T05) raises; Area unless the weapon says otherwise (W05: TargetRange)")]
    [SerializeField] StatType _areaTomeStat = StatType.Area;
    [SerializeField] Color _placeholderColor = Color.white;
    [TextArea]
    [SerializeField] string _description;

    public string Id => _id;
    public string DisplayName => _displayName;
    public WeaponKind Kind => _kind;
    public float BaseInterval => _baseInterval;
    public StatType RateStat => _rateStat;
    public float TargetRange => _targetRange;
    public UpgradeAttribute[] Upgrades => _upgrades;
    public UpgradeAttribute[] PoweredModifiers => _poweredModifiers;
    public float PoweredVisualScale => _poweredVisualScale;
    public float ShotInterval => _shotInterval;
    public bool BlockedByObstacles => _blockedByObstacles;
    public Color PlaceholderColor => _placeholderColor;
    public string Description => _description;
    public float ImpactDelay => _impactDelay;

    public float GetBase(StatType stat)
    {
        for (int i = 0; i < _baseStats.Length; i++)
        {
            if (_baseStats[i].Stat == stat) return _baseStats[i].Value;
        }
        return stat == StatType.TargetRange ? _targetRange : 0f;
    }

    // Player stat whose tome modifiers feed this weapon stat (GDD TOM-3; W05: T05 Area raises Targeting Range)
    public StatType GetTomeSource(StatType stat)
    {
        return _areaTomeStat != StatType.Area && stat == _areaTomeStat ? StatType.Area : stat;
    }

    // Vũ khí chịu Tome của stat này khi có stat gốc hoặc thuộc tính nâng cấp đó (GDD P23 Provisional)
    public bool IsCompatible(StatType stat)
    {
        if (stat == _rateStat) return true;
        if (stat == StatType.Area && _areaTomeStat != StatType.Area) return true;
        for (int i = 0; i < _baseStats.Length; i++)
        {
            if (_baseStats[i].Stat == stat) return true;
        }
        for (int i = 0; i < _upgrades.Length; i++)
        {
            if (_upgrades[i].Stat == stat) return true;
        }
        return false;
    }

    public static WeaponDefinition Create(string id, string displayName, WeaponKind kind, float baseInterval,
        StatType rateStat, StatValue[] baseStats, UpgradeAttribute[] upgrades, bool blockedByObstacles,
        Color placeholderColor, string description)
    {
        WeaponDefinition definition = CreateInstance<WeaponDefinition>();
        definition.hideFlags = HideFlags.HideAndDontSave;
        definition.name = id;
        definition._id = id;
        definition._displayName = displayName;
        definition._kind = kind;
        definition._baseInterval = baseInterval;
        definition._rateStat = rateStat;
        definition._baseStats = baseStats;
        definition._upgrades = upgrades;
        definition._blockedByObstacles = blockedByObstacles;
        definition._placeholderColor = placeholderColor;
        definition._description = description;
        return definition;
    }

    public WeaponDefinition WithPowered(params UpgradeAttribute[] modifiers)
    {
        _poweredModifiers = modifiers;
        return this;
    }

    public WeaponDefinition WithPoweredVisualScale(float scale)
    {
        _poweredVisualScale = scale;
        return this;
    }

    public WeaponDefinition WithTargetRange(float range)
    {
        _targetRange = range;
        return this;
    }

    public WeaponDefinition WithShotInterval(float seconds)
    {
        _shotInterval = seconds;
        return this;
    }

    public WeaponDefinition WithImpactDelay(float seconds)
    {
        _impactDelay = seconds;
        return this;
    }

    public WeaponDefinition WithAreaTomeStat(StatType stat)
    {
        _areaTomeStat = stat;
        return this;
    }
}
