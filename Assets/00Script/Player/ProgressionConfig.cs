using UnityEngine;

// Số cân bằng EXP, hồi máu và rơi đồ; giá trị mặc định đúng bằng số cũ từng viết cứng trong code
[CreateAssetMenu(menuName = "Config/ProgressionConfig")]
public class ProgressionConfig : ScriptableObject
{
    [Header("EXP")]
    [SerializeField] float _expPerEnemyKill = 10f;
    [SerializeField] float _expPerMiniBossKill = 10f;
    [Tooltip("EXP cần để lên cấp nhân với số này sau mỗi lần lên cấp")]
    [SerializeField] float _maxExpMultiplier = 1.2f;

    [Header("Heal")]
    [SerializeField] float _healPickUpAmount = 50f;
    [Tooltip("Mỗi zombie quay số 0..999, rơi heal khi lớn hơn ngưỡng này")]
    [Range(0, 999)]
    [SerializeField] int _healDropThreshold = 990;

    [Header("Star power")]
    [Tooltip("Every this many stars picked up triggers Star Power (GDD B29)")]
    [Min(1)]
    [SerializeField] int _starsPerPower = 20;
    [Tooltip("Star Power duration in gameplay seconds (GDD B07)")]
    [Min(0.1f)]
    [SerializeField] float _starPowerSeconds = 5f;

    static ProgressionConfig _default;

    public float ExpPerEnemyKill => _expPerEnemyKill;
    public float ExpPerMiniBossKill => _expPerMiniBossKill;
    public float MaxExpMultiplier => _maxExpMultiplier;
    public float HealPickUpAmount => _healPickUpAmount;
    public int HealDropThreshold => _healDropThreshold;
    public int StarsPerPower => _starsPerPower;
    public float StarPowerSeconds => _starPowerSeconds;

    const string k_ResourcePath = "Config/ProgressionConfig";

    // The tunable asset in Resources (one small asset, loaded once; TDD Decision Log), used wherever no asset is
    // assigned in the Inspector so every reader shares the same numbers. Without the asset, the old hard-coded values
    public static ProgressionConfig Default
    {
        get
        {
            if (_default == null) _default = Resources.Load<ProgressionConfig>(k_ResourcePath);
            if (_default == null)
            {
                _default = CreateInstance<ProgressionConfig>();
                _default.hideFlags = HideFlags.HideAndDontSave;
            }
            return _default;
        }
    }
}
