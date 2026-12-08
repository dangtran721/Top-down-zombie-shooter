using UnityEngine;

public class BulletDamageSender : DamageSenderControl
{
    float _bulletSpeed;
    float _knockback;
    Faction _from;
    public Faction faction => _from;
    public float BulletSpeed => _bulletSpeed;

    public void GetBulletSpeed(float speed)
    {
        this._bulletSpeed = speed;
    }
    
    public void GetBulletDamage(float damage)
    {
        base._damage = damage;
    }

    // Đạn của boss không đặt nên giữ 0
    public void SetKnockback(float knockback)
    {
        _knockback = knockback;
    }

    public void SetSource(WeaponDefinition source)
    {
        _source = source;
    }

    public void GetFaction(Faction faction)
    {
        this._from = faction;
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        // Đạn Main Weapon và cây của boss bị vật cản chặn (GDD WPN-8, P17, P31 Provisional)
        if (collision.TryGetComponent<Obstacle>(out _))
        {
            this.gameObject.SetActive(false);
            return;
        }
        if (collision.gameObject.TryGetComponent<DamageReceiverControl>
        (out DamageReceiverControl a))
        {
            if (a.faction == _from) return;

            this.DealDamage(a.gameObject);
            KnockbackReceiver.Push(a, this.transform.right, _knockback);

            this.gameObject.SetActive(false);
        }
    }
}
