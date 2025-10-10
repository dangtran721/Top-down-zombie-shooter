using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-10000)]    // chạy siêu sớm

public class ObjectPooling : MonoBehaviour
{
    #region Singleton
        
    
    private static ObjectPooling _instant;
    public static ObjectPooling Instant => _instant;

    void Awake()
    {
        if (_instant == null) _instant = this;
        else if (_instant.gameObject.GetInstanceID() !=
         Instant.gameObject.GetInstanceID())
            Destroy(this.gameObject);
    }
    #endregion

    Dictionary<GameObject, List<GameObject>> _pools = new();
    public Dictionary<GameObject, List<GameObject>> Pools => _pools;
    public GameObject GetObjects(GameObject key)
    {
        List<GameObject> list = new();
        if (!_pools.ContainsKey(key))
        {
            _pools.Add(key, list);
        }
        else
        {
            list = _pools[key];
        }
        foreach (GameObject g in list)
        {
            if (g.activeSelf)
            {
                continue;
            }
            return g;
        }
        GameObject g2 = Instantiate(key);
        g2.SetActive(false);
        list.Add(g2);
        return g2;
    }
  public void DeactivateAllOf(GameObject prefab)
    {
        if (!_pools.TryGetValue(prefab, out var list) || list.Count == 0) return;

        var snapshot = list.ToArray();       // 🔒 snapshot an toàn
        foreach (var go in snapshot)
        {
            if (go == null || go.Equals(null)) continue;
            if (go.activeSelf) go.SetActive(false);
        }
    }
}
