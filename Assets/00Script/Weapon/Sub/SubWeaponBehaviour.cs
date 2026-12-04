using UnityEngine;

// Hành vi của một Sub Weapon trong ô build; là con của Player nên bị hủy cùng Player khi hết lượt (GDD BLD-5)
public abstract class SubWeaponBehaviour : MonoBehaviour
{
    protected WeaponRuntime Runtime { get; private set; }
    protected Transform Owner { get; private set; }

    public void Init(WeaponRuntime runtime, Transform owner)
    {
        Runtime = runtime;
        Owner = owner;
        this.OnInit();
    }

    protected virtual void OnInit()
    {
    }
}
