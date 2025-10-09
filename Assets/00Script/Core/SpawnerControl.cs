using UnityEngine;

public class SpawnerControl : MonoBehaviour
{
    Transform _playerPos;
    GetSpawnPos _getSpawnPos;
    EnemySpawnRate _spawnRate;
    SpawnerStats _spawnerStats;
    SpawnerModifier _spawnerModifier;
    EnemySpawner _enemySpawner;
    bool _miniSpawnerAllow = true;
    [SerializeField] int rand;
    void Awake()
    {
        this.LoadComponents();
    }
    void Start()
    {
        _spawnerModifier.CoroutineAct();
        EventBus.Instance.Sub("PlayerSpawned", GetPlayerPos);
    }
  
    void LoadComponents()
    {
        _getSpawnPos = this.GetComponent<GetSpawnPos>();
        _spawnRate = this.GetComponent<EnemySpawnRate>();
        _spawnerStats = this.GetComponent<SpawnerStats>();
        _spawnerModifier = this.GetComponent<SpawnerModifier>();
        _enemySpawner = this.GetComponentInChildren<EnemySpawner>();   
    }

    public void EnemySpawn()
    {
        // nếu player null thì k spawn
        if (_playerPos == null)
        {
            Debug.Log("Player is not found");
            return;
        }
        // Get rate
        _getSpawnPos.GetRandomEnemySpawnPos();
        _spawnRate.GetSpawnRate();
         rand = _spawnRate.RandEnemyNumber;
        if (_spawnerStats.EnemyCount < _spawnerStats.MaxEnemy)
        {
            // Spawn enemy:
            _enemySpawner.SpawnEnemy(rand, _getSpawnPos.SpawnPos, _playerPos);

            // Counting:
            _spawnerStats.EnemyCount++;
        }

        if (_spawnerStats.CurrentWave % 10 == 0)
        {
            //spawn miniboss:
            if (_miniSpawnerAllow)
            {
                this.OnMiniBossSpawned();
                _miniSpawnerAllow = false;
            }
            while (_spawnerStats.MiniBossCount < _spawnerStats.MaxMiniBoss)
                {
                    _getSpawnPos.GetRandomEnemySpawnPos();
                    _enemySpawner.MiniBossSpawner(_getSpawnPos.SpawnPos, _playerPos);
                    _spawnerStats.MiniBossCount++;
                }
            
        }
        // điều chỉnh số lượng miniboss:
        this.MiniBossSpawnModifier();
    }
    void MiniBossSpawnModifier()
    {
        
         if (!_miniSpawnerAllow && _spawnerStats.CurrentWave % 10 != 0)
        {
            _spawnerStats.MaxMiniBoss *= 2;
            _miniSpawnerAllow = true;
        }
    }

    void OnMiniBossSpawned()
    {
        _spawnerStats.MaxEnemy /= 2;
        _spawnerStats.SpawnTime = 2;
    }

    void GetPlayerPos(object[] data)
    {
        _playerPos = (Transform)data[0];
    }     
}

