using UnityEngine;

public class Rifle : GunBase
{

    public override void Shoot()
    {
        GameObject a = ObjectPooling.Instant.GetObjects(BulletPrefaps);
        a.transform.position = FirePos.transform.position;
        a.transform.rotation = this.transform.rotation;

        a.gameObject.SetActive(true);

        a.TryGetComponent<BulletDamageSender>(out BulletDamageSender b);

        b.GetBulletDamage(Damage);
        b.GetBulletSpeed(Stats.bulletSpeed);
        b.GetFaction(this.SetFaction());
    }
    public override void SfxSpawner()
    {
        AudioSource a = AudioManager.Instance.GetSound("Rifle");
       a.volume = 0.4f;
    }
    
    
}

