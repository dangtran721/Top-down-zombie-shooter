using Unity.Mathematics;
using UnityEngine;
    public enum Faction { Player, Enemy } //temporarily placed here

public abstract class DamageReceiverControl : MonoBehaviour
{
    [Header("DamageReceiverControl")]
    [SerializeField] Faction _faction = Faction.Enemy;
    public Faction faction => _faction;

    [SerializeField]
    protected float _maxHp;
    public float MaxHp => _maxHp;
    [SerializeField] protected float _currentHeal;
    public float Hp => _currentHeal;

    protected virtual Faction DefautFaction() => Faction.Enemy;

    protected virtual void Start()
    {
        _faction = DefautFaction();
        _currentHeal = _maxHp;
    }
    void OnEnable()
    {
        _currentHeal = _maxHp;
    }

    protected virtual void TakeDamage(float damage)
    {
        _currentHeal -= damage;
        _currentHeal = Mathf.Clamp(_currentHeal, 0, _maxHp);

        if (_currentHeal <= 0)
        {
            this.OnDeath();
        }
    }
    public void takeDamage(float damage) => TakeDamage(damage);

    protected abstract void OnDeath();   
}
