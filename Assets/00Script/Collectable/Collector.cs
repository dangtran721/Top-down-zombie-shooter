using UnityEngine;

public class Collector : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null &&
         collision.TryGetComponent<ICollect>(out ICollect a))
        {
            a.Collect();
            Debug.LogWarning("trigger");
        }
    }
}
