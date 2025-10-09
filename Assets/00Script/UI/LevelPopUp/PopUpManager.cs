using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PopUpManager : MonoBehaviour
{
    #region Singleton
    private static PopUpManager _instance;
    public static PopUpManager Instance => _instance;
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
    public List<UpgradeStats> BaseOptions = new();
    int rand = 0;
    //lấy n số option:
    public List<UpgradeStats> GetOptions(int n)
    {
        List<UpgradeStats> TempOptions = new();
        TempOptions = new(BaseOptions);
        List<UpgradeStats> RealOptions = new();

        for (int i = 0; i < n; i++)
        {
            rand = Random.Range(0, TempOptions.Count);
            RealOptions.Add(TempOptions[rand]);
            TempOptions.Remove(TempOptions[rand]);
        }
        return RealOptions;
    }

}
