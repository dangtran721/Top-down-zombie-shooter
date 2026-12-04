using UnityEngine;

// Đẩy lùi địch (GDD CMB-3): Final = Raw × (1 − kháng). Được thêm lúc chạy khi địch trúng đòn đầu tiên,
// nên không cần sửa prefab; thêm sẵn vào prefab thì chỉnh được kháng trong Inspector (B42)
public class KnockbackReceiver : MonoBehaviour
{
    // Giá trị thử: lực 1 đẩy với 4 unit/s trong 0,15 s; boss kháng 70% (B42)
    const float k_Duration = 0.15f;
    const float k_SpeedPerForce = 4f;
    const float k_DefaultBossResistance = 0.7f;

    [Range(0f, 1f)]
    [SerializeField] float _resistance;

    EnemyController _controller;
    Rigidbody2D _rigidbody;
    Vector2 _velocity;
    float _remaining;
    bool _isBoss;

    void Awake()
    {
        _controller = this.GetComponent<EnemyController>();
        _rigidbody = this.GetComponent<Rigidbody2D>();
        _isBoss = this.GetComponent<BossDamageReceiver>() != null;
    }

    void Update()
    {
        if (_remaining <= 0f || _isBoss) return;
        _remaining -= Time.deltaTime;
        if (_remaining <= 0f) this.Release();
    }

    // Boss không dùng MovementLocked (skill của boss đang dùng nó): cộng thẳng độ dời vào vị trí
    void FixedUpdate()
    {
        if (_remaining <= 0f || !_isBoss) return;
        // Boss đang dùng skill thì dừng bị đẩy (GDD P42 Provisional)
        if (_controller != null && _controller.MovementLocked)
        {
            _remaining = 0f;
            return;
        }
        _rigidbody.position += _velocity * Time.fixedDeltaTime;
        _remaining -= Time.fixedDeltaTime;
    }

    void OnDisable()
    {
        if (_remaining > 0f && !_isBoss) this.Release();
        _remaining = 0f;
    }

    public static void Push(DamageReceiverControl target, Vector2 direction, float force)
    {
        if (force <= 0f || !target.isActiveAndEnabled) return;
        if (!target.TryGetComponent(out KnockbackReceiver receiver))
        {
            receiver = target.gameObject.AddComponent<KnockbackReceiver>();
            if (receiver._isBoss) receiver._resistance = k_DefaultBossResistance;
        }
        receiver.Apply(direction, force);
    }

    void Apply(Vector2 direction, float force)
    {
        if (_controller == null || _rigidbody == null || direction == Vector2.zero) return;
        float finalForce = force * (1f - _resistance);
        if (finalForce <= 0f) return;
        // Boss đang dùng skill không bị đẩy (P42 Provisional)
        if (_isBoss && _controller.MovementLocked) return;

        _velocity = direction.normalized * finalForce * k_SpeedPerForce;
        _remaining = k_Duration;
        if (_isBoss) return;

        _controller.MovementLocked = true;
        _rigidbody.linearVelocity = _velocity;
    }

    void Release()
    {
        _remaining = 0f;
        if (_controller != null) _controller.MovementLocked = false;
    }
}
