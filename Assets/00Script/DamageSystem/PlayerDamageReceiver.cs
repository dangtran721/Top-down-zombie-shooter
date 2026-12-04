using UnityEngine;

public class PlayerDamageReceiver : DamageReceiverControl
{
    protected override Faction DefautFaction() => Faction.Player;
    protected override void Start()
    {
        base.Start();
        EventBus.Instance.Notify(EventKeys.k_HpUpdate,
        _currentHeal, _maxHp);

        EventBus.Instance.Sub(EventKeys.k_AddMaxHp, AddMaxHp);
        EventBus.Instance.Sub(EventKeys.k_FullHp, FullHp);
        EventBus.Instance.Sub(EventKeys.k_HealPickUp, HealPickUp);

    }
    void OnDestroy()
    {
        // Player nằm trong map prefab, bị Destroy mỗi lần Retry/về menu
        EventBus.Instance.Unsub(EventKeys.k_AddMaxHp, AddMaxHp);
        EventBus.Instance.Unsub(EventKeys.k_FullHp, FullHp);
        EventBus.Instance.Unsub(EventKeys.k_HealPickUp, HealPickUp);
    }
    protected override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);

        FXManager.Instance.FXSpawner("Blood",
        this.transform.position);

        EventBus.Instance.Notify(EventKeys.k_HpUpdate,
        _currentHeal, _maxHp);
    }
    protected override void OnDeath()
    {

        Debug.Log("Player IS DEAD");
        // AudioManager.Instance.GetSound("PLAYER_DEATH");
        EventBus.Instance.Notify(EventKeys.k_GameOver);
    }
    void AddMaxHp(object[] data)
    {
        _maxHp += _maxHp * (float)data[0];
        EventBus.Instance.Notify(EventKeys.k_HpUpdate,
        _currentHeal, _maxHp);
    }
    void HealPickUp(object[] data)
    {
        _currentHeal = Mathf.Min(_currentHeal + PlayerLevel.Instance.Config.HealPickUpAmount, _maxHp);
        EventBus.Instance.Notify(EventKeys.k_HpUpdate,
        _currentHeal, _maxHp);
    }

    void FullHp(object[] data)
    {
        _currentHeal = _maxHp;
        EventBus.Instance.Notify(EventKeys.k_HpUpdate,
        _currentHeal, _maxHp);
    }
    
}
