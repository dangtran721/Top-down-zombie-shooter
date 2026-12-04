using UnityEngine;

public abstract class DamageSenderControl : MonoBehaviour
{
    [Header("DamageSenderControl")]

    [SerializeField]
    protected float _damage;
    public virtual void DealDamage(GameObject target)
    {
        DamageReceiverControl a = target.GetComponent<DamageReceiverControl>();
        if (target != null)
        {
            a.takeDamage(_damage);
        }
    }
}
