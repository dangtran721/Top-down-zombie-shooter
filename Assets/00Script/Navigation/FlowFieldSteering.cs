using UnityEngine;

// Cho quái đi vòng vật cản theo flow field (GDD NAV-2). Chạy sau EnemyController.Update: giữ tốc độ quái
// đã đặt, chỉ đổi hướng; không sửa EnemyController. Quái xuyên vật cản, đang bị khóa di chuyển (knockback,
// skill boss) hoặc đứng trong tầm đánh thì để nguyên
public class FlowFieldSteering : MonoBehaviour
{
    EnemyController _controller;
    Rigidbody2D _body;
    ObstaclePhasing _phasing;

    void Awake()
    {
        _controller = this.GetComponent<EnemyController>();
        _body = this.GetComponent<Rigidbody2D>();
        _phasing = this.GetComponent<ObstaclePhasing>();
    }

    public static void Ensure(GameObject enemy)
    {
        if (!enemy.TryGetComponent(out FlowFieldSteering _)) enemy.AddComponent<FlowFieldSteering>();
    }

    void LateUpdate()
    {
        MapRuntime map = MapRuntime.Active;
        if (map == null || _controller == null || _controller.MovementLocked) return;
        if (_phasing != null && _phasing.IsPhasing) return;

        Vector2 velocity = _body.linearVelocity;
        float speed = velocity.magnitude;
        if (speed < 0.001f) return;
        if (map.TryGetDirection(_body.position, out Vector2 direction))
        {
            _body.linearVelocity = direction * speed;
        }
    }
}
