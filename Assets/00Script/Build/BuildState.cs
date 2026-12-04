using System.Collections.Generic;

// Build của một lượt: 1 Main Weapon, 3 ô Sub Weapon, 3 ô Tome (GDD BLD). Không thay thế thứ đã nhận.
// C# thuần để UpgradePool đọc được và để thêm test khi có asmdef
public class BuildState
{
    public const int k_SubWeaponSlots = 3;
    public const int k_TomeSlots = 3;

    readonly List<WeaponRuntime> _subWeapons = new(k_SubWeaponSlots);
    readonly List<TomeRuntime> _tomes = new(k_TomeSlots);
    readonly PlayerStats _stats;

    public WeaponRuntime MainWeapon { get; }
    public IReadOnlyList<WeaponRuntime> SubWeapons => _subWeapons;
    public IReadOnlyList<TomeRuntime> Tomes => _tomes;
    public bool IsSubWeaponSlotFull => _subWeapons.Count >= k_SubWeaponSlots;
    public bool IsTomeSlotFull => _tomes.Count >= k_TomeSlots;

    public BuildState(WeaponDefinition mainWeapon, PlayerStats stats)
    {
        _stats = stats;
        MainWeapon = new WeaponRuntime(mainWeapon, stats);
    }

    public WeaponRuntime FindWeapon(WeaponDefinition definition)
    {
        if (MainWeapon.Definition == definition) return MainWeapon;
        foreach (WeaponRuntime weapon in _subWeapons)
        {
            if (weapon.Definition == definition) return weapon;
        }
        return null;
    }

    public TomeRuntime FindTome(TomeDefinition definition)
    {
        foreach (TomeRuntime tome in _tomes)
        {
            if (tome.Definition == definition) return tome;
        }
        return null;
    }

    // Nhận Sub Weapon mới ở cấp 1; đầy ô hoặc đã có thì từ chối (GDD BLD-3)
    public bool TryAddSubWeapon(WeaponDefinition definition, out WeaponRuntime weapon)
    {
        weapon = null;
        if (IsSubWeaponSlotFull || definition.Kind == WeaponKind.Main || this.FindWeapon(definition) != null)
        {
            return false;
        }
        weapon = new WeaponRuntime(definition, _stats);
        _subWeapons.Add(weapon);
        return true;
    }

    // Nhận Tome mới: cấp 1 có hiệu lực ngay
    public bool TryAddTome(TomeDefinition definition, out TomeRuntime tome)
    {
        tome = null;
        if (IsTomeSlotFull || this.FindTome(definition) != null) return false;
        tome = new TomeRuntime(definition);
        _tomes.Add(tome);
        tome.LevelUp(_stats);
        return true;
    }

    public void UpgradeTome(TomeRuntime tome)
    {
        tome.LevelUp(_stats);
    }

    public FinalBuild CreateSnapshot()
    {
        BuildEntry[] subs = new BuildEntry[_subWeapons.Count];
        for (int i = 0; i < subs.Length; i++)
        {
            subs[i] = new BuildEntry(_subWeapons[i].Definition.Id, _subWeapons[i].Level);
        }
        BuildEntry[] tomes = new BuildEntry[_tomes.Count];
        for (int i = 0; i < tomes.Length; i++)
        {
            tomes[i] = new BuildEntry(_tomes[i].Definition.Id, _tomes[i].Level);
        }
        return new FinalBuild
        {
            Main = new BuildEntry(MainWeapon.Definition.Id, MainWeapon.Level),
            Subs = subs,
            Tomes = tomes,
        };
    }
}
