using UnityEngine;

public class SpawnerStats : MonoBehaviour
{
    [Header("RuntimeStats")]
    [SerializeField] public float SpawnTime = 2;
    [SerializeField] public int MaxEnemy = 20, MaxMiniBoss = 1;
    [SerializeField] public int EnemyCount = 0,MiniBossCount = 0,CurrentWave = 1;

    //BaseStats:
    float BaseSpawnTime;
    int BaseCurrentWave, BaseMaxEnemy;
    void Awake()
    {
        BaseSpawnTime = SpawnTime;
        BaseMaxEnemy = MaxEnemy;
        BaseCurrentWave = CurrentWave;
    }
    void Start()
    {
        EventBus.Instance.Sub("ResetMap", EventResetMap);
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
        EventBus.Instance.Notify("ResetStarText");
        EventBus.Instance.Notify("ResetExp");
        EventBus.Instance.Notify("HealItemDespawn");
        EventBus.Instance.Notify("LittleStarItemDespawn");
    }
  
   
    

}
