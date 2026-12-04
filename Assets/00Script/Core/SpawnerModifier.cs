using System.Collections;
using UnityEngine;

public class SpawnerModifier : MonoBehaviour
{
    SpawnerStats _spawnerStats;
    SpawnerControl _spawnerControl;
    void Awake()
    {
        this.LoadComponents();
    }
    void Start()
    {
        EventBus.Instance.Sub(EventKeys.k_EnemyCountControl, EnemyCountControl);
        EventBus.Instance.Sub(EventKeys.k_MiniBossCountControl, MiniBossCountControl);
    }
     void LoadComponents()
    {
        _spawnerStats = this.GetComponent<SpawnerStats>();
        _spawnerControl = this.GetComponent<SpawnerControl>();
    }

    public void CoroutineAct()
    {
        StartCoroutine(this.IdelaySpawn());
        StartCoroutine(this.ISpawnGainCount());
    }
   
    void EnemyCountControl(object[] data)
    {
        _spawnerStats.EnemyCount -= 1;
    }
    
    void MiniBossCountControl(object[] data)
    {
        _spawnerStats.MiniBossCount -= 1;
    }

     IEnumerator Ienemymax()
    {
        SpawnConfig config = _spawnerStats.Config;
        yield return new WaitForSeconds(config.MaxEnemyGrowDelay);
        _spawnerStats.MaxEnemy += config.MaxEnemyGrowAmount;
    }

    IEnumerator IdelaySpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnerStats.SpawnTime);
            _spawnerControl.EnemySpawn();
        }
    }
    IEnumerator ISpawnGainCount()
    {
        while (true)
        {
            if (_spawnerStats.EnemyCount == _spawnerStats.MaxEnemy)
            {
                StartCoroutine(Ienemymax());
            }

            SpawnConfig config = _spawnerStats.Config;
            yield return new WaitForSeconds(config.WaveDuration);
            {
                _spawnerStats.CurrentWave++;

                UIManager.Instance.WaveUpdate(_spawnerStats.CurrentWave);
                _spawnerStats.SpawnTime -= config.SpawnTimeDecreasePerWave;

                if (_spawnerStats.SpawnTime <= config.FastSpawnThreshold)
                {
                    _spawnerStats.SpawnTime -= config.FastSpawnExtraDecrease;
                }
                // Mức sàn; không yield break để wave vẫn tiếp tục đếm
                if (_spawnerStats.SpawnTime < config.MinSpawnTime)
                {
                    _spawnerStats.SpawnTime = config.MinSpawnTime;
                }
                // Sau bước giảm của wave để đợt boss dùng đúng nhịp B22 và hết đợt về đúng mức trước đợt
                _spawnerControl.OnWaveChanged();
            }
        }
    }
}
