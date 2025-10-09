using System.Collections;
using UnityEngine;

public abstract class EnemyController : MonoBehaviour
{
   // ChasingPlayer _chasing;
    [SerializeField]
    float _enemySpeed, _enemyAtkRange, _minDmg, _maxDmg;

    [HideInInspector] public float _enemyRealDmg;
    protected Rigidbody2D rb;

    public Transform PlayerPos;

    // animation:
    protected Animator _anim;

    [SerializeField] public bool MovementLocked = false;

    // chia phe:
    protected Faction _from = Faction.Enemy;
    public Faction From => _from;

    protected virtual void Awake()
    {
        rb = this.GetComponent<Rigidbody2D>();
        //        _chasing = this.GetComponentInChildren<ChasingPlayer>();

        // Lấy dmg trước vì cái collision dưới chạy k kịp => no damage hit đầu
        _enemyRealDmg = Random.Range(_minDmg, _maxDmg);

        _anim = this.GetComponent<Animator>();
        MovementLocked = false;
    }
  
    

    protected virtual void Update()
    {
        if (PlayerPos == null) return;

        this.ChasingPlayer();
        this.UpdateAnimation();
    }

    protected virtual void StandAnimation(float times)
    {
        StartCoroutine(DashingAnimation(times));
    }

    protected virtual void ChasingPlayer()
    {
        if (MovementLocked) return;
        Vector2 dir = PlayerPos.position - this.transform.position;
        rb.linearVelocity = dir.normalized * _enemySpeed;

        if (dir.sqrMagnitude < _enemyAtkRange)
            rb.linearVelocity = Vector2.zero;
        this.FaceToPlayer();
    }

    protected virtual void FaceToPlayer()
    {
        Vector2 dir = PlayerPos.position - this.transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // chung cơ chế với xoay súng
        Vector3 scale = this.transform.localScale;
        scale.x = Mathf.Abs(scale.x);//bth thì xoay mặt bên phải
        this.transform.localScale = scale;

        // đại khái là nếu player nằm bên trái ( >90 độ) 
        // thì nó xoay mặt sang(-scale.x)
        if (angle < -90 || angle > 90)
        {
            scale.x = -Mathf.Abs(scale.x);
            this.transform.localScale = scale;
        }
    }
    void UpdateAnimation()
    {
        _anim.SetBool("Running", false);


        if (rb.linearVelocity.x != 0)
        {
            _anim.SetBool("Running", true);

        }

    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        _enemyRealDmg = Random.Range(_minDmg, _maxDmg);

        if (collision != null && collision.gameObject.
        TryGetComponent<DamageReceiverControl>(out DamageReceiverControl b))
        {
            if (_from == b.faction) return;

            b.takeDamage(_enemyRealDmg);

            AudioManager.Instance.GetSound("ZombieDealDamage");
            UIManager.Instance.HpUpdate(b.Hp, b.MaxHp);
        }

        //Nếu Bullet luôn có script BulletBase 
        // → dùng TryGetComponent chuẩn và an toàn hơn.
        if (collision.gameObject.TryGetComponent(out BulletDamageSender d))
        {
            if (_from == d.faction)
            {
                Debug.Log(d.faction);
                return;
            }
            // trúng đạn bắn ra máu 
            FXManager.Instance.FXSpawner("Blood",
            this.transform.position);
        }
    }
    IEnumerator DashingAnimation(float times)
    {
        _anim.SetBool("Dashing", true);
        yield return new WaitForSeconds(times);
        _anim.SetBool("Dashing", false);
    }
}
