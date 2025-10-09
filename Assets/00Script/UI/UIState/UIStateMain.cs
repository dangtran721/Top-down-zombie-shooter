using System;
using System.Collections.Generic;
using UnityEngine;

public enum UIState
{
    MainMenu,
    Start01,
    Paused,
    InGameHub,
    Settings,
    Quit,
    Back,
    GameOver,
    LevelPopUp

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
        this.UIHUBControl(Next);
        if (dicEntries.TryGetValue(_currentState, out GameObject CurrentHub))
        {
            CurrentHub.SetActive(false);
        }

        if (dicEntries.TryGetValue(Next, out GameObject NextHub))
        {
            NextHub.SetActive(true);
        }
        _currentState = Next;
        OnStateChanged?.Invoke(_currentState);
        EventBus.Instance.Notify("CursorInvisible");
        EventBus.Instance.Notify("MenuMusic");

    }
    //tắt UI khi k ingame
    void UIHUBControl(UIState Next)
    {
        if (Next == UIState.InGameHub || Next == UIState.GameOver)
        {
            EventBus.Instance.Notify("ActiveUIHUB");
            return;
        }
        EventBus.Instance.Notify("DeactiveUIHUB");
    }
}

