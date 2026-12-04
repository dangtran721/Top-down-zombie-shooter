using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [SerializeField] Button _retry, _mainMenu;
    [SerializeField] SpawnMap _temp;
    [SerializeField] Start01 _start01;
    void Awake()
    {
        EventBus.Instance.Sub(EventKeys.k_GameOver, ShowGameOver);
        EventBus.Instance.Sub(EventKeys.k_DestroyTempMap,EventDestroyTempMap);
    }

    void Start()
    {
        _retry.onClick.AddListener(RetryClicked);
        _mainMenu.onClick.AddListener(MainMenuClicked);

    }

    void ShowGameOver(object[] data)
    {
        UIStateMain.Instance.SwitchState(UIState.GameOver);
        Time.timeScale = 0;

    }

    void RetryClicked()
    {
        Destroy(_temp.TempMap);
        // tắt enemy khi map bị destroy

        EventBus.Instance.NotifySnapShot(EventKeys.k_EnemySelfDeactive);

        EventBus.Instance.Notify(EventKeys.k_ResetMap);

        UIStateMain.Instance.SwitchState(UIState.InGameHub);
        EventBus.Instance.Notify(EventKeys.k_SpawnMaps, _start01.value);
        Time.timeScale = 1;
    }
    void MainMenuClicked()
    {
        Destroy(_temp.TempMap);
        // tắt enemy khi map bị destroy
        EventBus.Instance.NotifySnapShot(EventKeys.k_EnemySelfDeactive);

        //reset wave của map
        EventBus.Instance.Notify(EventKeys.k_ResetMap);

        UIStateMain.Instance.SwitchState(UIState.MainMenu);
        Time.timeScale = 1;
    }
    void EventDestroyTempMap(object[] data)
    {
        Destroy(_temp.TempMap);
    }

    void OnDestroy()
    {
        EventBus.Instance.Unsub(EventKeys.k_GameOver, ShowGameOver);
        EventBus.Instance.Unsub(EventKeys.k_DestroyTempMap,EventDestroyTempMap);
    }

}
