using System;
using System.Collections.Generic;

// Catalog boss dựng trong code tới khi có asset. Chỉ có boss hiện có làm baseline (GDD BOS-2, P30);
// thưởng là giá trị thử (B15)
public static class BossCatalog
{
    // Boss Pool of each map: three catalog Boss IDs (GDD BOS-1, BOS-4, confirmed in R7). Map ids as RunController
    static readonly (string MapId, string[] BossIds)[] s_Pools =
    {
        ("jungle", new[] { "B01", "B02", "B03" }),
        ("desert", new[] { "B04", "B05", "B06" }),
        ("dungeon", new[] { "B07", "B08", "B09" }),
    };

    // The test prototype boss is not part of the boss catalog B01-B09 (GDD BOS-2, P55)
    public const string k_PrototypeBossId = "BOSS_PROTO";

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

    // Empty for an unknown map
    public static IReadOnlyList<string> GetPool(string mapId)
    {
        foreach ((string poolMapId, string[] bossIds) in s_Pools)
        {
            if (poolMapId == mapId) return bossIds;
        }
        return Array.Empty<string>();
    }

    static BossDefinition[] Build()
    {
        return new[]
        {
            BossDefinition.Create(k_PrototypeBossId, "Zombie Boss", 100f, 5, new[] { k_ThrowTreeSkill, k_DashSkill }),
        };
    }
}
