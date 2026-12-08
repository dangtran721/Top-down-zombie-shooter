using UnityEngine;

// One balloon of W06 Water Balloon, a pooled prefab (static art, no collider). Its landing point is fixed when thrown;
// it flies in an arc over obstacles and bursts on landing: uniform damage once per enemy inside the radius, through
// obstacles, with radial knockback (GDD P48). Enemies that walk in after the burst take nothing
public class WaterBalloon : MonoBehaviour
{
    // Visual arc only: peak height per unit of throw distance, and the lowest peak
    const float k_ArcHeightPerUnit = 0.3f;
    const float k_MinArcHeight = 0.5f;

    WeaponDefinition _weapon;
    Transform _owner;
    Vector2 _start, _landing;
    float _elapsed, _duration, _arcHeight;
    float _damage, _radius, _knockback;
    Vector3 _baseScale;
    bool _hasBaseScale;

    public void Launch(WeaponDefinition weapon, Transform owner, Vector2 start, Vector2 landing, float duration, float damage, float radius,
        float knockback, float scale)
    {
        if (!_hasBaseScale)
        {
            _baseScale = transform.localScale;
            _hasBaseScale = true;
        }
        _weapon = weapon;
        _owner = owner;
        _start = start;
        _landing = landing;
        _elapsed = 0f;
        _duration = Mathf.Max(0.01f, duration);
        _arcHeight = Mathf.Max(k_MinArcHeight, Vector2.Distance(start, landing) * k_ArcHeightPerUnit);
        _damage = damage;
        _radius = radius;
        _knockback = knockback;
        transform.localScale = _baseScale * scale;
        transform.position = start;
        gameObject.SetActive(true);
    }

    void Update()
    {
        // The run ended and the Hero is gone: drop the balloon without a burst
        if (_owner == null)
        {
            gameObject.SetActive(false);
            return;
        }

        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);
        Vector2 ground = Vector2.Lerp(_start, _landing, t);
        transform.position = ground + Vector2.up * (4f * _arcHeight * t * (1f - t));
        if (t < 1f) return;

        WeaponHit.DealArea(_landing, _radius, _damage, _knockback, _weapon);
        // Temporary burst visual until the combat prefabs replace runtime placeholders (Batch B)
        Placeholder.ShowExplosion(_landing, _radius, new Color(0.3f, 0.6f, 1f, 0.5f));
        gameObject.SetActive(false);
    }
}
