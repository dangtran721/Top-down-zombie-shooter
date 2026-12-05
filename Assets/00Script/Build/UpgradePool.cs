using System.Collections.Generic;
using UnityEngine;

// Rolls level-up cards from the current build (GDD LVL-5). Plain C# so it can be tested once there is an asmdef.
// Upgrade attributes come from each weapon's WeaponDefinition.Upgrades, not from a list kept here
public static class UpgradePool
{
    static readonly List<UpgradeChoice> _candidates = new();

    // Every valid card has the same weight, drawn without repeats (P28, P36 provisional).
    // Returns fewer than count when there are not enough cards
    public static void Roll(BuildState build, int count, List<UpgradeChoice> result)
    {
        result.Clear();
        _candidates.Clear();
        AddNewWeapons(build);
        AddWeaponUpgrades(build.MainWeapon);
        foreach (WeaponRuntime weapon in build.SubWeapons)
        {
            AddWeaponUpgrades(weapon);
        }
        AddNewTomes(build);
        foreach (TomeRuntime tome in build.Tomes)
        {
            AddTome(UpgradeCategory.TomeUpgrade, tome.Definition, tome.Level);
        }

        int picks = Mathf.Min(count, _candidates.Count);
        for (int i = 0; i < picks; i++)
        {
            int index = Random.Range(i, _candidates.Count);
            (_candidates[i], _candidates[index]) = (_candidates[index], _candidates[i]);
            result.Add(_candidates[i]);
        }
    }

    // Sub weapons not owned yet, while a slot is free (GDD BLD-3)
    static void AddNewWeapons(BuildState build)
    {
        if (build.IsSubWeaponSlotFull) return;
        foreach (WeaponDefinition definition in WeaponCatalog.SubWeapons)
        {
            if (build.FindWeapon(definition) != null) continue;
            _candidates.Add(new UpgradeChoice(UpgradeCategory.NewWeapon, definition.Id, definition.DisplayName, 0,
                false, default, 0f, 0f, false, definition.Description, definition, null, default));
        }
    }

    // One card per valid attribute of an owned weapon; never two cards with the same item and attribute
    static void AddWeaponUpgrades(WeaponRuntime weapon)
    {
        UpgradeAttribute[] upgrades = weapon.Definition.Upgrades;
        for (int i = 0; i < upgrades.Length; i++)
        {
            if (HasEarlierStat(upgrades, i)) continue;
            UpgradeAttribute upgrade = upgrades[i];
            _candidates.Add(new UpgradeChoice(UpgradeCategory.WeaponUpgrade, weapon.Definition.Id,
                weapon.Definition.DisplayName, weapon.Level, true, upgrade.Stat,
                weapon.GetDisplayValue(upgrade.Stat), weapon.PreviewDisplayValue(upgrade), false,
                weapon.Definition.Description, weapon.Definition, null, upgrade));
        }
    }

    static bool HasEarlierStat(UpgradeAttribute[] upgrades, int index)
    {
        for (int i = 0; i < index; i++)
        {
            if (upgrades[i].Stat == upgrades[index].Stat) return true;
        }
        return false;
    }

    // Tomes not owned yet, while a slot is free; offered even without a compatible weapon (GDD TOM-4)
    static void AddNewTomes(BuildState build)
    {
        if (build.IsTomeSlotFull) return;
        foreach (TomeDefinition definition in TomeCatalog.All)
        {
            if (build.FindTome(definition) != null) continue;
            AddTome(UpgradeCategory.NewTome, definition, 0);
        }
    }

    // Tome cards show the Tome's own total bonus (linear per level, GDD TOM-2)
    static void AddTome(UpgradeCategory category, TomeDefinition definition, int level)
    {
        float amount = definition.AmountPerLevel;
        _candidates.Add(new UpgradeChoice(category, definition.Id, definition.DisplayName, level, true,
            definition.Stat, amount * level, amount * (level + 1), definition.IsPercent, definition.Description,
            null, definition, default));
    }
}
