using System;
using System.Collections;
using UnityEngine;

public class LittleStar : MonoBehaviour, ICollect
{
    Animator _anim;
    bool collected;

    void Awake()
    {
        _anim = this.GetComponent<Animator>();
        EventBus.Instance.Sub(EventKeys.k_LittleStarItemDespawn, this.EventDespawner);
    }
    void OnEnable()
    {
        collected = false;
        _anim.SetBool("Collected", false);
    }
    void OnDestroy()
    {
        EventBus.Instance.Unsub(EventKeys.k_LittleStarItemDespawn, this.EventDespawner);
    }

    public void Collect()
    {
        if (collected) return;
        collected = true;
        StartCoroutine(DelayDespawn());

    }
    public void Attractive(Transform target)
    {

        Vector3 dir = target.position - this.transform.position;
        this.transform.Translate(dir.normalized * 3f * Time.deltaTime);
    }
    IEnumerator DelayDespawn()
    {
        this.ClollectAnim();
        yield return new WaitForSeconds(1f);
        EventBus.Instance.Notify(EventKeys.k_StarCollected);
        this.gameObject.SetActive(false);
    }

    public void ClollectAnim()
    {
        _anim.SetBool("Collected", true);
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

