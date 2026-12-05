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

    // Player
    public const string k_HpUpdate = "HpUpdate";
    public const string k_AddMaxHp = "AddMaxHp";
    public const string k_FullHp = "FullHp";
    public const string k_HealPickUp = "HealPickUp";
    public const string k_GameOver = "GameOver";
    public const string k_ReduceDashCoolDown = "ReduceDashCoolDown";
    public const string k_AddDmg = "AddDmg";
    public const string k_ResetExp = "ResetExp";

    // Item
    public const string k_StarCollected = "StarCollected";
    public const string k_ResetStarCount = "ResetStarCount";
    public const string k_HealItemDespawn = "HealItemDespawn";
    public const string k_LittleStarItemDespawn = "LittleStarItemDespawn";

    // UI
    public const string k_ActiveUIHUB = "ActiveUIHUB";
    public const string k_DeactiveUIHUB = "DeactiveUIHUB";
    public const string k_StarCountUpdate = "StarCountUpdate";
    public const string k_Show = "Show";
}
