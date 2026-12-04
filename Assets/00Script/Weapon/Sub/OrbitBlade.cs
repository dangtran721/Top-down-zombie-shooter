using UnityEngine;

// Một lưỡi của Orbiting Blade. Là object gốc (không làm con của Player) với Rigidbody2D kinematic riêng,
// để collider của lưỡi không gộp vào Rigidbody2D của Player; vũ khí hủy lưỡi khi bị hủy
public class OrbitBlade : MonoBehaviour
{
    OrbitingBladeWeapon _weapon;
    Rigidbody2D _body;
    Vector2 _target;

    public static OrbitBlade Create(OrbitingBladeWeapon weapon, Color color, Vector2 position)
    {
        GameObject blade = new("OrbitBlade");
        blade.transform.position = position;
        SpriteRenderer renderer = blade.AddComponent<SpriteRenderer>();
        renderer.sprite = Placeholder.Square;
        renderer.color = color;
        renderer.sortingOrder = 6;
        blade.transform.localScale = new Vector3(0.7f, 0.25f, 1f);

        BoxCollider2D collider = blade.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;

        Rigidbody2D body = blade.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        OrbitBlade component = blade.AddComponent<OrbitBlade>();
        component._weapon = weapon;
        component._body = body;
        component._target = position;
        return component;
    }

    public void SetTarget(Vector2 target)
    {
        _target = target;
    }

    void FixedUpdate()
    {
        Vector2 offset = _target - _body.position;
        _body.MovePosition(_target);
        if (offset.sqrMagnitude > 0.0001f)
        {
            _body.MoveRotation(Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg + 90f);
        }
    }

    // Stay để địch còn đứng trong lưỡi vẫn bị đánh lại khi hết Hit Cooldown, không phải mỗi frame
    void OnTriggerStay2D(Collider2D other)
    {
        if (_weapon == null || !WeaponHit.IsEnemy(other, out DamageReceiverControl enemy)) return;
        _weapon.TryHit(enemy, _body.position);
    }
}
