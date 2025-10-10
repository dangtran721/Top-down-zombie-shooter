using UnityEngine;

public class PlayerPosition : MonoBehaviour
{
    void Awake()
    {
        // truyền player pos
        EventBus.Instance.Notify("PlayerSpawned", this.transform);

        // bật thủ công hàm truyền pos
        EventBus.Instance.Sub("EventSpawnUpdate", EventSpawned);
    }
    void EventSpawned(object[] data)
    {
        EventBus.Instance.Notify("PlayerSpawned", this.transform);
        Debug.Log("Player pOS");
    }
    void OnDestroy()
    {
        EventBus.Instance.Unsub("EventSpawnUpdate", EventSpawned);
    }
}
