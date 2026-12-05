// One level-up card with everything the UI needs to display it without computing (docs/UI-Contract.md section 2).
// Weapon, Tome and Upgrade are for LevelUpController to apply the choice; the UI does not use them
public readonly struct UpgradeChoice
{
    public UpgradeChoice(UpgradeCategory category, string itemId, string itemName, int currentLevel,
        bool hasAttribute, StatType attribute, float currentValue, float newValue, bool isPercentValue,
        string description, WeaponDefinition weapon, TomeDefinition tome, UpgradeAttribute upgrade)
    {
        Category = category;
        ItemId = itemId;
        ItemName = itemName;
        CurrentLevel = currentLevel;
        HasAttribute = hasAttribute;
        Attribute = attribute;
        CurrentValue = currentValue;
        NewValue = newValue;
        IsPercentValue = isPercentValue;
        Description = description;
        Weapon = weapon;
        Tome = tome;
        Upgrade = upgrade;
    }

    public UpgradeCategory Category { get; }
    public string ItemId { get; }
    public string ItemName { get; }
    public int CurrentLevel { get; }
    public int NextLevel => CurrentLevel + 1;
    // A new-weapon card has no attribute
    public bool HasAttribute { get; }
    public StatType Attribute { get; }
    public float CurrentValue { get; }
    public float NewValue { get; }
    // Value is a fraction where 0.1 = 10% (Tome cards show that Tome's total bonus)
    public bool IsPercentValue { get; }
    public string Description { get; }
    public bool IsNew => Category == UpgradeCategory.NewWeapon || Category == UpgradeCategory.NewTome;

    public WeaponDefinition Weapon { get; }
    public TomeDefinition Tome { get; }
    public UpgradeAttribute Upgrade { get; }
}
