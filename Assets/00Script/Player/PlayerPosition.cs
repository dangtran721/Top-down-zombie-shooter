using UnityEngine;

public class PlayerPosition : MonoBehaviour
{
    void Awake()
    {
        // truyền player pos
        EventBus.Instance.Notify(EventKeys.k_PlayerSpawned, this.transform);

        // bật thủ công hàm truyền pos
        EventBus.Instance.Sub(EventKeys.k_EventSpawnUpdate, EventSpawned);
    }
    void EventSpawned(object[] data)
    {
        EventBus.Instance.Notify(EventKeys.k_PlayerSpawned, this.transform);
    }
    void OnDestroy()
    {
        EventBus.Instance.Unsub(EventKeys.k_EventSpawnUpdate, EventSpawned);
    }
}
