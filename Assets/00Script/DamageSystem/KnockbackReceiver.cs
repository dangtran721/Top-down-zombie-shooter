using UnityEngine;

// Đẩy lùi quái thường (GDD CMB-3, P26 Provisional): khóa di chuyển một lúc và đặt vận tốc ra xa nguồn đòn.
// Được thêm lúc chạy khi quái trúng đòn đầu tiên, nên không cần sửa prefab quái
public class KnockbackReceiver : MonoBehaviour
{
    // Giá trị thử: lực 1 đẩy với 4 unit/s trong 0,15 s
    const float k_Duration = 0.15f;
    const float k_SpeedPerForce = 4f;

    EnemyController _controller;
    Rigidbody2D _rigidbody;
    float _remaining;

    void Awake()
    {
        _controller = this.GetComponent<EnemyController>();
        _rigidbody = this.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (_remaining <= 0f) return;
        _remaining -= Time.deltaTime;
        if (_remaining <= 0f) this.Release();
    }

    void OnDisable()
    {
        if (_remaining > 0f) this.Release();
    }

    // Boss không bị đẩy (P26 Provisional), nên không đụng MovementLocked mà skill boss đang dùng
    public static void Push(DamageReceiverControl target, Vector2 direction, float force)
    {
        if (force <= 0f || target is BossDamageReceiver || !target.isActiveAndEnabled) return;
        if (!target.TryGetComponent(out KnockbackReceiver receiver))
        {
            receiver = target.gameObject.AddComponent<KnockbackReceiver>();
        }
        receiver.Apply(direction, force);
    }

    void Apply(Vector2 direction, float force)
    {
        if (_controller == null || _rigidbody == null || direction == Vector2.zero) return;
        _controller.MovementLocked = true;
        _rigidbody.linearVelocity = direction.normalized * force * k_SpeedPerForce;
        _remaining = k_Duration;
    }

    void Release()
    {
        _remaining = 0f;
        if (_controller != null) _controller.MovementLocked = false;
    }
}
