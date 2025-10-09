using UnityEngine;

public class GunShake : MonoBehaviour
{
    Animator _anim;
    void Awake()
    {
        _anim = this.GetComponent<Animator>();
    }

    public void WeaponShake()
    {
        _anim.SetBool("Shooting", true);
    }
    public void WeaponShakeOff()
    {
        _anim.SetBool("Shooting", false);
    }
   
   
    
}
