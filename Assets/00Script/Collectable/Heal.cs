using System;
using Unity.VisualScripting;
using UnityEngine;

public class Heal : MonoBehaviour, ICollect
{
    void Awake()
    {
        EventBus.Instance.Sub(EventKeys.k_HealItemDespawn, this.EventDespawner);
    }
    void OnDestroy()
    {
        EventBus.Instance.Unsub(EventKeys.k_HealItemDespawn, this.EventDespawner);
    }

    public void Collect()
    {
        EventBus.Instance.Notify(EventKeys.k_HealPickUp);
        this.Despawner();
    }
    public void Attractive(Transform target)
    {
        // can not attractive
    }
    public void ClollectAnim()
    {
        //empty 
    }
    public void Despawner()
    {
        this.gameObject.SetActive(false);
    }
    public void EventDespawner(object[] data)
    {
        this.Despawner();
    }
   
}
