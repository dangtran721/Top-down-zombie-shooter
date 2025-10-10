using UnityEngine;

public class PlayerDamageReceiver : DamageReceiverControl
{
    protected override Faction DefautFaction() => Faction.Player;
    protected override void Start()
    {
        base.Start();
        EventBus.Instance.Notify("HpUpdate",
        _currentHeal, _maxHp);

        EventBus.Instance.Sub("AddMaxHp", AddMaxHp);
        EventBus.Instance.Sub("FullHp", FullHp);
        EventBus.Instance.Sub("HealPickUp", HealPickUp);

    }
    protected override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);

        FXManager.Instance.FXSpawner("Blood",
        this.transform.position);

        EventBus.Instance.Notify("HpUpdate",
        _currentHeal, _maxHp);
    }
    protected override void OnDeath()
    {

        Debug.Log("Player IS DEAD");
        // AudioManager.Instance.GetSound("PLAYER_DEATH");
        EventBus.Instance.Notify("GameOver");
    }
    void AddMaxHp(object[] data)
    {
        _maxHp += _maxHp * (float)data[0];
        EventBus.Instance.Notify("HpUpdate",
        _currentHeal, _maxHp);
    }
    void HealPickUp(object[] data)
    {
        _currentHeal += 50;
        EventBus.Instance.Notify("HpUpdate",
        _currentHeal, _maxHp);
    }

    void FullHp(object[] data)
    {
        _currentHeal = _maxHp;
        EventBus.Instance.Notify("HpUpdate",
        _currentHeal, _maxHp);
    }
    
}
