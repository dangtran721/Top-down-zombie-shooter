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

    protected void EventHpUpdate(object[] data)
    {
        float _currentHeal = (float)data[0];
        float _playerMaxHeal = (float)data[1];
        this.HpUpdate(_currentHeal, _playerMaxHeal);
    }
    public void HpUpdate(float _currentHeal, float _playerMaxHeal)
    {
        _hpBarText.text = (int)_currentHeal + "/" + (int)_playerMaxHeal;
        _hpBarImage.fillAmount = _currentHeal / _playerMaxHeal;
        _hpBarImage.color = Color.Lerp(Color.green, Color.red, _hpBarImage.fillAmount);
    }
    public void ExpUpdate(float _currentExp, float _playerMaxExp)
    {

        _expBarImage.fillAmount = _currentExp / _playerMaxExp;
    }
    public void WaveUpdate(int count)
    {
        _waveCoutingText.text = count.ToString();
    }

    void Deactive(object[] data)
    {
        Debug.Log("UI Manager Deactive");

        _canVasHUB.SetActive(false);
    }
    void Active(object[] data)
    {
        Debug.Log("UI Manager Active");
        _canVasHUB.SetActive(true);
    }
    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_HpUpdate, EventHpUpdate);
        EventBus.Instance.Sub(EventKeys.k_DeactiveUIHUB, Deactive);
        EventBus.Instance.Sub(EventKeys.k_ActiveUIHUB, Active);
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_HpUpdate, EventHpUpdate);
        EventBus.Instance.Unsub(EventKeys.k_DeactiveUIHUB, Deactive);
        EventBus.Instance.Unsub(EventKeys.k_ActiveUIHUB, Active);
    }
}


