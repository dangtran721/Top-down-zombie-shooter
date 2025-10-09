using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    private static PlayerLevel _instance;
    public static PlayerLevel Instance => _instance;
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;

        _tempCurrentExp = _currentExp;
        _tempPlayerMaxExp = _playerMaxExp;
        EventBus.Instance.Sub("ResetExp", ResetExp);
    }
    [SerializeField] int _currentLevel = 1;
    float _currentExp = 0;
    float _playerMaxExp = 100;
    float _tempCurrentExp, _tempPlayerMaxExp;

    void ResetExp(object[] data)
    {
        _currentExp = _tempCurrentExp;
        _playerMaxExp = _tempPlayerMaxExp;
        UIManager.Instance.ExpUpdate(_currentExp, _playerMaxExp);
    }
    public void GainExp(float amount)
    {
        _currentExp += amount;
        if (_currentExp >= _playerMaxExp)
        {
            this.LevelUp();
        }
        UIManager.Instance.ExpUpdate(_currentExp, _playerMaxExp);
        Debug.Log("+ " + amount);
    }
    void LevelUp()
    {
        _currentLevel++;
        _currentExp -= _playerMaxExp;
        _playerMaxExp *= 1.2f;
        Debug.Log("level Up!");
        // EventBus.Instance.Notify("Show");
        UIStateMain.Instance.SwitchState(UIState.LevelPopUp);
        Time.timeScale = 0f;
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub("ResetExp", ResetExp);
    }
}
