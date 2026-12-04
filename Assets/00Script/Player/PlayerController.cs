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
    public Faction From => _from;

    void Awake()
    {
        _rigi = this.GetComponent<Rigidbody2D>();
        _trailRenderer = this.GetComponent<TrailRenderer>();
        this.GetPositionOnSprite();

        //animation:
        _anim = this.GetComponent<Animator>();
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
        Vector2 movement = _rigi.linearVelocity;
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        _rigi.linearVelocity = movement * _playerSpeed;
        // this.PlayerRotation();

    }

    void PlayerDash()
    {
        if (Input.GetKeyDown(KeyCode.E) && _timeDashCount <= 0 && _timeCounting <=0)
        {
            _playerSpeed += _dashBoost;
            _timeDashCount = _dashTime; // thời gian dash
            _timeCounting = _dashCoolDown; // cooldown
            _isDashing = true;
            _trailRenderer.emitting = true;
        }
        if (_isDashing && _timeDashCount <= 0)
        {
            _playerSpeed -= _dashBoost;
            _isDashing = false;
            _trailRenderer.emitting = false;

        }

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
        if(_dashCoolDown > 1.5f)
        _dashCoolDown -= _dashCoolDown * (float)data[0];
    }



}
