using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    // Game chạy trên web, không có nút Quit (GDD P10)
    [SerializeField] Button _start, _settings;

    void Start()
    {
        _start.onClick.AddListener(StartClicked);
        _settings.onClick.AddListener(SettingsClicked);
    }
    void StartClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Start01);
    }
    void SettingsClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Settings );
    }
   

}
