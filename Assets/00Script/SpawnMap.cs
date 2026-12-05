using System;
using Unity.VisualScripting;
using UnityEngine;

   
public class SpawnMap : MonoBehaviour
{
   [SerializeField] public GameObject TempMap;
    [SerializeField] GameObject[] MapPrefaps;

    // Map chưa có prefab là map khóa (GDD FLW-1)
    public bool IsMapReady(int index)
    {
        return index >= 0 && index < MapPrefaps.Length && MapPrefaps[index] != null;
    }

    void MapSpawner(object[] data)
    {
        if (!this.IsMapReady((int)data[0]))
        {
            Debug.LogWarning("This map is not ready");
            return;
        }

        TempMap = Instantiate(MapPrefaps[(int)data[0]]);
        TempMap.SetActive(true);
        EventBus.Instance.Notify(EventKeys.k_ResetMap);
        // mở nhạc theo số map:
        EventBus.Instance.Notify(EventKeys.k_MapMusic,(int)data[0]);
    }
     void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_SpawnMaps, MapSpawner);
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_SpawnMaps, MapSpawner);
    }
}
