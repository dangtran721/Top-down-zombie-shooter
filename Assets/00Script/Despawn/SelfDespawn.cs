using UnityEngine;

public class SelfDespawn : BaseDespawn
{
    void Start()
    {
        EventBus.Instance.Sub("EnemySelfDeactive", SelfDespawner);
    }
    void OnDestroy()
    {
        EventBus.Instance.Unsub("EnemySelfDeactive", SelfDespawner);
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
