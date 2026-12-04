using UnityEngine;

public class SelfDespawn : BaseDespawn
{
    void Start()
    {
        EventBus.Instance.Sub(EventKeys.k_EnemySelfDeactive, SelfDespawner);
    }
    void OnDestroy()
    {
        EventBus.Instance.Unsub(EventKeys.k_EnemySelfDeactive, SelfDespawner);
    }

    void SelfDespawner (object[] data)
    {
        if (this.gameObject.activeSelf)
        {
            this.gameObject.SetActive(false);
        }
    }
    protected override void Despawn()
    {
        if (this.gameObject.activeSelf)
        {
            this.gameObject.SetActive(false);
        }
    }

}
