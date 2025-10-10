using UnityEngine;

public class BulletDamageSender : DamageSenderControl
{
    float _bulletSpeed;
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

    public void GetFaction(Faction faction)
    {
        this._from = faction;
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<DamageReceiverControl>
        (out DamageReceiverControl a))
        {
            if (a.faction == _from) return;

            this.DealDamage(a.gameObject);

            this.gameObject.SetActive(false);
        }
    }
}
