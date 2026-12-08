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
    WaterBalloon = 6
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

// Death presentation chosen by the weapon that lands the killing hit (GDD R11). Visual only, no gameplay effect
public enum EnemyDeathStyle
{
    MeltDown = 0,
    EraseAway = 1
}

// A Sticker stat that feeds a differently named weapon stat (GDD TOM-6; e.g. W04: Area raises Chain Range)
[Serializable]
public struct StatAlias
{
    public StatType StickerStat;
    public StatType WeaponStat;

    public StatAlias(StatType stickerStat, StatType weaponStat)
    {
        StickerStat = stickerStat;
        WeaponStat = weaponStat;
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
    [Tooltip("Sticker stats that affect this weapon (GDD TOM-6 baseline); a stat not listed has no effect")]
    [SerializeField] StatType[] _stickerStats = new StatType[0];
    [Tooltip("Sticker stats that raise a differently named weapon stat (GDD TOM-6, WS01–WS03)")]
    [SerializeField] StatAlias[] _stickerAliases = new StatAlias[0];
    [Tooltip("Seconds before the same enemy can be knocked back by this weapon again; 0 = every hit (W03, GDD WR03)")]
    [Min(0f)]
    [SerializeField] float _knockbackCooldown;
    [Tooltip("Targets behind more obstacle than this along the line (units) are out of sight; " +
        "infinity = walls never block (W04, GDD WPN-8)")]
    [Min(0f)]
    [SerializeField] float _maxWallThickness = Mathf.Infinity;
    [Tooltip("Death presentation when this weapon lands the killing hit (GDD R11: erasers use Erase Away)")]
    [SerializeField] EnemyDeathStyle _deathStyle = EnemyDeathStyle.MeltDown;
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
    public EnemyDeathStyle DeathStyle => _deathStyle;
    public float KnockbackCooldown => _knockbackCooldown;
    public float MaxWallThickness => _maxWallThickness;

    public float GetBase(StatType stat)
    {
        for (int i = 0; i < _baseStats.Length; i++)
        {
            if (_baseStats[i].Stat == stat) return _baseStats[i].Value;
        }
        return stat == StatType.TargetRange ? _targetRange : 0f;
    }

    // Sticker stat whose player modifiers feed this weapon stat (GDD TOM-3, TOM-6). Each weapon stat has at most
    // one source, so a Sticker never applies twice even when the weapon stat has another name
    public bool TryGetStickerSource(StatType weaponStat, out StatType stickerStat)
    {
        for (int i = 0; i < _stickerAliases.Length; i++)
        {
            if (_stickerAliases[i].WeaponStat != weaponStat) continue;
            stickerStat = _stickerAliases[i].StickerStat;
            return this.IsCompatible(stickerStat);
        }
        stickerStat = weaponStat;
        for (int i = 0; i < _stickerAliases.Length; i++)
        {
            // This Sticker stat already feeds another weapon stat through its alias
            if (_stickerAliases[i].StickerStat == weaponStat) return false;
        }
        return this.IsCompatible(weaponStat);
    }

    // Whether the Sticker of this stat affects the weapon at all (GDD TOM-6 baseline)
    public bool IsCompatible(StatType stickerStat)
    {
        return Array.IndexOf(_stickerStats, stickerStat) >= 0;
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

    public WeaponDefinition WithKnockbackCooldown(float seconds)
    {
        _knockbackCooldown = seconds;
        return this;
    }

    public WeaponDefinition WithMaxWallThickness(float units)
    {
        _maxWallThickness = units;
        return this;
    }

    public WeaponDefinition WithDeathStyle(EnemyDeathStyle style)
    {
        _deathStyle = style;
        return this;
    }

    public WeaponDefinition WithStickers(params StatType[] stickerStats)
    {
        _stickerStats = stickerStats;
        return this;
    }

    public WeaponDefinition WithStickerAliases(params StatAlias[] aliases)
    {
        _stickerAliases = aliases;
        return this;
    }
}
