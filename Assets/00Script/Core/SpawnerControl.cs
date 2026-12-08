using System.Collections;
using System.Collections.Generic;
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
    // Index of the Normal prefab in EnemySpawner's list; Phasing uses it (GDD ENM-5, R7)
    const int k_NormalEnemyIndex = 0;
    // An off-camera spawn must sit at least this far outside the view, so no part of the enemy shows
    const float k_OffCameraMargin = 0.5f;

    enum SpawnSource
    {
        OffCamera,
        River,
        Puddle
    }
    readonly List<int> _freeGates = new();
    bool _isBossWave;
    // Bosses of past boss waves still waiting for a gate or a valid place (GDD SPW-3, SPW-7)
    int _queuedBosses;
    // Time each Boss Gate of the current map is free again: busy from its warning until its boss has emerged
    float[] _gateFreeTimes = new float[0];
    MapRuntime _gateMap;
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
            // Archetype first (GDD ENM-5, R7): Phasing is its own archetype built on the Normal enemy, so it
            // moves at Normal speed and is never a Heavy; the rest splits Normal / Heavy by B17
            bool isPhasing = _spawnerStats.CurrentWave >= k_PhasingStartWave && Random.value < k_PhasingChance;
            if (isPhasing)
            {
                rand = k_NormalEnemyIndex;
            }
            else
            {
                _spawnRate.GetSpawnRate(_spawnerStats.Config.CommonEnemyChance);
                rand = _spawnRate.RandEnemyNumber;
            }
            // River and Puddle enemies rise out of the ink; off-camera ones do not (GDD SPW-5, SPW-6)
            float emergingSeconds = source == SpawnSource.OffCamera ? 0f : _spawnerStats.Config.EmergingSeconds;
            _enemySpawner.SpawnEnemy(rand, spawnPos, _playerPos, isPhasing, emergingSeconds);
            _spawnerStats.EnemyCount++;
        }

        // The boss queue runs on the spawn rhythm and does not depend on the boss wave, so a wave change never
        // drops a boss (GDD SPW-3, SPW-7)
        this.TryStartQueuedBosses();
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
        // The wave's bosses join the queue now and are counted at once, so counting and schedule stay as before;
        // killed bosses do not come back (GDD SPW-3, D04, TDD 6-BOSSGATE)
        _queuedBosses += _spawnerStats.MaxMiniBoss;
        _spawnerStats.MiniBossCount += _spawnerStats.MaxMiniBoss;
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
        _spawnerStats.MaxEnemy = _savedMaxEnemy;
        _spawnerStats.SpawnTime = _savedSpawnTime;
        _spawnerStats.MaxMiniBoss *= _spawnerStats.Config.MiniBossGrowMultiplier;
    }

    void TryStartQueuedBosses()
    {
        while (_queuedBosses > 0 && this.TryReserveBossPosition(out Vector2 position))
        {
            _queuedBosses--;
            StartCoroutine(this.RunBossGate(position));
        }
    }

    // Each boss takes a free gate at random, with no distance rule; extra bosses wait until a gate is free.
    // A map without gates uses an off-camera place and still runs warning and emerging (GDD SPW-7, P46)
    bool TryReserveBossPosition(out Vector2 position)
    {
        position = default;
        MapRuntime map = MapRuntime.Active;
        if (map == null)
        {
            position = _getSpawnPos.GetRandomEnemySpawnPos();
            return true;
        }

        SpawnConfig config = _spawnerStats.Config;
        IReadOnlyList<Vector2> gates = map.BossGates;
        if (gates.Count == 0)
        {
            bool found = this.TryGetOffCameraSpawn(map, _getSpawnPos.GetCameraRect(), config.OffCameraAttempts,
                out Vector3 offCamera);
            position = offCamera;
            return found;
        }

        if (_gateMap != map)
        {
            _gateMap = map;
            _gateFreeTimes = new float[gates.Count];
        }
        _freeGates.Clear();
        for (int i = 0; i < gates.Count; i++)
        {
            if (Time.time >= _gateFreeTimes[i]) _freeGates.Add(i);
        }
        if (_freeGates.Count == 0) return false;

        int gate = _freeGates[Random.Range(0, _freeGates.Count)];
        _gateFreeTimes[gate] = Time.time + config.BossWarningSeconds + config.BossEmergingSeconds;
        position = gates[gate];
        return true;
    }

    // Warning (no boss object yet) → the boss appears and emerges → Active (GDD SPW-7). Scaled time
    IEnumerator RunBossGate(Vector2 position)
    {
        SpawnConfig config = _spawnerStats.Config;
        string mapId = RunController.Instance != null ? RunController.Instance.MapId : "";
        GameObject prefab = _enemySpawner.PickBossPrefab(mapId);
        string bossId = EnemySpawner.GetBossId(prefab);
        BossRegistry.NotifyGateWarning(new BossGateWarningInfo
        {
            BossId = bossId,
            Position = position,
            Seconds = config.BossWarningSeconds,
        });
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // No warning visuals yet; the log makes the warning visible while testing
        Debug.Log($"[SpawnerControl] Boss {bossId} warning at {position} for {config.BossWarningSeconds} s");
#endif
        yield return new WaitForSeconds(config.BossWarningSeconds);
        // The run may have ended during the warning (back to menu destroys the player)
        if (_playerPos == null) yield break;
        _enemySpawner.MiniBossSpawner(prefab, position, _playerPos, config.BossEmergingSeconds);
    }

    // A new run drops waiting bosses and pending warnings
    void EventResetMap(object[] data)
    {
        StopAllCoroutines();
        _isBossWave = false;
        _queuedBosses = 0;
        _gateMap = null;
    }

    void GetPlayerPos(object[] data)
    {
        _playerPos = (Transform)data[0];
    }     
}

