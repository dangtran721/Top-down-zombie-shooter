using UnityEngine;

public class FirePos : MonoBehaviour
{
    void Start()
    {
        EventBus.Instance.Notify("FirePos",this.gameObject);
    }

    
}
