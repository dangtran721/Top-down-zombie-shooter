// Tên event của EventBus, gom về một chỗ để Sub và Notify không gõ lệch chuỗi
public static class EventKeys
{
    // Map
    public const string k_SpawnMaps = "SpawnMaps";
    public const string k_ResetMap = "ResetMap";
    public const string k_DestroyTempMap = "DestroyTempMap";

    // Nhạc
    public const string k_MenuMusic = "MenuMusic";
    public const string k_MapMusic = "MapMusic";

    // Spawn và enemy
    public const string k_PlayerSpawned = "PlayerSpawned";
    public const string k_EventSpawnUpdate = "EventSpawnUpdate";
    public const string k_EnemyCountControl = "EnemyCountControl";
    public const string k_MiniBossCountControl = "MiniBossCountControl";
    public const string k_EnemySelfDeactive = "EnemySelfDeactive";
    public const string k_EnemyHpBar = "EnemyHpBar";
    // Presentation hook after gameplay confirmed a death; data[0] is EnemyDeathInfo (UI-Contract section 7)
    public const string k_EnemyDied = "EnemyDied";

    // Player
    public const string k_HpUpdate = "HpUpdate";
    public const string k_HealPickUp = "HealPickUp";
    public const string k_GameOver = "GameOver";
    public const string k_ResetExp = "ResetExp";
    public const string k_LevelUpShown = "LevelUpShown";
    public const string k_LevelUpClosed = "LevelUpClosed";

    // Item
    public const string k_StarCollected = "StarCollected";
    public const string k_ResetStarCount = "ResetStarCount";
    public const string k_HealItemDespawn = "HealItemDespawn";
    public const string k_LittleStarItemDespawn = "LittleStarItemDespawn";

    // UI
    public const string k_StarCountUpdate = "StarCountUpdate";
    public const string k_StarPowerStarted = "StarPowerStarted";
    public const string k_StarPowerEnded = "StarPowerEnded";
    public const string k_StarPowerRefreshed = "StarPowerRefreshed";
}
