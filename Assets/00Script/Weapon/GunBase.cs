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
    WeaponRuntime _mainWeapon;
    AttackTimer _timer;
    Vector3 _baseScale;

    // Lượt bắn đang chạy: các viên bắn lần lượt, cùng hướng chụp lúc bắt đầu lượt (GDD WPN-9, P43)
    int _burstRemaining;
    float _burstShotInterval, _burstTimer, _burstDamage, _burstSpeed, _burstKnockback;
    Quaternion _burstRotation;
    Faction _burstFaction;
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
        _baseScale = new Vector3(Mathf.Abs(transform.localScale.x), Mathf.Abs(transform.localScale.y),
            transform.localScale.z);
    }
    void Start()
    {
        // Main Weapon giữ một WeaponRuntime suốt lượt (GDD WPN-4)
        PlayerController player = this.GetComponentInParent<PlayerController>();
        _mainWeapon = PlayerBuild.GetOrAdd(player.gameObject).Build.MainWeapon;
        // Only so level-up cards show real values; shooting still passes the base values of the held form
        _mainWeapon.SetBase(StatType.Damage, Stats.dmg);
        _mainWeapon.SetBase(StatType.ProjectileSpeed, Stats.bulletSpeed);
        _mainWeapon.SetBaseInterval(Stats.atkSpeed);
        _timer.SetReady(this.GetInterval());
        Damage = Stats.dmg;
    }
    public virtual void Update()
    {
        this.ApplyPoweredScale();
        this.ContinueBurst();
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

        int attacks = _timer.Consume(interval);
        for (int i = 0; i < attacks; i++)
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
    // Bắt đầu một lượt tấn công: bắn viên đầu ngay, các viên còn lại lần lượt (GDD WPN-5, WPN-9).
    // Shot Interval thực = min(B47, Attack Interval / số viên) nên lượt luôn xong trước lượt kế (P43 Provisional)
    public virtual void Shoot()
    {
        // Lượt trước còn viên (chỉ khi nhịp ngắn hơn frame): bắn nốt ngay, không xếp hàng, không bỏ viên
        while (_burstRemaining > 0)
        {
            this.FireBurstShot();
        }

        Damage = _mainWeapon.Get(StatType.Damage, Stats.dmg);
        _burstDamage = Damage;
        _burstSpeed = _mainWeapon.Get(StatType.ProjectileSpeed, Stats.bulletSpeed);
        _burstKnockback = _mainWeapon.Get(StatType.Knockback);
        _burstFaction = this.SetFaction();
        _burstRotation = this.transform.rotation;
        int count = Mathf.Max(1, _mainWeapon.GetProjectileCount());
        _burstShotInterval = Mathf.Min(_mainWeapon.Definition.ShotInterval, this.GetInterval() / count);
        _burstTimer = 0f;
        _burstRemaining = count;
        this.FireBurstShot();
    }
    void ContinueBurst()
    {
        if (_burstRemaining <= 0) return;
        _burstTimer += Time.deltaTime;
        while (_burstRemaining > 0 && _burstTimer >= _burstShotInterval)
        {
            _burstTimer -= _burstShotInterval;
            this.FireBurstShot();
        }
    }
    void FireBurstShot()
    {
        _burstRemaining--;
        this.SpawnBullet(_burstRotation, _burstDamage, _burstSpeed, _burstKnockback, _burstFaction);
    }
    // Powered: Pistol phóng to về hình ảnh; súng không có collider gameplay (GDD STP-2)
    void ApplyPoweredScale()
    {
        if (_mainWeapon == null) return;
        float factor = _mainWeapon.IsPowered ? _mainWeapon.Definition.PoweredVisualScale : 1f;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Sign(scale.x) * _baseScale.x * factor;
        scale.y = Mathf.Sign(scale.y) * _baseScale.y * factor;
        transform.localScale = scale;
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
        sender.SetSource(_mainWeapon != null ? _mainWeapon.Definition : null);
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
    // Dạng cũ Pistol ↔ Rifle (SwitchWeapon, sẽ bỏ ở Batch 06): dạng mới sẵn sàng bắn ngay như trước
    void OnEnable()
    {
        _timer.SetReady(this.GetInterval());
        _canShoot = true;
        _burstRemaining = 0;
    }

}

