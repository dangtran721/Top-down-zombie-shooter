using UnityEngine;

// Line of sight through obstacles: how much of the straight segment from a to b lies inside Obstacle colliders
// (GDD WPN-8: Splash Chain does not reach a target behind a wall thicker than its limit). Preallocated buffers,
// no allocation per query
public static class ObstacleSight
{
    // Enemy colliders share the segment, so leave room for a crowd
    const int k_MaxHits = 64;

    static readonly RaycastHit2D[] _forward = new RaycastHit2D[k_MaxHits];
    static readonly RaycastHit2D[] _backward = new RaycastHit2D[k_MaxHits];
    static ContactFilter2D _filter = CreateFilter();

    public static float ThicknessBetween(Vector2 a, Vector2 b)
    {
        int forward = Physics2D.Linecast(a, b, _filter, _forward);
        if (forward == 0) return 0f;
        int backward = Physics2D.Linecast(b, a, _filter, _backward);
        float total = 0f;
        for (int i = 0; i < forward; i++)
        {
            Collider2D obstacle = _forward[i].collider;
            if (!obstacle.TryGetComponent<Obstacle>(out _)) continue;
            // Where the segment leaves this collider: its entry point seen from b, or b itself when b is inside
            Vector2 exit = b;
            for (int j = 0; j < backward; j++)
            {
                if (_backward[j].collider != obstacle) continue;
                exit = _backward[j].point;
                break;
            }
            total += Vector2.Distance(_forward[i].point, exit);
        }
        return total;
    }

    static ContactFilter2D CreateFilter()
    {
        ContactFilter2D filter = ContactFilter2D.noFilter;
        // Obstacles are solid colliders; skipping triggers keeps projectiles and pickups out of the buffer
        filter.useTriggers = false;
        return filter;
    }
}
