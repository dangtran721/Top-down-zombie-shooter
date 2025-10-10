using System.Collections;
using UnityEngine;

public abstract class BulletBase : MonoBehaviour
{
    [SerializeField]
    float _lifeTime = 2;
    Rigidbody2D _rigi;
    BulletDamageSender _bulletDamageSender;
    protected virtual void Awake()
    {
        _rigi = this.GetComponent<Rigidbody2D>();
        _bulletDamageSender = this.GetComponent<BulletDamageSender>();
    }

    protected virtual void Start()
    {
        this.BMove(_bulletDamageSender.BulletSpeed);
    }
    
   protected virtual void OnEnable()
    {
        this.BMove(_bulletDamageSender.BulletSpeed);
        StartCoroutine(Despawn());
    }
    
   public void BMove(float speed)
    {
        _rigi.linearVelocity = speed * this.transform.right ;
    }
  
    void OnDisable()
    {
        _rigi.linearVelocity = Vector2.zero;
    }

    protected IEnumerator Despawn()
    {
        yield return new WaitForSeconds(_lifeTime);
        this.gameObject.SetActive(false);
    }
}

