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
        yield return new WaitForSeconds(5f);
        _spawnerStats.MaxEnemy += 5;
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

            yield return new WaitForSeconds(10f);
            {
                _spawnerStats.CurrentWave++;

                UIManager.Instance.WaveUpdate(_spawnerStats.CurrentWave);
                _spawnerStats.SpawnTime -= 0.2f;

                if (_spawnerStats.SpawnTime <= 0.5f)
                {
                    _spawnerStats.SpawnTime -= 0.1f;
                }
                // Mức sàn; không yield break để wave vẫn tiếp tục đếm
                if (_spawnerStats.SpawnTime < 0.1f)
                {
                    _spawnerStats.SpawnTime = 0.1f;
                }
            }
        }
    }
}
