using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region singleton
    private static UIManager _instance;
    public static UIManager Instance => _instance;
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;
    }
    #endregion


    [SerializeField] TextMeshProUGUI _hpBarText, _waveCoutingText;
    [SerializeField] Image _hpBarImage, _expBarImage;
    [SerializeField] GameObject _canVasHUB;
    [Tooltip("Các state UI hiện HUD")]
    [SerializeField] List<UIState> _hudStates = new() { UIState.InGameHub, UIState.GameOver };
    // UI-03 Level and Timer (docs/UI-Design.md); optional so an older scene without them still works
    [SerializeField] TextMeshProUGUI _levelText, _timerText;

    int _shownSeconds = -1;

    protected void EventHpUpdate(object[] data)
    {
        float _currentHeal = (float)data[0];
        float _playerMaxHeal = (float)data[1];
        this.HpUpdate(_currentHeal, _playerMaxHeal);
    }
    public void HpUpdate(float _currentHeal, float _playerMaxHeal)
    {
        _hpBarText.SetText("{0}/{1}", (int)_currentHeal, (int)_playerMaxHeal);
        _hpBarImage.fillAmount = _currentHeal / _playerMaxHeal;
    }
    public void ExpUpdate(float _currentExp, float _playerMaxExp)
    {

        _expBarImage.fillAmount = _currentExp / _playerMaxExp;
        if (_levelText != null && PlayerLevel.Instance != null)
        {
            _levelText.SetText("LEVEL {0}", PlayerLevel.Instance.Level);
        }
    }
    public void WaveUpdate(int count)
    {
        _waveCoutingText.SetText("WAVE {0}", count);
    }

    // Survival time is read every frame (no event, docs/UI-Contract.md §1); the text changes once per second
    void Update()
    {
        if (_timerText == null || RunController.Instance == null) return;
        int seconds = (int)RunController.Instance.SurvivalSeconds;
        if (seconds == _shownSeconds) return;
        _shownSeconds = seconds;
        _timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    void HudVisibility(UIState state)
    {
        _canVasHUB.SetActive(_hudStates.Contains(state));
    }
    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_HpUpdate, EventHpUpdate);
        UIStateMain.Instance.OnStateChanged += HudVisibility;
        this.HudVisibility(UIStateMain.Instance.CurrentState);
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_HpUpdate, EventHpUpdate);
        UIStateMain.Instance.OnStateChanged -= HudVisibility;
    }
}
