using System.Collections;
using UnityEngine;

public abstract class EnemyController : MonoBehaviour
{
   // ChasingPlayer _chasing;
    [SerializeField]
    float _enemySpeed, _enemyAtkRange, _minDmg, _maxDmg;
    [Tooltip("Seconds between two contact hits while the player stays in attack range (GDD CMB-2, B09)")]
    [Min(0.05f)]
    [SerializeField] float _contactDamageInterval = 1f;

    [HideInInspector] public float _enemyRealDmg;
    protected Rigidbody2D rb;

    public Transform PlayerPos;

    // animation:
    protected Animator _anim;

    [SerializeField] public bool MovementLocked = false;

    float _nextContactDamageTime;
    float _emergingEndTime;
    Transform _targetTransform;
    DamageReceiverControl _target;

    // Rising out of the ink: stands still, takes damage, deals none (GDD SPW-6). Scaled time, so pause and popups
    // stop it; animation never decides when it ends (TDD 6-EMERGE)
    public bool IsEmerging => Time.time < _emergingEndTime;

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
        this.TryContactDamage();
        this.UpdateAnimation();
    }

    // EnemySpawner calls this on every spawn: 0 for off-camera spawns, which also clears a pooled leftover
    public void BeginEmerging(float seconds)
    {
        _emergingEndTime = Time.time + Mathf.Max(0f, seconds);
    }

    // Hits the player once per interval while it stays in attack range; colliders do not need to touch
    // (GDD CMB-2, P08). Scaled time, so pause and popups stop the rhythm
    // The first frame after emerging checks range like any other frame, so a player standing on the enemy is hit
    // once right away (GDD SPW-6)
    void TryContactDamage()
    {
        if (this.IsEmerging || Time.time < _nextContactDamageTime) return;
        Vector2 offset = PlayerPos.position - this.transform.position;
        // _enemyAtkRange holds a squared distance (old prefab data): the same zone where the enemy stops
        if (offset.sqrMagnitude >= _enemyAtkRange) return;
        DamageReceiverControl target = this.GetTarget();
        if (target == null || target.faction == _from) return;

        _enemyRealDmg = Random.Range(_minDmg, _maxDmg);
        target.takeDamage(_enemyRealDmg);
        _nextContactDamageTime = Time.time + _contactDamageInterval;
        AudioManager.Instance.GetSound("ZombieDealDamage");
    }

    DamageReceiverControl GetTarget()
    {
        if (_targetTransform != PlayerPos)
        {
            _targetTransform = PlayerPos;
            _target = PlayerPos.GetComponent<DamageReceiverControl>();
        }
        return _target;
    }

    protected virtual void StandAnimation(float times)
    {
        StartCoroutine(DashingAnimation(times));
    }

    protected virtual void ChasingPlayer()
    {
        // Knockback still pushes an emerging enemy; it stands still again once the push ends
        if (MovementLocked) return;
        if (this.IsEmerging)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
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
    // Contact damage lives in TryContactDamage; the trigger only plays the hit effect for bullets
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        //Nếu Bullet luôn có script BulletBase 
        // → dùng TryGetComponent chuẩn và an toàn hơn.
        if (collision.gameObject.TryGetComponent(out BulletDamageSender d))
        {
            if (_from == d.faction)
            {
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
