using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Start01 : MonoBehaviour
{
    [SerializeField] Button _start, _back;
    [SerializeField] TMP_Dropdown _dropdown;
    [SerializeField] SpawnMap _spawnMap;
    [Tooltip("Tên hiển thị, đúng thứ tự MapPrefaps của SpawnMap")]
    [SerializeField] List<string> _mapNames = new() { "Jungle", "Desert", "Dungeon" };
    [Tooltip("Ghi thêm sau tên map chưa có prefab")]
    [SerializeField] string _lockedSuffix = " (Coming soon)";
    public int value;
    void Start()
    {
        _start.onClick.AddListener(StartClicked);
        _back.onClick.AddListener(BackClicked);

        // Scene chỉ có một SpawnMap (TDD: một scene), ô trống thì tự tìm
        if (_spawnMap == null)
        {
            _spawnMap = FindAnyObjectByType<SpawnMap>();
        }
        if (_spawnMap == null)
        {
            Debug.LogError("Start01: không tìm thấy SpawnMap trong scene", this);
            _start.interactable = false;
            return;
        }

        _dropdown.ClearOptions();
        List<string> options = new();
        for (int i = 0; i < _mapNames.Count; i++)
        {
            options.Add(_spawnMap.IsMapReady(i) ? _mapNames[i] : _mapNames[i] + _lockedSuffix);
        }
        _dropdown.AddOptions(options);
        _dropdown.onValueChanged.AddListener(MapSelected);
        this.MapSelected(_dropdown.value);
    }

    // Map khóa thì không bấm Start được
    void MapSelected(int index)
    {
        _start.interactable = _spawnMap.IsMapReady(index);
    }

    void StartClicked()
    {
        if (_spawnMap == null || !_spawnMap.IsMapReady(_dropdown.value)) return;
        EventBus.Instance.Notify(EventKeys.k_SpawnMaps, _dropdown.value);
        value = _dropdown.value;
        UIStateMain.Instance.SwitchState(UIState.InGameHub);
    }

    void BackClicked()
    {
        UIStateMain.Instance.Back();
    }
    
}
