using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Button _start, _settings, _quit;

    void Start()
    {
        _start.onClick.AddListener(StartClicked);
        _settings.onClick.AddListener(SettingsClicked);
        _quit.onClick.AddListener(QuitClicked);
    }
    void StartClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Start01);
    }
    void SettingsClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Settings );
    }
      void QuitClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Quit);
    }
   

}
