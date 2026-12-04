using UnityEngine;

// Bay thẳng, chạm địch đầu tiên thì nổ: sát thương đồng đều trong vùng nổ, không có sát thương trúng
// trực tiếp riêng (GDD W02). Bay hết tầm mà không chạm thì biến mất không nổ (Provisional)
public class FireballProjectile : MonoBehaviour
{
    const float k_ExplosionVisualSeconds = 0.2f;

    static ExplosionVisual _explosionTemplate;

    Rigidbody2D _body;
    Transform _owner;
    Vector2 _direction;
    float _damage, _speed, _distanceLeft, _radius, _knockback;

    void Awake()
    {
        _body = this.GetComponent<Rigidbody2D>();
    }

    public void Setup(Transform owner, Vector2 direction, float damage, float speed, float range, float radius,
        float knockback)
    {
        _owner = owner;
        _direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        _damage = damage;
        _speed = speed;
        _distanceLeft = range;
        _radius = radius;
        _knockback = knockback;
    }

    void FixedUpdate()
    {
        if (_owner == null)
        {
            this.gameObject.SetActive(false);
            return;
        }

        float step = _speed * Time.fixedDeltaTime;
        _body.MovePosition(_body.position + _direction * step);
        _distanceLeft -= step;
        if (_distanceLeft <= 0f) this.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!WeaponHit.IsEnemy(other, out _)) return;
        this.Explode();
    }

    void Explode()
    {
        Vector2 center = _body.position;
        WeaponHit.DealArea(center, _radius, _damage, _knockback);
        this.ShowExplosion(center);
        this.gameObject.SetActive(false);
    }

    void ShowExplosion(Vector2 center)
    {
        if (_explosionTemplate == null)
        {
            GameObject template = new("FireballExplosion");
            template.SetActive(false);
            Placeholder.AddCircle(template, new Color(1f, 0.5f, 0.1f, 0.5f), 1f, -1);
            _explosionTemplate = template.AddComponent<ExplosionVisual>();
        }
        GameObject explosion = ObjectPooling.Instant.GetObjects(_explosionTemplate.gameObject);
        explosion.transform.position = center;
        explosion.transform.localScale = Vector3.one * _radius * 2f;
        explosion.GetComponent<ExplosionVisual>().Play(k_ExplosionVisualSeconds);
        explosion.SetActive(true);
    }
}
