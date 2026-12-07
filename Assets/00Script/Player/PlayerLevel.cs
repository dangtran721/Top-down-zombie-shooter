using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    private static PlayerLevel _instance;
    public static PlayerLevel Instance => _instance;
    void Awake()
    {
        // Every map prefab brings its own PlayerLevel. Retry creates the new map in the same frame the old one is
        // destroyed (Destroy is delayed), so the newest instance wins and the old one clears itself in OnDestroy
        _instance = this;

        _tempCurrentExp = _currentExp;
        _tempPlayerMaxExp = _playerMaxExp;
        EventBus.Instance.Sub(EventKeys.k_ResetExp, ResetExp);
        LevelUpController.GetOrAdd(this.gameObject);
    }
    [SerializeField] int _currentLevel = 1;
    [SerializeField] ProgressionConfig _progressionConfig;
    float _currentExp = 0;
    float _playerMaxExp = 100;
    float _tempCurrentExp, _tempPlayerMaxExp;

    public int Level => _currentLevel;

    // Chưa gán asset thì dùng số mặc định (bằng số cũ)
    public ProgressionConfig Config => _progressionConfig != null ? _progressionConfig : ProgressionConfig.Default;

    void ResetExp(object[] data)
    {
        _currentExp = _tempCurrentExp;
        _playerMaxExp = _tempPlayerMaxExp;
        UIManager.Instance.ExpUpdate(_currentExp, _playerMaxExp);
    }
    public void GainExp(float amount)
    {
        // EXP Modifier của player (GDD LVL-1, T12)
        if (PlayerStats.Active != null) amount *= PlayerStats.Active.Get(StatType.ExpGain);
        _currentExp += amount;
        // EXP enough for several levels gives all of them; leftover EXP carries over (GDD LVL-1)
        int gainedLevels = 0;
        while (_currentExp >= _playerMaxExp && _playerMaxExp > 0f)
        {
            this.LevelUp();
            gainedLevels++;
        }
        UIManager.Instance.ExpUpdate(_currentExp, _playerMaxExp);
        if (gainedLevels > 0) LevelUpController.GetOrAdd(this.gameObject).Enqueue(gainedLevels);
    }
    void LevelUp()
    {
        _currentLevel++;
        _currentExp -= _playerMaxExp;
        _playerMaxExp *= this.Config.MaxExpMultiplier;
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_ResetExp, ResetExp);
    }

    void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }
}
