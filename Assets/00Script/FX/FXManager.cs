using UnityEngine;

public class FXManager : MonoBehaviour
{
    #region Singleton
    static FXManager _instance;
    public static FXManager Instance => _instance;
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;
    }
    #endregion
   [SerializeField] FXLibrary  _library;
    GameObject Prefap;
   
    public void FXSpawner(string name, Vector3 Pos)
    {
        
        Prefap = _library.GetFXByName(name);
        
        GameObject a = ObjectPooling.Instant.GetObjects(Prefap);
        a.transform.position = Pos;
        a.transform.rotation = Quaternion.identity;
        a.transform.parent = this.transform;
        a.SetActive(true);
    }
  
}
