using System.Collections.Generic;
using UnityEngine;

public class LevelPopUp : MonoBehaviour
{
    [SerializeField] UpgradeOption _Button1, _Button2, _Button3;
    [SerializeField] GameObject CanvasPopUp;
    void Start()
    {
       // EventBus.Instance.Sub("Show", Show);
    }
   
    void Show(object[] data)
    {
        Time.timeScale = 0f;
        CanvasPopUp.SetActive(true);
        List<UpgradeStats> options = PopUpManager.Instance.GetOptions(3);
        _Button1.Bind(options[0], this.OnClickPopUp);
        _Button2.Bind(options[1], this.OnClickPopUp);
        _Button3.Bind(options[2], this.OnClickPopUp);

    }
    void OnEnable()
    {
      //  CanvasPopUp.SetActive(true);
        List<UpgradeStats> options = PopUpManager.Instance.GetOptions(3);
        _Button1.Bind(options[0], this.OnClickPopUp);
        _Button2.Bind(options[1], this.OnClickPopUp);
        _Button3.Bind(options[2], this.OnClickPopUp);

    }
    void OnClickPopUp(UpgradeStats stats)
    {
        // CanvasPopUp.SetActive(false);
       UIStateMain.Instance.SwitchState(UIState.InGameHub);
        Time.timeScale = 1f;
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub("Show", Show);
    }
}
