using UnityEngine;

[DefaultExecutionOrder(-990)]
public abstract class GunBase : MonoBehaviour
{
    Transform _firePos;
   GunShake _gunShake;
    public Transform FirePos => _firePos;

    [SerializeField] protected GameObject BulletPrefaps;
    [SerializeField] bool _canShoot = true;
    [SerializeField] protected WeaponStats Stats;
    // Sát thương của phát gần nhất, chỉ để xem trong Inspector
    public float Damage = 0;
    // Hai dạng Pistol / Rifle tỏa quạt đều quanh hướng ngắm khi có nhiều viên (GDD P27 Provisional)
    const float k_SpreadDegrees = 10f;
    WeaponRuntime _mainWeapon;
    AttackTimer _timer;
    void Awake()
    {
        if (_firePos == null)
        {
            // TÌM THEO COMPONENT
            var fp = GetComponentInChildren<FirePos>(true);
            _firePos = fp ? fp.transform : transform.Find("FirePos");
            if (_firePos == null)
                Debug.LogError("[GunBase] Missing FirePos child (component or name).");
        }
        _gunShake = this.GetComponent<GunShake>();
    }
    void Start()
    {
        // Pistol và Rifle là hai dạng của một Main Weapon, chung cấp và nâng cấp (GDD WPN-4)
        PlayerController player = this.GetComponentInParent<PlayerController>();
        _mainWeapon = PlayerBuild.GetOrAdd(player.gameObject).Build.MainWeapon;
        _timer.SetReady(this.GetInterval());
        Damage = Stats.dmg;
    }
    public virtual void Update()
    {
        this.ShootCoolDown();
        this.ShootingAnim();
        this.GunRotation();
    }

    // Nhịp bắn theo AttackTimer: nhịp ngắn hơn một frame vẫn bắn đủ số phát (TDD 5-TICK)
    void ShootCoolDown()
    {
        if (_mainWeapon == null) return;
        float interval = this.GetInterval();
        _timer.Advance(Time.deltaTime);
        _canShoot = _timer.IsReady(interval);
        if (!_canShoot) return;
        if (!Input.GetMouseButton(0))
        {
            _timer.HoldReady(interval);
            return;
        }

        int shots = _timer.Consume(interval);
        for (int i = 0; i < shots; i++)
        {
            this.Shoot();
        }
        this.FXSpawner();
        this.SfxSpawner();
        _canShoot = false;
    }
    float GetInterval()
    {
        return _mainWeapon == null ? Stats.atkSpeed : _mainWeapon.GetInterval(Stats.atkSpeed);
    }
    void ShootingAnim()
    {
        if (!_canShoot)
            {
                _gunShake.WeaponShake();
            }
            else
            {
                _gunShake.WeaponShakeOff();
            }
    }
    // Bắn một loạt theo stat Main Weapon: mỗi viên trúng một địch rồi biến mất (GDD WPN-5)
    public virtual void Shoot()
    {
        Damage = _mainWeapon.Get(StatType.Damage, Stats.dmg);
        float speed = _mainWeapon.Get(StatType.ProjectileSpeed, Stats.bulletSpeed);
        float knockback = _mainWeapon.Get(StatType.Knockback);
        int count = Mathf.Max(1, _mainWeapon.GetProjectileCount());
        Faction faction = this.SetFaction();
        float firstAngle = -k_SpreadDegrees * (count - 1) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            Quaternion rotation = this.transform.rotation * Quaternion.Euler(0f, 0f, firstAngle + k_SpreadDegrees * i);
            this.SpawnBullet(rotation, Damage, speed, knockback, faction);
        }
    }
    void SpawnBullet(Quaternion rotation, float damage, float speed, float knockback, Faction faction)
    {
        GameObject bullet = ObjectPooling.Instant.GetObjects(BulletPrefaps);
        bullet.transform.SetPositionAndRotation(FirePos.position, rotation);
        BulletDamageSender sender = bullet.GetComponent<BulletDamageSender>();
        // Đặt tốc độ trước khi bật để BulletBase.OnEnable bay đúng tốc độ
        sender.GetBulletDamage(damage);
        sender.GetBulletSpeed(speed);
        sender.SetKnockback(knockback);
        sender.GetFaction(faction);
        bullet.SetActive(true);
    }

    public abstract void SfxSpawner();
    public virtual void FXSpawner()
    {
        //tia lửa
        FXManager.Instance.FXSpawner("Muzzle",
        FirePos.transform.position);
    }

    public virtual void GunRotation() // gpt
    {
        // khoảng cách từ chuột => player _cameraTarget.transform.position
        Vector3 MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        MousePos.z = 0;
        Vector3 dir = MousePos - transform.parent.position;

        Vector3 dirNormalized = dir.normalized;

        // Di chuyển quanh player
        this.transform.localPosition = dirNormalized / 2;

        // Xoay về phía target
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        this.transform.rotation = Quaternion.Euler(0, 0, angle);

        // Đổi scale y của súng để nó k bị ngửa lên:
        Vector3 scale = this.transform.localScale;
        scale.y = Mathf.Abs(scale.y);//bth thì scale dương
        this.transform.localScale = scale;

        if (angle < -90 || angle > 90)
        {

            scale.y = -Mathf.Abs(scale.y);
            this.transform.localScale = scale;
        }


        this.GunRotToPlayer();
    }
    public virtual void GunRotToPlayer()
    {
        // Xoay theo hướng player
        if (this.transform.parent.localScale.x > 0)
        {
            Vector3 scale = this.transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            this.transform.localScale = scale;
        }

        if (this.transform.parent.localScale.x < 0)
        {
            Vector3 scale = this.transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            this.transform.localScale = scale;

            Quaternion GunRotationFix = this.transform.localRotation;
            GunRotationFix.z = Mathf.Abs(GunRotationFix.z);
        }
    }
    protected virtual Faction SetFaction()
    {
        DamageReceiverControl Shooter =
        this.GetComponentInParent<DamageReceiverControl>();

        Faction faction = (Shooter != null) ? Shooter.faction : Faction.Player;
        return faction;
    }
    // Đổi dạng (Pistol ↔ Rifle) thì dạng mới sẵn sàng bắn ngay như trước
    void OnEnable()
    {
        _timer.SetReady(this.GetInterval());
        _canShoot = true;
    }

}

