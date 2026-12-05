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
    // An off-camera spawn must sit at least this far outside the view, so no part of the enemy shows
    const float k_OffCameraMargin = 0.5f;

    enum SpawnSource
    {
        OffCamera,
        River,
        Puddle
    }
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
        // Cap first: a full map skips the turn before picking a place or a type (TDD 6-SPAWN).
        // No valid place also skips the turn without counting an enemy
        if (_spawnerStats.EnemyCount < _spawnerStats.MaxEnemy
            && this.TryPickSpawnPosition(out Vector3 spawnPos, out SpawnSource source))
        {
            _spawnRate.GetSpawnRate(_spawnerStats.Config.CommonEnemyChance);
            rand = _spawnRate.RandEnemyNumber;
            bool isPhasing = _spawnerStats.CurrentWave >= k_PhasingStartWave && Random.value < k_PhasingChance;
            // River and Puddle enemies rise out of the ink; off-camera ones do not (GDD SPW-5, SPW-6)
            float emergingSeconds = source == SpawnSource.OffCamera ? 0f : _spawnerStats.Config.EmergingSeconds;
            _enemySpawner.SpawnEnemy(rand, spawnPos, _playerPos, isPhasing, emergingSeconds);
            _spawnerStats.EnemyCount++;
        }

        // Đầu đợt boss spawn đủ số boss một lần; boss chết không hồi sinh (GDD SPW-3)
        if (_hasPendingBossSpawn)
        {
            _hasPendingBossSpawn = false;
            this.SpawnBosses();
        }
    }

    // Hybrid spawning (GDD SPW-5, TDD 6-SPAWN): roll Off-camera / River / Puddle by weight (B48)
    bool TryPickSpawnPosition(out Vector3 position, out SpawnSource source)
    {
        source = SpawnSource.OffCamera;
        MapRuntime map = MapRuntime.Active;
        if (map == null)
        {
            position = _getSpawnPos.GetRandomEnemySpawnPos();
            return true;
        }

        SpawnConfig config = _spawnerStats.Config;
        Rect view = _getSpawnPos.GetCameraRect();
        bool hasRiver = map.TryGetRiverSpawn(view, _playerPos.position, config.MaxSpawnDistance, out Vector2 riverPos);
        // Spawn Puddles come with Hybrid Spawning step 5; until then the River takes the whole in-camera share
        const bool hasPuddle = false;
        source = RollSource(config, hasRiver, hasPuddle);
        if (source == SpawnSource.River)
        {
            position = riverPos;
            return true;
        }
        source = SpawnSource.OffCamera;
        return this.TryGetOffCameraSpawn(map, view, config.OffCameraAttempts, out position);
    }

    // When only one in-camera source is valid it takes both shares; with none, every spawn is off-camera
    static SpawnSource RollSource(SpawnConfig config, bool hasRiver, bool hasPuddle)
    {
        int inCameraShare = config.RiverWeight + config.PuddleWeight;
        int river = hasRiver ? (hasPuddle ? config.RiverWeight : inCameraShare) : 0;
        int puddle = hasPuddle ? (hasRiver ? config.PuddleWeight : inCameraShare) : 0;
        int total = config.OffCameraWeight + river + puddle;
        if (total <= 0) return SpawnSource.OffCamera;

        int roll = Random.Range(0, total);
        if (roll < river) return SpawnSource.River;
        if (roll < river + puddle) return SpawnSource.Puddle;
        return SpawnSource.OffCamera;
    }

    // Tries different camera sides; the point must stay outside the view after clamping into the map and
    // leaving obstacles, otherwise the turn is skipped (GDD SPW-5 Off-camera)
    bool TryGetOffCameraSpawn(MapRuntime map, Rect view, int attempts, out Vector3 position)
    {
        Rect visible = new(view.xMin - k_OffCameraMargin, view.yMin - k_OffCameraMargin,
            view.width + k_OffCameraMargin * 2f, view.height + k_OffCameraMargin * 2f);
        int firstSide = Random.Range(0, 4);
        for (int i = 0; i < attempts; i++)
        {
            int side = (firstSide + i) % 4 + 1;
            Vector2 candidate = _getSpawnPos.GetEnemySpawnPos(side);
            if (!map.TryGetValidSpawn(candidate, out Vector2 valid) || visible.Contains(valid)) continue;
            position = valid;
            return true;
        }
        position = default;
        return false;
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

