using UnityEngine;

// W06 Bomb: mỗi lượt thả bom tại vị trí player, không cần mục tiêu (GDD W06). Nhiều bom: quả đầu ở vị trí
// player, các quả sau chia đều trên vòng bán kính k_SpreadRadius quanh đó (P41 Provisional)
public class BombWeapon : SubWeaponBehaviour
{
    const float k_SpreadRadius = 0.8f;

    static BombObject _template;

    AttackTimer _timer;

    protected override void OnInit()
    {
        if (_template == null)
        {
            _template = BombObject.CreateTemplate(Runtime.Definition.PlaceholderColor);
        }
        _timer.SetReady(Runtime.GetInterval());
    }

    void Update()
    {
        _timer.Advance(Time.deltaTime);
        int drops = _timer.Consume(Runtime.GetInterval());
        for (int i = 0; i < drops; i++)
        {
            this.DropBombs();
        }
    }

    void DropBombs()
    {
        Vector2 center = Owner.position;
        int count = Runtime.GetProjectileCount();
        int ringCount = Mathf.Max(1, count - 1);
        for (int i = 0; i < count; i++)
        {
            Vector2 position = center;
            if (i > 0)
            {
                float radians = 2f * Mathf.PI * (i - 1) / ringCount;
                position += new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * k_SpreadRadius;
            }
            this.Drop(position);
        }
    }

    // Bom giữ giá trị lúc thả, kể cả khi trạng thái Powered đổi sau đó (P38 Provisional)
    void Drop(Vector2 position)
    {
        GameObject bomb = ObjectPooling.Instant.GetObjects(_template.gameObject);
        bomb.transform.position = position;
        bomb.GetComponent<BombObject>().Setup(Owner,
            Runtime.Get(StatType.FuseDuration),
            Runtime.Get(StatType.Area),
            Runtime.Get(StatType.Damage),
            Runtime.Get(StatType.Knockback),
            Runtime.GetCount(StatType.ExplosionCount));
        bomb.SetActive(true);
    }
}
