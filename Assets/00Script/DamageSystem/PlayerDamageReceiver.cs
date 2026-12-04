using UnityEngine;

public class PlayerDamageReceiver : DamageReceiverControl
{
    // HP Regen báo HUD tối đa 10 lần/giây, tránh Notify mỗi frame
    const float k_RegenNotifyInterval = 0.1f;

    PlayerStats _stats;
    PlayerController _controller;
    float _regenNotifyTimer;

    protected override Faction DefautFaction() => Faction.Player;
    protected override void Start()
    {
        base.Start();
        _controller = this.GetComponent<PlayerController>();
        _stats = PlayerStats.GetOrAdd(this.gameObject);
        _stats.SetBase(StatType.MaxHp, _maxHp);
        _stats.Changed += OnStatsChanged;
        EventBus.Instance.Notify(EventKeys.k_HpUpdate,
        _currentHeal, _maxHp);

        EventBus.Instance.Sub(EventKeys.k_AddMaxHp, AddMaxHp);
        EventBus.Instance.Sub(EventKeys.k_FullHp, FullHp);
        EventBus.Instance.Sub(EventKeys.k_HealPickUp, HealPickUp);

    }
    void Update()
    {
        this.Regenerate();
    }
    void OnDestroy()
    {
        if (_stats != null) _stats.Changed -= OnStatsChanged;
        // Player nằm trong map prefab, bị Destroy mỗi lần Retry/về menu
        EventBus.Instance.Unsub(EventKeys.k_AddMaxHp, AddMaxHp);
        EventBus.Instance.Unsub(EventKeys.k_FullHp, FullHp);
        EventBus.Instance.Unsub(EventKeys.k_HealPickUp, HealPickUp);
    }
    protected override void TakeDamage(float damage)
    {
        // Bất tử khi dash (GDD PLY-2)
        if (_controller != null && _controller.IsDashing) return;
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
    // HP Regen hồi liên tục, kể cả khi đang nhận sát thương (GDD PLY-5)
    void Regenerate()
    {
        float regen = _stats.Get(StatType.HpRegen);
        if (regen <= 0f || _currentHeal <= 0f || _currentHeal >= _maxHp) return;

        _currentHeal = Mathf.Min(_currentHeal + regen * Time.deltaTime, _maxHp);
        _regenNotifyTimer -= Time.deltaTime;
        if (_regenNotifyTimer <= 0f || _currentHeal >= _maxHp)
        {
            _regenNotifyTimer = k_RegenNotifyInterval;
            EventBus.Instance.Notify(EventKeys.k_HpUpdate, _currentHeal, _maxHp);
        }
    }
    // Max HP tăng thì HP hiện tại cộng đúng phần chênh lệch, không vượt Max HP mới (GDD PLY-7)
    void OnStatsChanged()
    {
        float maxHp = _stats.Get(StatType.MaxHp);
        if (Mathf.Approximately(maxHp, _maxHp)) return;

        float gained = Mathf.Max(0f, maxHp - _maxHp);
        _maxHp = maxHp;
        _currentHeal = Mathf.Min(_currentHeal + gained, _maxHp);
        EventBus.Instance.Notify(EventKeys.k_HpUpdate, _currentHeal, _maxHp);
    }
    // Nâng cấp cũ (B25) tới khi Upgrade Pool thay: đổi giá trị gốc, giữ đúng công thức cũ
    void AddMaxHp(object[] data)
    {
        float baseMaxHp = _stats.GetBase(StatType.MaxHp);
        _stats.SetBase(StatType.MaxHp, baseMaxHp + baseMaxHp * (float)data[0]);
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
