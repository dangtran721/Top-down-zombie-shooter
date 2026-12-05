using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [SerializeField] Button _retry, _mainMenu;
    [SerializeField] SpawnMap _temp;
    [SerializeField] Start01 _start01;
    [SerializeField] SpawnerStats _spawnerStats;
    [SerializeField] TextMeshProUGUI _waveText;
    void Awake()
    {
        EventBus.Instance.Sub(EventKeys.k_GameOver, ShowGameOver);
        EventBus.Instance.Sub(EventKeys.k_DestroyTempMap,EventDestroyTempMap);
    }

    void Start()
    {
        // SpawnerStats nằm sẵn trong scene (không thuộc map prefab), ô trống thì tự tìm
        if (_spawnerStats == null)
        {
            _spawnerStats = FindAnyObjectByType<SpawnerStats>();
        }
        _retry.onClick.AddListener(RetryClicked);
        _mainMenu.onClick.AddListener(MainMenuClicked);

    }

    void ShowGameOver(object[] data)
    {
        UIStateMain.Instance.SwitchState(UIState.GameOver);
        Time.timeScale = 0;
        // Wave đạt được (GDD FLW-3, D02); scene chưa có text thì bỏ qua
        if (_waveText == null || _spawnerStats == null)
        {
            return;
        }
        _waveText.SetText("Wave {0}", _spawnerStats.CurrentWave);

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
