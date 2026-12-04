using UnityEngine;

public class Magnet : MonoBehaviour
{
    CircleCollider2D _area;
    PlayerStats _stats;

    void Start()
    {
        // Bán kính collider trên prefab là Magnet Range gốc (GDD B28); Tome Magnet đổi qua PlayerStats
        if (!TryGetComponent(out _area)) return;
        PlayerController player = GetComponentInParent<PlayerController>();
        if (player == null) return;

        _stats = PlayerStats.GetOrAdd(player.gameObject);
        _stats.SetBase(StatType.MagnetRange, _area.radius);
        _stats.Changed += OnStatsChanged;
    }
    void OnDestroy()
    {
        if (_stats != null) _stats.Changed -= OnStatsChanged;
    }
    void OnStatsChanged()
    {
        _area.radius = _stats.Get(StatType.MagnetRange);
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col != null &&
        col.gameObject.TryGetComponent<ICollect>(out var collectible))
        {
            collectible.Attractive(this.transform);
        }
    }
     void OnTriggerStay2D(Collider2D col)
    {
        if (col != null &&
        col.gameObject.TryGetComponent<ICollect>(out var collectible))
        {
                collectible.Attractive(this.transform);
        }
    }
}
