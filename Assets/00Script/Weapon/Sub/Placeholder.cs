using UnityEngine;

// Short combat visuals spawned from the static prefabs in CombatPrefabLibrary until real VFX exist.
// Gameplay colliders stay independent of these sprites (GDD Art direction)
public static class Placeholder
{
    const float k_ExplosionSeconds = 0.2f;
    const float k_BoltThickness = 0.12f;

    // Pooled burst circle that hides itself after a moment
    public static void ShowExplosion(Vector2 center, float radius, Color color)
    {
        ExplosionVisual prefab = CombatPrefabLibrary.Get(library => library.Explosion, "Explosion");
        if (prefab == null) return;
        GameObject explosion = ObjectPooling.Instant.GetObjects(prefab.gameObject);
        explosion.transform.position = center;
        explosion.transform.localScale = Vector3.one * radius * 2f;
        explosion.GetComponentInChildren<SpriteRenderer>(true).color = color;
        explosion.GetComponent<ExplosionVisual>().Play(k_ExplosionSeconds);
        explosion.SetActive(true);
    }

    // Bolt segment from one point to another that hides itself after a moment
    public static void ShowBolt(Vector2 from, Vector2 to, Color color, float seconds)
    {
        ExplosionVisual prefab = CombatPrefabLibrary.Get(library => library.Bolt, "Bolt");
        if (prefab == null) return;
        GameObject bolt = ObjectPooling.Instant.GetObjects(prefab.gameObject);
        Vector2 delta = to - from;
        bolt.transform.SetPositionAndRotation((from + to) * 0.5f,
            Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg));
        bolt.transform.localScale = new Vector3(delta.magnitude, k_BoltThickness, 1f);
        bolt.GetComponentInChildren<SpriteRenderer>(true).color = color;
        bolt.GetComponent<ExplosionVisual>().Play(seconds);
        bolt.SetActive(true);
    }
}
