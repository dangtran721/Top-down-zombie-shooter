using UnityEngine;

// Số cân bằng của spawner; giá trị mặc định đúng bằng số cũ từng viết cứng trong code
[CreateAssetMenu(menuName = "Config/SpawnConfig")]
public class SpawnConfig : ScriptableObject
{
    [Header("Enemy")]
    [Tooltip("Tỉ lệ % ra enemy thường (index 0); phần còn lại ra index 1")]
    [Range(0, 100)]
    [SerializeField] int _commonEnemyChance = 80;

    [Header("Wave")]
    [Tooltip("Số giây mỗi đợt")]
    [SerializeField] float _waveDuration = 10f;
    [Tooltip("SpawnTime giảm sau mỗi đợt")]
    [SerializeField] float _spawnTimeDecreasePerWave = 0.2f;
    [Tooltip("Khi SpawnTime <= ngưỡng này thì giảm thêm FastSpawnExtraDecrease")]
    [SerializeField] float _fastSpawnThreshold = 0.5f;
    [SerializeField] float _fastSpawnExtraDecrease = 0.1f;
    [Tooltip("Sàn của SpawnTime")]
    [SerializeField] float _minSpawnTime = 0.1f;
    [Tooltip("Số giây chờ trước khi tăng MaxEnemy khi đã đủ quân")]
    [SerializeField] float _maxEnemyGrowDelay = 5f;
    [SerializeField] int _maxEnemyGrowAmount = 5;

    [Header("MiniBoss")]
    [Tooltip("Cứ mỗi bấy nhiêu đợt thì có miniboss")]
    [SerializeField] int _bossWaveInterval = 10;
    [Tooltip("MaxEnemy chia cho số này khi vào đợt miniboss")]
    [SerializeField] int _bossWaveMaxEnemyDivisor = 2;
    [Tooltip("SpawnTime đặt lại khi vào đợt miniboss")]
    [SerializeField] float _bossWaveSpawnTime = 2f;
    [Tooltip("MaxMiniBoss nhân với số này sau mỗi đợt miniboss")]
    [SerializeField] int _miniBossGrowMultiplier = 2;

    [Header("Hybrid spawning (GDD SPW-5)")]
    [Tooltip("Share of spawns outside the camera; River and Puddle split the rest (GDD B48, trial 30 / 35 / 35)")]
    [Min(0)]
    [SerializeField] int _offCameraWeight = 30;
    [Min(0)]
    [SerializeField] int _riverWeight = 35;
    [Min(0)]
    [SerializeField] int _puddleWeight = 35;
    [Tooltip("River and Puddle spawns stay within this distance of the hero (GDD B49, trial)")]
    [Min(0f)]
    [SerializeField] float _maxSpawnDistance = 9f;
    [Tooltip("Off-camera tries, one camera side each, before the spawn turn is skipped")]
    [Range(1, 4)]
    [SerializeField] int _offCameraAttempts = 4;
    [Tooltip("Seconds a River or Puddle enemy spends rising before it moves or hurts (GDD SPW-6, B51, trial)")]
    [Min(0f)]
    [SerializeField] float _emergingSeconds = 0.5f;
    [Tooltip("Boss Gate warning before the boss appears, then the boss emerging time (GDD SPW-7, B52, trial)")]
    [Min(0f)]
    [SerializeField] float _bossWarningSeconds = 2f;
    [Min(0f)]
    [SerializeField] float _bossEmergingSeconds = 1f;

    static SpawnConfig _default;

    public int CommonEnemyChance => _commonEnemyChance;
    public float WaveDuration => _waveDuration;
    public float SpawnTimeDecreasePerWave => _spawnTimeDecreasePerWave;
    public float FastSpawnThreshold => _fastSpawnThreshold;
    public float FastSpawnExtraDecrease => _fastSpawnExtraDecrease;
    public float MinSpawnTime => _minSpawnTime;
    public float MaxEnemyGrowDelay => _maxEnemyGrowDelay;
    public int MaxEnemyGrowAmount => _maxEnemyGrowAmount;
    public int BossWaveInterval => _bossWaveInterval;
    public int BossWaveMaxEnemyDivisor => _bossWaveMaxEnemyDivisor;
    public float BossWaveSpawnTime => _bossWaveSpawnTime;
    public int MiniBossGrowMultiplier => _miniBossGrowMultiplier;
    public int OffCameraWeight => _offCameraWeight;
    public int RiverWeight => _riverWeight;
    public int PuddleWeight => _puddleWeight;
    public float MaxSpawnDistance => _maxSpawnDistance;
    public int OffCameraAttempts => _offCameraAttempts;
    public float EmergingSeconds => _emergingSeconds;
    public float BossWarningSeconds => _bossWarningSeconds;
    public float BossEmergingSeconds => _bossEmergingSeconds;

    const string k_ResourcePath = "Config/SpawnConfig";

    // The tunable asset in Resources (one small asset, loaded once; TDD Decision Log), used wherever no asset is
    // assigned in the Inspector so every reader shares the same numbers. Without the asset, the old hard-coded values
    public static SpawnConfig Default
    {
        get
        {
            if (_default == null) _default = Resources.Load<SpawnConfig>(k_ResourcePath);
            if (_default == null)
            {
                _default = CreateInstance<SpawnConfig>();
                _default.hideFlags = HideFlags.HideAndDontSave;
            }
            return _default;
        }
    }
}
