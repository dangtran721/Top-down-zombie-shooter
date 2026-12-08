using UnityEngine;

// Bay thẳng, chạm địch đầu tiên thì nổ: sát thương đồng đều trong vùng nổ, không có sát thương trúng
// trực tiếp riêng (GDD W02). Bay hết tầm mà không chạm thì biến mất không nổ (Provisional)
public class FireballProjectile : MonoBehaviour
{
    Rigidbody2D _body;
    WeaponDefinition _weapon;
    Transform _owner;
    Vector2 _direction;
    float _damage, _speed, _distanceLeft, _radius, _knockback;

    void Awake()
    {
        _body = this.GetComponent<Rigidbody2D>();
    }

    public void Setup(WeaponDefinition weapon, Transform owner, Vector2 direction, float damage, float speed, float range, float radius,
        float knockback)
    {
        _weapon = weapon;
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
        // Chạm vật cản thì nổ tại chỗ (GDD P17 Provisional)
        if (other.TryGetComponent<Obstacle>(out _) || WeaponHit.IsEnemy(other, out _))
        {
            this.Explode();
        }
    }

    void Explode()
    {
        Vector2 center = _body.position;
        WeaponHit.DealArea(center, _radius, _damage, _knockback, _weapon);
        Placeholder.ShowExplosion(center, _radius, new Color(1f, 0.5f, 0.1f, 0.5f));
        this.gameObject.SetActive(false);
    }

}
