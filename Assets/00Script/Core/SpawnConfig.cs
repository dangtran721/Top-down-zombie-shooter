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

    // Dùng khi chưa gán asset trong Inspector, để game chạy y như số cũ
    public static SpawnConfig Default
    {
        get
        {
            if (_default == null)
            {
                _default = CreateInstance<SpawnConfig>();
                _default.hideFlags = HideFlags.HideAndDontSave;
            }
            return _default;
        }
    }
}
