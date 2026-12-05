using UnityEngine;
using UnityEngine.UI;

public class Paused : MonoBehaviour
{
    [SerializeField] Button _resumed,_mainmenu;
    [SerializeField] Button _settings;
    

    void Start()
    {
        _resumed.onClick.AddListener(ResumedClicked);
        _mainmenu.onClick.AddListener(MainMenuClicked);
        // Nút Settings chưa có trong scene thì Pause chỉ còn Resume, Main Menu
        if (_settings != null)
        {
            _settings.onClick.AddListener(SettingsClicked);
        }
        
    }
    void Update()
    {
        this.EscToPaused();
    }

    void EscToPaused()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            this.PausedHub();
        }

    }
    void PausedHub()
    {
        if (UIStateMain.Instance.CurrentState == UIState.InGameHub)
        {
            UIStateMain.Instance.SwitchState(UIState.Paused);
            Time.timeScale = 0;
        }
        else if (UIStateMain.Instance.CurrentState == UIState.Paused)
        {
            UIStateMain.Instance.SwitchState(UIState.InGameHub);
            Time.timeScale = 1;
        }


    }
    void MainMenuClicked()
    {
        //DestroyTempMap
        EventBus.Instance.Notify(EventKeys.k_DestroyTempMap);
        // tắt enemy khi map bị destroy

        EventBus.Instance.NotifySnapShot(EventKeys.k_EnemySelfDeactive);

        //reset wave của map
        EventBus.Instance.Notify(EventKeys.k_ResetMap);

        UIStateMain.Instance.SwitchState(UIState.MainMenu);
        Time.timeScale = 1;
    }
    // Back trong Settings sẽ quay lại Pause
    void SettingsClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Settings);
    }
    void ResumedClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.InGameHub);
        Time.timeScale = 1;
    }


    void EnableCheck(UIState state)
    {
        // bật tắt update
        enabled = state == UIState.InGameHub || state == UIState.Paused;

    }
    void OnEnable()
    {
        // check 1 trước lần xem có bật update k 
        // mục tiêu là k để update liên tục => tối ưu
        UIStateMain.Instance.OnStateChanged += EnableCheck;
        EnableCheck(UIStateMain.Instance.CurrentState);
    }
    void OnDestroy()
    {
        UIStateMain.Instance.OnStateChanged -= EnableCheck;
    }
   

}
