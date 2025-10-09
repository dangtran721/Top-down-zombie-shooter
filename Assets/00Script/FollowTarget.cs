
using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    [SerializeField] float _offSet = 0.7f;
    [SerializeField] Transform _target;
    public Transform Target => _target;
    [SerializeField] public bool IsDeath;
    void Update()
    {
        this.transform.position = new Vector2
        (this._target.position.x,
         this._target.position.y + _offSet);
    }
    public Transform SetTarget(Transform target)
    {
        this._target = target;
        return _target;
    }
  
    public bool GetBoolIsDeath(bool isDeath)
    {
        this.IsDeath = isDeath;
        return IsDeath;
    }
}
