using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-10000)]    // chạy siêu sớm
public class EventBus : MonoBehaviour
{
    #region Singleton
    private static EventBus _instance;
    public static EventBus Instance => _instance;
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
    Dictionary<string, List<Action<object[]>>> _eventList = new();
    public void Sub(string key, Action<object[]> action)
    {
        if (!_eventList.ContainsKey(key))
        {
            _eventList[key] = new List<Action<object[]>>();
        }
        _eventList[key].Add(action);
    }

    public void Unsub(string key, Action<object[]> action)
    {
        if (!_eventList.ContainsKey(key)) return;
        _eventList[key].Remove(action);
    }

    public void Notify(string key, params object[] data)
    {
        if (!_eventList.ContainsKey(key)) return;
        foreach (Action<object[]> item in _eventList[key])
        {
            item.Invoke(data);
        }
    }
    public void NotifyFloat(string key, float value)
    {
        if (!_eventList.ContainsKey(key)) return;
        foreach (Action<object[]> item in _eventList[key])
        {
            item.Invoke(new object[] { value });
        }
    }
    public void NotifyTwoFloat(string key, float value, float value2)
    {
        if (!_eventList.ContainsKey(key)) return;
        foreach (Action<object[]> item in _eventList[key])
        {
            item.Invoke(new object[] { value, value2 });
        }
    }
    public void NotifyFloatAction(string key, Action<object[]> value)
    {
        if (!_eventList.ContainsKey(key)) return;
        foreach (Action<object[]> item in _eventList[key])
        {
            item.Invoke(new object[] { value });
        }
    }

//GPT 
    public void NotifySnapShot(string key, params object[] data)
    {
        if (!_eventList.TryGetValue(key, out var list) || list.Count == 0) return;

        var snapshot = list.ToArray(); // duyệt snapshot để tránh lỗi
        //.ToArray() tạo ra một mảng copy độc lập chứa tất cả delegate hiện tại.
        for (int i = 0; i < snapshot.Length; i++)
        {
            try
            {
                snapshot[i]?.Invoke(data);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

        }
    }
}

