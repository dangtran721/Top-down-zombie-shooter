using System.Collections;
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
    public float Damage = 0;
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
        EventBus.Instance.Sub("AddDmg", AddDmg);
        _canShoot = true;
        Damage = Stats.dmg;
    }
    public virtual void Update()
    {
        this.ShootCoolDown();
        this.ShootingAnim();
        this.GunRotation();
    }

    void ShootCoolDown()
    {
        if (Input.GetMouseButton(0) && _canShoot == true)
        {
            _canShoot = false;
            
            Debug.Log("stats.atkspeed: " + Stats.atkSpeed);
            this.Shoot();
            this.FXSpawner();
            this.SfxSpawner();
            StartCoroutine(DelayShoot());
        }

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
    public abstract void Shoot();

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
    void AddDmg(object[] data)
    {
        Damage += (float)data[0];
    }
    IEnumerator DelayShoot()
    {
        yield return new WaitForSeconds(Stats.atkSpeed);
        _canShoot = true;
    }

    void OnDestroy()
    {
        EventBus.Instance.Unsub("AddDmg", AddDmg);
    }
    void OnDisable()
    {
        _canShoot = true;
    }

}

