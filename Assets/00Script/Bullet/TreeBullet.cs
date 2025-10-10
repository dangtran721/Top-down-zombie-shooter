using UnityEngine;

public class TreeBullet : BulletBase
{

    protected override void OnEnable()
    {
        StartCoroutine(Despawn());
    }
    protected override void Start()
    {

    }
    
   
}
