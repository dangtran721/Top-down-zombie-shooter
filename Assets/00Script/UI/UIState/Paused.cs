using UnityEngine;
using UnityEngine.UI;

public class Paused : MonoBehaviour
{
    [SerializeField] Button _resumed,_mainmenu;
    

    void Start()
    {
        _resumed.onClick.AddListener(ResumedClicked);
        _mainmenu.onClick.AddListener(MainMenuClicked);
        
    }
    void Update()
    {
        this.EscToPaused();
        Debug.Log("Update enable");
    }

    void EscToPaused()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC");
            this.PausedHub();
        }

    }
    void PausedHub()
    {
        if (UIStateMain.Instance.CurrentState == UIState.InGameHub)
        {
            UIStateMain.Instance.SwitchState(UIState.Paused);
            Debug.Log("Paused");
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
        EventBus.Instance.Notify("DestroyTempMap");
        // tắt enemy khi map bị destroy

        EventBus.Instance.NotifySnapShot("EnemySelfDeactive");

        //reset wave của map
        EventBus.Instance.Notify("ResetMap");

        UIStateMain.Instance.SwitchState(UIState.MainMenu);
        Time.timeScale = 1;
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
        Debug.Log("enable");
        UIStateMain.Instance.OnStateChanged += EnableCheck;
        EnableCheck(UIStateMain.Instance.CurrentState);
    }
    void OnDestroy()
    {
        UIStateMain.Instance.OnStateChanged -= EnableCheck;
    }
   

}
