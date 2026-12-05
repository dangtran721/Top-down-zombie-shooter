using UnityEngine;

public class SpawnerStats : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] SpawnConfig _spawnConfig;

    [Header("RuntimeStats")]
    [SerializeField] public float SpawnTime = 2;
    [SerializeField] public int MaxEnemy = 20, MaxMiniBoss = 1;
    [SerializeField] public int EnemyCount = 0,MiniBossCount = 0,CurrentWave = 1;

    //BaseStats:
    float BaseSpawnTime;
    int BaseCurrentWave, BaseMaxEnemy;

    // Chưa gán asset thì dùng số mặc định (bằng số cũ)
    public SpawnConfig Config => _spawnConfig != null ? _spawnConfig : SpawnConfig.Default;

    void Awake()
    {
        BaseSpawnTime = SpawnTime;
        BaseMaxEnemy = MaxEnemy;
        BaseCurrentWave = CurrentWave;
    }
    void Start()
    {
        EventBus.Instance.Sub(EventKeys.k_ResetMap, EventResetMap);
    }

    void EventResetMap(object[] data)
    {
        CurrentWave = BaseCurrentWave;
        SpawnTime = BaseSpawnTime;
        MaxEnemy = BaseMaxEnemy;
        EnemyCount = 0;
        MiniBossCount = 0;
        MaxMiniBoss = 1;
        UIManager.Instance.WaveUpdate(BaseCurrentWave);
        EventBus.Instance.Notify(EventKeys.k_ResetStarCount);
        EventBus.Instance.Notify(EventKeys.k_ResetExp);
        EventBus.Instance.Notify(EventKeys.k_HealItemDespawn);
        EventBus.Instance.Notify(EventKeys.k_LittleStarItemDespawn);
    }
  
   
    

}
