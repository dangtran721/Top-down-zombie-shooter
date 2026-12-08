using UnityEngine;

public class BossDamageReceiver : DamageReceiverControl
{
    ZombieBoss _boss;

    // Boss hiện có là baseline; boss khác sẽ có controller riêng trỏ tới BossDefinition (GDD BOS-2)
    public BossDefinition Definition => _boss != null ? _boss.Definition : BossCatalog.All[0];

    void Awake()
    {
        _boss = this.GetComponent<ZombieBoss>();
    }
    protected override void Start()
    {
        base.Start();
    }
    // Đăng ký với BossRegistry do EnemySpawner gọi sau khi boss được đặt và bật, không ở OnEnable:
    // ObjectPooling Instantiate prefab đang bật nên OnEnable chạy cả lúc tạo pool
    protected override void OnDisable()
    {
        base.OnDisable();
        BossRegistry.Unregister(this);
    }
    public BossSnapshot CreateSnapshot()
    {
        return new BossSnapshot
        {
            InstanceId = this.GetInstanceID(),
            Id = Definition.Id,
            Name = Definition.DisplayName,
            Hp = _currentHeal,
            MaxHp = _maxHp,
        };
    }

     protected override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        EventBus.Instance.Notify(EventKeys.k_EnemyHpBar,
        _currentHeal, _maxHp, this.gameObject.transform);
        BossRegistry.NotifyHpChanged(this);
    }

    protected override void OnDeath()
    {
        // Thưởng lớn hơn quái thường, lấy từ BossDefinition (GDD ENM-4, B15)
        BossDefinition definition = Definition;
        this.TryGetComponent<ZombieDrop>(out var dropped);
        dropped.ItemDrop();
        dropped.DropExtraStars(definition.StarReward - 1);

        BossRegistry.NotifyDied(this);
        // Whether a boss uses the same death style is GDD P61; listeners decide with IsBoss
        this.NotifyDied(true);
        this.gameObject.SetActive(false);
        PlayerLevel.Instance.GainExp(definition.ExpReward);
        //AudioManager.Instance.GetSound("ZOMBIE_DEATH");
        FXManager.Instance.FXSpawner("BossBlood", this.transform.position);
        EventBus.Instance.Notify(EventKeys.k_MiniBossCountControl);
    }
}
