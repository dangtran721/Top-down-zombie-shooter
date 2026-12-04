using System;
using System.Data;
using UnityEngine;
using UnityEngine.UI;


public class HpBar : MonoBehaviour
{

    Image _fill;
    float _fullAmount;
    float _currentHeal, _maxHeal;
    FollowTarget followTarget;
    void Awake()
    {
        _fill = this.GetComponent<Image>();
        _fullAmount = _fill.fillAmount;
        followTarget = this.GetComponentInParent<FollowTarget>();
    }
    public void EventEnemyHpBar(object[] data)
    {
        _currentHeal = (float)data[0];
        _maxHeal = (float)data[1];
        Transform a = (Transform)data[2];
        if (a == followTarget.Target.transform)
        {

            _fill.fillAmount = _currentHeal / _maxHeal;
        }
        
    }
    public void EnemyHpBar(float currentHeal, float maxHeal)
    {
        _fill.fillAmount = currentHeal / maxHeal;
    }
    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_EnemyHpBar, EventEnemyHpBar);
    }
    void OnDisable()
    {
        _fill.fillAmount = _fullAmount;
         EventBus.Instance.Unsub(EventKeys.k_EnemyHpBar, EventEnemyHpBar);
    }
}
