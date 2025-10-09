using UnityEngine;

public class Magnet : MonoBehaviour
{
    // Transform _target;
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
