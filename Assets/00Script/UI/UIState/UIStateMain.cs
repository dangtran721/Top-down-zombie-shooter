using System;
using System.Collections.Generic;
using UnityEngine;

// Giá trị số được lưu trong scene (_entries), không đánh số lại; 5 và 6 từng là Quit và Back
public enum UIState
{
    MainMenu = 0,
    Start01 = 1,
    Paused = 2,
    InGameHub = 3,
    Settings = 4,
    GameOver = 7,
    LevelPopUp = 8
}
[DefaultExecutionOrder(-998)]
public class UIStateMain : MonoBehaviour
{
    [Serializable]
    struct EntryUI
    {
        public UIState state;
        public GameObject Hub;
    }

    [SerializeField] UIState _defaultState = UIState.MainMenu;
   [SerializeField] UIState _currentState = UIState.Paused;
    public UIState CurrentState => _currentState;
    UIState _previousState;
    // Đang trong một lượt chơi (kể cả Pause và Settings mở từ Pause)
    public bool IsInRun { get; private set; }
    [SerializeField] List<EntryUI> _entries = new();
    public Action<UIState> OnStateChanged;
    Dictionary<UIState, GameObject> dicEntries = new();



    #region Singleton
    private static UIStateMain _instance;
    public static UIStateMain Instance => _instance;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;
        #endregion

        foreach (EntryUI entry in _entries)
        {
            if (entry.Hub != null)
                dicEntries.Add(entry.state, entry.Hub);
        }

        //duyệt dic + tắt toàn bộ 
        foreach (KeyValuePair<UIState, GameObject> kv in dicEntries)
        {
            kv.Value.SetActive(false);
        }
        //bật lại default
        SwitchState(_defaultState);
    }

    public void SwitchState(UIState Next)
    {
        if (Next == _currentState) return;
        if (dicEntries.TryGetValue(_currentState, out GameObject CurrentHub))
        {
            CurrentHub.SetActive(false);
        }

        if (dicEntries.TryGetValue(Next, out GameObject NextHub))
        {
            NextHub.SetActive(true);
        }
        _previousState = _currentState;
        _currentState = Next;
        if (Next == UIState.InGameHub) IsInRun = true;
        if (Next == UIState.MainMenu) IsInRun = false;
        OnStateChanged?.Invoke(_currentState);
        EventBus.Instance.Notify(EventKeys.k_MenuMusic);

    }
    // Nút Back: quay về màn đã mở màn hiện tại (Settings mở từ Pause thì về Pause)
    public void Back()
    {
        this.SwitchState(_previousState);
    }
}

