using UnityEngine;

// Quái xuyên vật cản (GDD ENM-5): bỏ va chạm với mọi vật cản của map và đuổi thẳng. Gắn lúc spawn lên quái
// thường lấy từ pool (chưa có prefab riêng, P29); hình mờ đi để nhận ra. Thông số, wave xuất hiện: B41 thử
public class ObstaclePhasing : MonoBehaviour
{
    const float k_PhasingAlpha = 0.55f;

    Collider2D[] _colliders;
    SpriteRenderer[] _renderers;
    Color[] _baseColors;

    public bool IsPhasing { get; private set; }

    // Gắn lúc quái còn tắt trong pool nên Awake chưa chạy; khởi tạo khi cần
    void Init()
    {
        if (_colliders != null) return;
        _colliders = this.GetComponents<Collider2D>();
        _renderers = this.GetComponentsInChildren<SpriteRenderer>(true);
        _baseColors = new Color[_renderers.Length];
        for (int i = 0; i < _renderers.Length; i++)
        {
            _baseColors[i] = _renderers[i].color;
        }
    }

    public static void Apply(GameObject enemy, bool isPhasing)
    {
        if (!enemy.TryGetComponent(out ObstaclePhasing phasing))
        {
            phasing = enemy.AddComponent<ObstaclePhasing>();
        }
        phasing.SetPhasing(isPhasing);
    }

    void SetPhasing(bool isPhasing)
    {
        this.Init();
        IsPhasing = isPhasing;
        MapRuntime map = MapRuntime.Active;
        if (map != null)
        {
            foreach (Collider2D obstacle in map.ObstacleColliders)
            {
                if (obstacle == null) continue;
                foreach (Collider2D own in _colliders)
                {
                    Physics2D.IgnoreCollision(own, obstacle, isPhasing);
                }
            }
        }
        for (int i = 0; i < _renderers.Length; i++)
        {
            Color color = _baseColors[i];
            if (isPhasing) color.a *= k_PhasingAlpha;
            _renderers[i].color = color;
        }
    }
}
