using UnityEngine;

public class EnemyHpbarDeSpawn : BaseDespawn
{
    FollowTarget followTarget;
    void Awake()
    {
        followTarget = this.GetComponent<FollowTarget>();
    }
    protected virtual void Update()
    {
        this.Despawn();

    }

    protected override void Despawn()
    {
        // check deactive trên hierarchy
        if (followTarget.Target == null) return;
        if (followTarget.Target.gameObject.activeInHierarchy) return;

        this.gameObject.SetActive(false);
        Debug.LogWarning("despawn");

    }
  

}
