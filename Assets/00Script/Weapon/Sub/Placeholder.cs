using UnityEngine;

// Hình và template projectile dựng lúc chạy, dùng tới khi UI & Art Agent giao asset thật.
// Collider gameplay độc lập với sprite (GDD Art direction)
public static class Placeholder
{
    const int k_TextureSize = 64;
    // Trên nền và địch, dưới UI world-space
    const int k_SortingOrder = 5;

    const float k_ExplosionSeconds = 0.2f;

    static Sprite _circle;
    static Sprite _square;
    static ExplosionVisual _explosionTemplate;
    static ExplosionVisual _boltTemplate;

    public static Sprite Circle
    {
        get
        {
            if (_circle == null) _circle = CreateCircleSprite();
            return _circle;
        }
    }

    public static Sprite Square
    {
        get
        {
            if (_square == null) _square = CreateSquareSprite();
            return _square;
        }
    }

    // Hình nổ trong pool, tự tắt sau một lúc
    public static void ShowExplosion(Vector2 center, float radius, Color color)
    {
        if (_explosionTemplate == null)
        {
            GameObject template = new("Explosion");
            template.SetActive(false);
            AddCircle(template, Color.white, 1f, -1);
            _explosionTemplate = template.AddComponent<ExplosionVisual>();
        }
        GameObject explosion = ObjectPooling.Instant.GetObjects(_explosionTemplate.gameObject);
        explosion.transform.position = center;
        explosion.transform.localScale = Vector3.one * radius * 2f;
        explosion.GetComponent<SpriteRenderer>().color = color;
        explosion.GetComponent<ExplosionVisual>().Play(k_ExplosionSeconds);
        explosion.SetActive(true);
    }

    // Đoạn sét từ from tới to, tự tắt sau một lúc
    public static void ShowBolt(Vector2 from, Vector2 to, Color color, float seconds)
    {
        if (_boltTemplate == null)
        {
            GameObject template = new("Bolt");
            template.SetActive(false);
            SpriteRenderer renderer = template.AddComponent<SpriteRenderer>();
            renderer.sprite = Square;
            renderer.sortingOrder = k_SortingOrder + 1;
            _boltTemplate = template.AddComponent<ExplosionVisual>();
        }
        GameObject bolt = ObjectPooling.Instant.GetObjects(_boltTemplate.gameObject);
        Vector2 delta = to - from;
        bolt.transform.SetPositionAndRotation((from + to) * 0.5f,
            Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg));
        bolt.transform.localScale = new Vector3(delta.magnitude, 0.12f, 1f);
        bolt.GetComponent<SpriteRenderer>().color = color;
        bolt.GetComponent<ExplosionVisual>().Play(seconds);
        bolt.SetActive(true);
    }

    // Sprite đường kính 1 unit: scale = đường kính mong muốn
    public static SpriteRenderer AddCircle(GameObject target, Color color, float diameter, int sortingOffset = 0)
    {
        SpriteRenderer renderer = target.AddComponent<SpriteRenderer>();
        renderer.sprite = Circle;
        renderer.color = color;
        renderer.sortingOrder = k_SortingOrder + sortingOffset;
        target.transform.localScale = Vector3.one * diameter;
        return renderer;
    }

    // Template tắt sẵn để ObjectPooling Instantiate bản sao; collider trigger + Rigidbody2D kinematic
    public static T CreateProjectileTemplate<T>(string name, Color color, float diameter) where T : Component
    {
        GameObject template = new(name);
        template.SetActive(false);
        AddCircle(template, color, diameter);

        CircleCollider2D collider = template.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.5f;

        Rigidbody2D body = template.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        // Kinematic mặc định không nhận trigger với collider tĩnh (vật cản); Fireball cần để nổ khi chạm vật cản
        body.useFullKinematicContacts = true;

        return template.AddComponent<T>();
    }

    static Sprite CreateSquareSprite()
    {
        Texture2D texture = new(4, 4, TextureFormat.RGBA32, false);
        Color32[] pixels = new Color32[16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color32(255, 255, 255, 255);
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
    }

    static Sprite CreateCircleSprite()
    {
        Texture2D texture = new(k_TextureSize, k_TextureSize, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        float radius = k_TextureSize * 0.5f;
        Color32[] pixels = new Color32[k_TextureSize * k_TextureSize];
        for (int y = 0; y < k_TextureSize; y++)
        {
            for (int x = 0; x < k_TextureSize; x++)
            {
                float dx = x + 0.5f - radius;
                float dy = y + 0.5f - radius;
                float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * k_TextureSize + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, k_TextureSize, k_TextureSize), new Vector2(0.5f, 0.5f),
            k_TextureSize);
    }
}
