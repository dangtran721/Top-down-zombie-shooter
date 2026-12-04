// Catalog boss dựng trong code tới khi có asset. Chỉ có boss hiện có làm baseline (GDD BOS-2, P30);
// thưởng là giá trị thử (B15)
public static class BossCatalog
{
    public const string k_ThrowTreeSkill = "throw_tree";
    public const string k_DashSkill = "dash";

    static BossDefinition[] _all;

    public static BossDefinition[] All
    {
        get
        {
            if (_all == null) _all = Build();
            return _all;
        }
    }

    public static BossDefinition Find(string id)
    {
        foreach (BossDefinition boss in All)
        {
            if (boss.Id == id) return boss;
        }
        return All[0];
    }

    static BossDefinition[] Build()
    {
        return new[]
        {
            BossDefinition.Create("B01", "Zombie Boss", 100f, 5, new[] { k_ThrowTreeSkill, k_DashSkill }),
        };
    }
}
