using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class PlayerController : MonoBehaviour
{
    Rigidbody2D _rigi;
    // Anti OffScreen:
    [SerializeField] float _playerSpeed, _offScreenDistance;
    [SerializeField] GameObject _spriteBG;
    float _top, _bottom, _right, _left;

    // chỉ số chung:
    [SerializeField]
    float _dashBoost, _dashTime = 0.15f, _timeDashCount,_dashCoolDown = 3f;
    float   _timeCounting;
    // làm dashing:
    [SerializeField] bool _isDashing;
    TrailRenderer _trailRenderer;

    // thanh máu:
    [SerializeField] Image _hpBar;
    [SerializeField] TextMeshProUGUI _textOnHpBar;
    //animation:
    Animator _anim;
    Faction _from = Faction.Player;
    PlayerStats _stats;
    public Faction From => _from;
    // HUD đọc mỗi frame thay vì nhận event (docs/UI-Contract.md)
    // Đang dash thì hồi chiêu chưa bắt đầu (GDD PLY-1)
    public float DashCooldownRemaining => _isDashing ? DashCooldownDuration : Mathf.Max(0f, _timeCounting);
    public bool IsDashing => _isDashing;
    public float DashCooldownDuration => _stats.Get(StatType.DashCooldown);

    void Awake()
    {
        _rigi = this.GetComponent<Rigidbody2D>();
        // Dash nhanh không được xuyên vật cản giữa hai bước physics (GDD NAV-1)
        _rigi.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        _trailRenderer = this.GetComponent<TrailRenderer>();
        this.GetPositionOnSprite();

        //animation:
        _anim = this.GetComponent<Animator>();

        // Stat gốc vẫn lấy từ field trên prefab (GDD B01, B04)
        _stats = PlayerStats.GetOrAdd(this.gameObject);
        _stats.SetBase(StatType.MoveSpeed, _playerSpeed);
        _stats.SetBase(StatType.DashCooldown, _dashCoolDown);
    }
    void Start()
    {
        // Vật cản, flow field của map này; bị hủy cùng map (GDD MAP-1, NAV)
        Bounds bounds = _spriteBG.GetComponent<SpriteRenderer>().bounds;
        string mapId = RunController.Instance != null ? RunController.Instance.MapId : "unknown";
        MapRuntime.Create(this.transform.root, this.transform, bounds, mapId);
    }
    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_ReduceDashCoolDown, ReduceDashCoolDown);
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_ReduceDashCoolDown, ReduceDashCoolDown);
    }
    void Update()
    {
        this.PlayerMove();
        this.PlayerDash();
        this.UpdatePlayerAnimation();
        this.AntiPlayerOffScreen();
        _timeDashCount -= Time.deltaTime;
        _timeCounting -= Time.deltaTime;
        
   
    }
    void PlayerMove()
    {
        Vector2 movement = this.ReadMoveInput();
        float speed = _stats.Get(StatType.MoveSpeed);
        if (_isDashing) speed += _dashBoost;
        _rigi.linearVelocity = movement * speed;
        // this.PlayerRotation();

    }

    void PlayerDash()
    {
        // Không có hướng di chuyển thì không dash, không tốn hồi chiêu (GDD PLY-1)
        if (Input.GetKeyDown(KeyCode.E) && !_isDashing && _timeCounting <= 0
            && this.ReadMoveInput() != Vector2.zero)
        {
            _timeDashCount = _dashTime; // thời gian dash
            _isDashing = true;
            _trailRenderer.emitting = true;
        }
        if (_isDashing && _timeDashCount <= 0)
        {
            _isDashing = false;
            _trailRenderer.emitting = false;
            // Hồi chiêu bắt đầu khi dash kết thúc (GDD PLY-1)
            _timeCounting = _stats.Get(StatType.DashCooldown);
        }

    }
    Vector2 ReadMoveInput()
    {
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }
    void UpdatePlayerAnimation()
    {
        if (_rigi.linearVelocity != Vector2.zero )
        {
            _anim.SetBool("Running", true);

        }
        else
            _anim.SetBool("Running", false);
    }
    void GetPositionOnSprite()
    {
        //bounds là một hộp bao quanh sprite trong World Space 
        // (tức là tọa độ thật ngoài thế giới, không phải local).
        Bounds _bounds = _spriteBG.GetComponent<SpriteRenderer>().bounds;

        //lấy tọa độ 4 góc của sprite + chỉnh cho nó cách 1 đoạn từ cạnh 
        _top = _bounds.max.y - _offScreenDistance;
        _bottom = _bounds.min.y + _offScreenDistance;
        _right = _bounds.max.x - _offScreenDistance;
        _left = _bounds.min.x + _offScreenDistance;
    }
    void AntiPlayerOffScreen()
    {
        Vector2 PlayerPos = this.transform.position;

        // với giá trị là PlayerPos. thì trả ra theo min max

        PlayerPos.x = Mathf.Clamp(PlayerPos.x, _left, _right);
        PlayerPos.y = Mathf.Clamp(PlayerPos.y, _bottom, _top);
        //VD: nếu cái pos.x < _ left => nó sẽ bị giật về = left
        this.transform.position = PlayerPos;

    }
     void ReduceDashCoolDown(object[] data)
    {
        // Nâng cấp cũ (B25) tới khi Upgrade Pool thay: đổi giá trị gốc, giữ đúng công thức cũ
        float coolDown = _stats.GetBase(StatType.DashCooldown);
        if (coolDown > 1.5f)
            _stats.SetBase(StatType.DashCooldown, coolDown - coolDown * (float)data[0]);
    }



}
