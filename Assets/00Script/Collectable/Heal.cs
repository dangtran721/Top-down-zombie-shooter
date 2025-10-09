using System;
using Unity.VisualScripting;
using UnityEngine;

public class Heal : MonoBehaviour, ICollect
{
    void Awake()
    {
        EventBus.Instance.Sub("HealItemDespawn", this.EventDespawner);
    }
    void OnDestroy()
    {
        EventBus.Instance.Unsub("HealItemDespawn", this.EventDespawner);
    }

    public void Collect()
    {
        EventBus.Instance.Notify("HealPickUp");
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
