using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeOption : MonoBehaviour
{
    [SerializeField] Button _button;
    [SerializeField] TextMeshProUGUI _text;
    UpgradeStats _stats;
    Type _upgradeType;
    Action<UpgradeStats> _onClick;


    public void Bind(UpgradeStats stats, Action<UpgradeStats> onClick)
    {
        _stats = stats;
        _text.text = _stats.DisplayName;
        _upgradeType = _stats.UpgradeType;
        _onClick = onClick;
        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(this.OnClick);

    }
    void OnClick()
    {
        _onClick?.Invoke(_stats);
        this.Picked();
    }
    void Picked()
    {
        switch (_upgradeType)
        {
            case Type.DashCoolDown:
                EventBus.Instance.NotifyFloat(EventKeys.k_ReduceDashCoolDown, 0.05f);
                break;
            case Type.Damage:
                EventBus.Instance.NotifyFloat(EventKeys.k_AddDmg, 1f);
                break;
            case Type.MaxHp:
                EventBus.Instance.NotifyFloat(EventKeys.k_AddMaxHp, 0.1f);
                break;
            case Type.FullHp:
                EventBus.Instance.Notify(EventKeys.k_FullHp);
                break;
                
        }
    }
   
}
