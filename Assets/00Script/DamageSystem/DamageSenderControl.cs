using UnityEngine;

public abstract class DamageSenderControl : MonoBehaviour
{
    [Header("DamageSenderControl")]

    [SerializeField]
    protected float _damage;
    protected void EventDealdamage(object[] data)
    {
        if (data == null)
        {
            Debug.LogWarning("hey");
            return;
        }
        if (data[0] is GameObject a)
        {
            this.DealDamage(a);
        }


    }
    public virtual void DealDamage(GameObject target)
    {
        DamageReceiverControl a = target.GetComponent<DamageReceiverControl>();
        if (target != null)
        {
            a.takeDamage(_damage);
        }
    }

    void OnEnable()
    {
        EventBus.Instance.Sub("DealDamage", EventDealdamage);
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub("DealDamage", EventDealdamage);
    }
    
   
}
