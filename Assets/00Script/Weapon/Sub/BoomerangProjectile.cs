using System.Collections.Generic;
using UnityEngine;

// Bay thẳng một quãng rồi quay về vị trí hiện tại của player; xuyên địch. Hitting an obstacle on the way out bounces
// it back: the return starts at once; hitting one on the way back ends it there (GDD WPN-8, R18, P64).
// Mỗi địch nhận sát thương tối đa một lần ở lượt đi và một lần ở lượt về (GDD W01)
public class BoomerangProjectile : MonoBehaviour
{
    const float k_CatchDistance = 0.3f;
    const float k_SpinDegreesPerSecond = 720f;

    readonly HashSet<DamageReceiverControl> _hitOutbound = new();
    readonly HashSet<DamageReceiverControl> _hitReturn = new();
    Rigidbody2D _body;
    WeaponDefinition _weapon;
    Transform _owner;
    Vector2 _direction;
    float _damage, _speed, _distanceLeft, _knockback;
    bool _isReturning;
    // Physics step of the bounce: other wall pieces touched in the same step belong to the same wall
    float _bounceTime = -1f;

    void Awake()
    {
        _body = this.GetComponent<Rigidbody2D>();
    }

    public void Setup(WeaponDefinition weapon, Transform owner, Vector2 direction, float damage, float speed, float distance, float knockback)
    {
        _weapon = weapon;
        _owner = owner;
        _direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        _damage = damage;
        _speed = speed;
        _distanceLeft = distance;
        _knockback = knockback;
        _isReturning = false;
        _bounceTime = -1f;
        _hitOutbound.Clear();
        _hitReturn.Clear();
    }

    void FixedUpdate()
    {
        // Player bị hủy khi hết lượt thì projectile cũng tắt
        if (_owner == null)
        {
            this.gameObject.SetActive(false);
            return;
        }

        Vector2 position = _body.position;
        float step = _speed * Time.fixedDeltaTime;
        if (!_isReturning)
        {
            _body.MovePosition(position + _direction * step);
            _distanceLeft -= step;
            if (_distanceLeft <= 0f) _isReturning = true;
        }
        else
        {
            Vector2 toOwner = (Vector2)_owner.position - position;
            if (toOwner.magnitude <= k_CatchDistance + step)
            {
                this.gameObject.SetActive(false);
                return;
            }
            _body.MovePosition(position + toOwner.normalized * step);
        }
        _body.MoveRotation(_body.rotation + k_SpinDegreesPerSecond * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Obstacle>(out _))
        {
            if (!_isReturning)
            {
                _isReturning = true;
                _bounceTime = Time.fixedTime;
            }
            else if (Time.fixedTime > _bounceTime)
            {
                this.gameObject.SetActive(false);
            }
            return;
        }
        if (!WeaponHit.IsEnemy(other, out DamageReceiverControl enemy)) return;
        HashSet<DamageReceiverControl> hits = _isReturning ? _hitReturn : _hitOutbound;
        if (!hits.Add(enemy)) return;
        WeaponHit.Deal(enemy, _damage, _body.position, _knockback, _weapon);
    }
}
