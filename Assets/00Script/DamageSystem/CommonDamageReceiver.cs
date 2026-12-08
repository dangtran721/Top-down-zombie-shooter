using UnityEngine;

public class CommonDamageReceiver : DamageReceiverControl
{
    protected override void Start()
    {
        base.Start();
        
    }
    protected override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        EventBus.Instance.Notify(EventKeys.k_EnemyHpBar,
        _currentHeal, _maxHp, this.gameObject.transform);
    }
    protected override void OnDeath()
    {
        this.gameObject.TryGetComponent<ZombieDrop>(out var drop);
        drop.ItemDrop();
        this.NotifyDied(false);

        this.gameObject.SetActive(false);
        PlayerLevel.Instance.GainExp(PlayerLevel.Instance.Config.ExpPerEnemyKill);
        //AudioManager.Instance.GetSound("ZOMBIE_DEATH");

        EventBus.Instance.Notify(EventKeys.k_EnemyCountControl);
        
    }
}
