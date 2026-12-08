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

    WeaponDefinition _lastSource;
    // World-space HP bar bound at spawn; updated directly instead of broadcasting to every bar (TDD known issue)
    HpBar _hpBar;
    // Weapon of the hit that brought HP to 0 (null: not a weapon). With several hits in one frame the first one
    // processed wins; which hit should count is still GDD P60
    public WeaponDefinition KillingSource => _currentHeal <= 0 ? _lastSource : null;

    protected virtual Faction DefautFaction() => Faction.Enemy;

    protected virtual void Start()
    {
        _faction = DefautFaction();
        _currentHeal = _maxHp;
    }
    protected virtual void OnEnable()
    {
        _currentHeal = _maxHp;
        _lastSource = null;
        // Vũ khí tự nhắm tìm mục tiêu trong danh sách này (GDD WPN-6)
        if (DefautFaction() == Faction.Enemy) EnemyRegistry.Register(this);
    }
    protected virtual void OnDisable()
    {
        if (DefautFaction() == Faction.Enemy) EnemyRegistry.Unregister(this);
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
    // Đã chết thì bỏ qua, để nhiều đòn trong cùng frame không thưởng hai lần (GDD CMB)
    public void takeDamage(float damage, WeaponDefinition source = null)
    {
        if (_currentHeal <= 0) return;
        _lastSource = source;
        TakeDamage(damage);
    }

    // The spawner binds the pooled bar each time this enemy spawns, so a reused bar never points at a stale enemy
    public void BindHpBar(HpBar bar)
    {
        _hpBar = bar;
    }

    protected void UpdateHpBar()
    {
        if (_hpBar != null && _hpBar.isActiveAndEnabled) _hpBar.EnemyHpBar(_currentHeal, _maxHp);
    }

    // Death presentation hook, sent once after the death is confirmed (UI-Contract section 7, GDD R11)
    protected void NotifyDied(bool isBoss)
    {
        WeaponDefinition source = this.KillingSource;
        EventBus.Instance.Notify(EventKeys.k_EnemyDied, new EnemyDeathInfo
        {
            Position = this.transform.position,
            SourceId = source != null ? source.Id : "",
            Style = source != null ? source.DeathStyle : EnemyDeathStyle.MeltDown,
            IsBoss = isBoss,
        });
    }

    protected abstract void OnDeath();   
}

// Payload of k_EnemyDied. SourceId is the killing weapon's id (main, W01..W06) or empty when no weapon killed
public struct EnemyDeathInfo
{
    public Vector2 Position;
    public string SourceId;
    public EnemyDeathStyle Style;
    public bool IsBoss;
}
