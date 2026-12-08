using UnityEngine;

// One hand of W05 Erasing Hand, a pooled prefab (static art, no collider). It sits on its target, ignores obstacles,
// never blocks the target's movement and deals damage once at impact, with no knockback and no area (GDD R14).
// A target that dies before impact cancels the damage; the hand does not pick another target
public class ErasingHand : MonoBehaviour
{
    WeaponDefinition _weapon;
    DamageReceiverControl _target;
    float _damage;
    float _impactTime;
    Vector3 _baseScale;
    bool _hasBaseScale;

    public void Begin(WeaponDefinition weapon, DamageReceiverControl target, float damage, float impactDelay, float scale)
    {
        if (!_hasBaseScale)
        {
            _baseScale = transform.localScale;
            _hasBaseScale = true;
        }
        _weapon = weapon;
        _target = target;
        _damage = damage;
        _impactTime = Time.time + impactDelay;
        transform.localScale = _baseScale * scale;
        transform.position = target.transform.position;
        gameObject.SetActive(true);
    }

    void LateUpdate()
    {
        if (!IsTargetAlive())
        {
            this.Finish();
            return;
        }
        transform.position = _target.transform.position;
        if (Time.time < _impactTime) return;

        WeaponHit.Deal(_target, _damage, _target.transform.position, 0f, _weapon);
        this.Finish();
    }

    bool IsTargetAlive()
    {
        return _target != null && _target.isActiveAndEnabled && _target.Hp > 0f;
    }

    void Finish()
    {
        _target = null;
        _weapon = null;
        gameObject.SetActive(false);
    }
}
