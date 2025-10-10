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
        EventBus.Instance.Notify("EnemyHpBar",
        _currentHeal, _maxHp, this.gameObject.transform);
    }
    protected override void OnDeath()
    {
        this.gameObject.TryGetComponent<ZombieDrop>(out var drop);
        drop.ItemDrop();

        this.gameObject.SetActive(false);
        PlayerLevel.Instance.GainExp(10f);
        //AudioManager.Instance.GetSound("ZOMBIE_DEATH");

        EventBus.Instance.Notify("EnemyCountControl");
        Debug.Log("zombie death");
        
    }
}
