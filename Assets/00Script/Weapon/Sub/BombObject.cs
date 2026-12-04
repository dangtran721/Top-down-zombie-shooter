using UnityEngine;

// Bom nằm yên tại chỗ thả, nổ sau Fuse Duration, sát thương đồng đều trong vùng. Còn lượt nổ (Powered) thì
// nổ lại sau k_RepeatDelay (P41 Provisional). Không có collider: không va chạm, chỉ nổ theo thời gian
public class BombObject : MonoBehaviour
{
    const float k_RepeatDelay = 0.25f;

    Transform _owner;
    float _timeLeft, _radius, _damage, _knockback;
    int _explosionsLeft;

    public static BombObject CreateTemplate(Color color)
    {
        GameObject template = new("Bomb");
        template.SetActive(false);
        Placeholder.AddCircle(template, color, 0.45f);
        return template.AddComponent<BombObject>();
    }

    public void Setup(Transform owner, float fuse, float radius, float damage, float knockback, int explosions)
    {
        _owner = owner;
        _timeLeft = fuse;
        _radius = radius;
        _damage = damage;
        _knockback = knockback;
        _explosionsLeft = Mathf.Max(1, explosions);
    }

    void Update()
    {
        // Player bị hủy khi hết lượt thì bom cũng tắt
        if (_owner == null)
        {
            this.gameObject.SetActive(false);
            return;
        }

        _timeLeft -= Time.deltaTime;
        if (_timeLeft > 0f) return;

        Vector2 center = this.transform.position;
        WeaponHit.DealArea(center, _radius, _damage, _knockback);
        Color flash = new(1f, 0.6f, 0.2f, 0.5f);
        Placeholder.ShowExplosion(center, _radius, flash);

        _explosionsLeft--;
        if (_explosionsLeft > 0)
        {
            _timeLeft = k_RepeatDelay;
            return;
        }
        this.gameObject.SetActive(false);
    }
}
