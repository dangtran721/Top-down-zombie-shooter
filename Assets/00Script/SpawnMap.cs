using System;
using Unity.VisualScripting;
using UnityEngine;

   
public class SpawnMap : MonoBehaviour
{
   [SerializeField] public GameObject TempMap;
    [SerializeField] GameObject[] MapPrefaps;

    void MapSpawner(object[] data)
    {
        if (MapPrefaps[(int)data[0]] == null)
        {
            Debug.Log("This map is not ready");
            return;
        }

        if (MapPrefaps[(int)data[0]] != null)
        {
            TempMap = Instantiate(MapPrefaps[(int)data[0]]);
            TempMap.SetActive(true);
            EventBus.Instance.Notify("ResetMap");
            // mở nhạc theo số map:
            EventBus.Instance.Notify("MapMusic",(int)data[0]);
        }
    }
     void OnEnable()
    {
        EventBus.Instance.Sub("SpawnMaps", MapSpawner);
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub("SpawnMaps", MapSpawner);
    }
}
