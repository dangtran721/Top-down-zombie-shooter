using UnityEngine;

public class SpawnerControl : MonoBehaviour
{
    Transform _playerPos;
    GetSpawnPos _getSpawnPos;
    EnemySpawnRate _spawnRate;
    SpawnerStats _spawnerStats;
    SpawnerModifier _spawnerModifier;
    EnemySpawner _enemySpawner;
    // Đợt boss (GDD SPW-3, SPW-4): wave theo thời gian; giữ giá trị trước đợt để khôi phục khi hết đợt
    // Quái xuyên vật cản: từ wave này, tỉ lệ mỗi lần spawn (GDD B41, giá trị thử; P29)
    const int k_PhasingStartWave = 5;
    const float k_PhasingChance = 0.1f;
    bool _isBossWave;
    bool _hasPendingBossSpawn;
    int _savedMaxEnemy;
    float _savedSpawnTime;
    [SerializeField] int rand;
    void Awake()
    {
        this.LoadComponents();
    }
    void Start()
    {
        _spawnerModifier.CoroutineAct();
        EventBus.Instance.Sub(EventKeys.k_PlayerSpawned, GetPlayerPos);
        EventBus.Instance.Sub(EventKeys.k_ResetMap, EventResetMap);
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
            return;
        }
        // Get rate
        _getSpawnPos.GetRandomEnemySpawnPos();
        _spawnRate.GetSpawnRate(_spawnerStats.Config.CommonEnemyChance);
         rand = _spawnRate.RandEnemyNumber;
        if (_spawnerStats.EnemyCount < _spawnerStats.MaxEnemy)
        {
            // Spawn enemy:
            bool isPhasing = _spawnerStats.CurrentWave >= k_PhasingStartWave && Random.value < k_PhasingChance;
            _enemySpawner.SpawnEnemy(rand, _getSpawnPos.SpawnPos, _playerPos, isPhasing);

            // Counting:
            _spawnerStats.EnemyCount++;
        }

        // Đầu đợt boss spawn đủ số boss một lần; boss chết không hồi sinh (GDD SPW-3)
        if (_hasPendingBossSpawn)
        {
            _hasPendingBossSpawn = false;
            this.SpawnBosses();
        }
    }

    // SpawnerModifier gọi sau khi wave tăng
    public void OnWaveChanged()
    {
        bool isBossWave = _spawnerStats.CurrentWave % _spawnerStats.Config.BossWaveInterval == 0;
        if (_isBossWave && !isBossWave) this.EndBossWave();
        if (isBossWave && !_isBossWave) this.StartBossWave();
    }

    void StartBossWave()
    {
        _isBossWave = true;
        _hasPendingBossSpawn = true;
        _savedMaxEnemy = _spawnerStats.MaxEnemy;
        _savedSpawnTime = _spawnerStats.SpawnTime;
        _spawnerStats.MaxEnemy /= _spawnerStats.Config.BossWaveMaxEnemyDivisor;
        _spawnerStats.SpawnTime = _spawnerStats.Config.BossWaveSpawnTime;
    }

    // Hết đợt: giới hạn quái và nhịp spawn về mức trước đợt, dù boss còn sống (GDD SPW-4).
    // Boss còn sống ở lại; đợt boss kế vẫn spawn đủ số boss của nó (GDD SPW-3)
    void EndBossWave()
    {
        _isBossWave = false;
        _hasPendingBossSpawn = false;
        _spawnerStats.MaxEnemy = _savedMaxEnemy;
        _spawnerStats.SpawnTime = _savedSpawnTime;
        _spawnerStats.MaxMiniBoss *= _spawnerStats.Config.MiniBossGrowMultiplier;
    }

    void SpawnBosses()
    {
        for (int i = 0; i < _spawnerStats.MaxMiniBoss; i++)
        {
            _getSpawnPos.GetRandomEnemySpawnPos();
            _enemySpawner.MiniBossSpawner(_getSpawnPos.SpawnPos, _playerPos);
            _spawnerStats.MiniBossCount++;
        }
    }

    void EventResetMap(object[] data)
    {
        _isBossWave = false;
        _hasPendingBossSpawn = false;
    }

    void GetPlayerPos(object[] data)
    {
        _playerPos = (Transform)data[0];
    }     
}

