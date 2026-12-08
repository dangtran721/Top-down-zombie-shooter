using System.Collections;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;

public class ZombieBoss : EnemyController
{
    [SerializeField]
    float _dashCoolDown = 2f, _dashDuration = 0.25f, _shootDamage = 20, _bulletSpeed = 5,
    _dashSpeed = 15, _standTimes = 1.5f;

    [SerializeField] int _throwTrees = 3;
    [Tooltip("ID trong BossCatalog (GDD BOS-1)")]
    [SerializeField] string _bossId = BossCatalog.k_PrototypeBossId;

    [SerializeField]
    GameObject _bossBulletPrefaps, _firePos;
    bool _isDashing = false, _isShooting = false, _onCoolDown = false;
    BossDamageReceiver _bossDmgReceiver;
    public BossDefinition Definition => BossCatalog.Find(_bossId);

    [SerializeField] int Rand, temp;

    protected override void Awake()
    {
        base.Awake();
        _bossDmgReceiver = this.GetComponent<BossDamageReceiver>();
    }
    void OnEnable()
    {
        // Boss lấy lại từ pool: coroutine cũ đã dừng khi bị tắt, cờ có thể còn kẹt
        MovementLocked = false;
        _isDashing = false;
        _isShooting = false;
        _onCoolDown = false;
        StartCoroutine(RandomSkills());
    }
    protected override void Update()
    {
        base.Update();
    }
    void ChasingSkills()
    {
        if (_isDashing || _onCoolDown) return;
        StartCoroutine(Dashing());
    }
    void ThrowTrees()
    {
        if (_isShooting || _onCoolDown) return;
        StartCoroutine(Shooting());
    }

    IEnumerator Dashing()
    {
        MovementLocked = true;
        _isDashing = true;
        rb.linearVelocity = Vector2.zero;
        this.Telegraph(BossCatalog.k_DashSkill);
        // k có dòng này nó sẽ bị dư vận tốc => k dừng hẳn

        // chạy animation + khựng
        StandAnimation(_standTimes);
        yield return new WaitForSeconds(_standTimes);


        Vector2 dir = (PlayerPos.position -
        this.transform.position).normalized;
        float count = 0;

        //dash trong khoảng _dashDuration:
        while (count < _dashDuration)
        {
            count += Time.deltaTime;
            rb.linearVelocity = dir * _dashSpeed;
            yield return null; // quan trọng, k có thì sẽ k chạy đc xuống
        }
        // đợi hết duration r thì tắt

        rb.linearVelocity = Vector2.zero; // cho nó đứng lại hẳn
        MovementLocked = false;
        _onCoolDown = true;

        //chờ hồi chiêu:
        yield return new WaitForSeconds(_dashCoolDown);
        _onCoolDown = false;
        _isDashing = false;
    }

    IEnumerator Shooting()
    {
        int TreeCount = 0;
        MovementLocked = true;
        _isShooting = true;
        rb.linearVelocity = Vector2.zero;
        this.Telegraph(BossCatalog.k_ThrowTreeSkill);
        StandAnimation(_standTimes);

        yield return new WaitForSeconds(_standTimes);

        while (TreeCount < _throwTrees) // bắn ra số đạn nhất định
        {

            TreeCount++;
            Vector2 dir = (PlayerPos.position -
                  this.transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            // tree chỉa dô player
            GameObject a = ObjectPooling.Instant.GetObjects(_bossBulletPrefaps);

            //vừa tạo đạn là set faction :
            a.TryGetComponent<BulletDamageSender>(out BulletDamageSender b);
            b.GetBulletDamage(_shootDamage);
            // b.GetBulletSpeed(_bulletSpeed);
            b.GetFaction(_bossDmgReceiver.faction);

            a.transform.position = _firePos.transform.position;
            Quaternion rotation = a.transform.rotation;
            rotation.eulerAngles = new Vector3(0, 0, angle - 90);
            a.transform.rotation = rotation;
            a.SetActive(true);

            if (a.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            {
                rb.linearVelocity = dir * _bulletSpeed;
            }
            yield return new WaitForSeconds(0.5f);
        }
        MovementLocked = false;
        _isShooting = false;
    }

    // Báo hiệu trước khi skill gây sát thương, cho UI / FX vẽ cảnh báo (GDD BOS-3)
    void Telegraph(string skillId)
    {
        Vector2 toPlayer = PlayerPos != null ? (Vector2)(PlayerPos.position - this.transform.position) : Vector2.zero;
        BossRegistry.NotifyTelegraph(new BossTelegraph
        {
            InstanceId = _bossDmgReceiver.GetInstanceID(),
            SkillId = skillId,
            Seconds = _standTimes,
            Position = this.transform.position,
            Direction = toPlayer.normalized,
        });
    }

    IEnumerator RandomSkills()
    {
        // Skills start only after the boss has finished emerging (TDD 6-EMERGE)
        while (this.IsEmerging)
        {
            yield return null;
        }
        while (true)
        {
            yield return new WaitForSeconds(4f);
            Rand = Random.Range(0, 3);

            while (Rand == temp)
            {
                Rand = Random.Range(0, 3);
            }
            temp = Rand;
            switch (Rand)
            {
                case 0:
                    this.ThrowTrees();
                    break;
                case 1:
                    this.ChasingSkills();
                    break;
            }
        }
    }
}
