using UnityEngine;

public class BossDamageReceiver : DamageReceiverControl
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
        this.TryGetComponent<ZombieDrop>(out var dropped);
        dropped.ItemDrop();
        
        this.gameObject.SetActive(false);
        PlayerLevel.Instance.GainExp(10f);
        //AudioManager.Instance.GetSound("ZOMBIE_DEATH");
        FXManager.Instance.FXSpawner("BossBlood", this.transform.position);
        EventBus.Instance.Notify("MiniBossCountControl");
        Debug.Log("BOSS death");
    }
}
