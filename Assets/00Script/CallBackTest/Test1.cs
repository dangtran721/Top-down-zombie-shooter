using System;
using UnityEngine;

public class Test1 : MonoBehaviour
{
    #region Singleton
    private static Test1 _instance;
    public static Test1 Instance => _instance;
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
    Action<string> test;
    public void ttest(Action<string> callback)
    {
        callback.Invoke("test1");
    }
}
