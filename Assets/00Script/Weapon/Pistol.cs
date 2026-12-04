using UnityEngine;

public class Pistol : GunBase
{
    public override void SfxSpawner()
    {
        AudioSource a = AudioManager.Instance.GetSound("Pistol");
        a.volume = 0.4f;
    }
    
}
