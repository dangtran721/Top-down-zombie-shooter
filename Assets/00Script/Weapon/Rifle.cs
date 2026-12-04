using UnityEngine;

public class Rifle : GunBase
{

    public override void SfxSpawner()
    {
        AudioSource a = AudioManager.Instance.GetSound("Rifle");
       a.volume = 0.4f;
    }
    
    
}

