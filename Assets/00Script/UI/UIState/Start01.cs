using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Start01 : MonoBehaviour
{
    [SerializeField] Button _start, _back;
    [SerializeField] TMP_Dropdown _dropdown;
    public int value;
    void Start()
    {
         _dropdown.ClearOptions();
        List<string> _maps = new()
        {
            "Jungle",
            "Desert",
            "Dungeon",
        };
        _dropdown.AddOptions(_maps);

        _start.onClick.AddListener(StartClicked);
        _back.onClick.AddListener(BackClicked);

    }

    void StartClicked()
    {
        EventBus.Instance.Notify(EventKeys.k_SpawnMaps, _dropdown.value);
        value = _dropdown.value;
        UIStateMain.Instance.SwitchState(UIState.InGameHub);
    }

    void BackClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Back);
    }
    
}
