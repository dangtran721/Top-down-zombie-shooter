using UnityEngine;

public class Pistol : GunBase
{
    public override void Shoot()
    {
        GameObject a = ObjectPooling.Instant.GetObjects(BulletPrefaps);
        a.transform.position = FirePos.transform.position;
        a.transform.rotation = this.transform.rotation;
        a.gameObject.SetActive(true);

        
        a.TryGetComponent<BulletDamageSender>(out BulletDamageSender b);

        b.GetBulletDamage(Stats.dmg);
        b.GetBulletSpeed(Stats.bulletSpeed);
        b.GetFaction(this.SetFaction());
    }
    public override void SfxSpawner()
    {
        AudioSource a = AudioManager.Instance.GetSound("Pistol");
        a.volume = 0.4f;
    }
    
}
