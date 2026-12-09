using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// UI-02 Map Selection (docs/UI-Design.md): one card per map, the name field and Start. Availability comes from
// SpawnMap, name rules from PlayerProfile (docs/UI-Contract.md §6); this only shows them and sends the choice
public class Start01 : MonoBehaviour
{
    [Serializable]
    struct MapCard
    {
        public Button Button;
        public TMP_Text Name;
        public TMP_Text Status;
        public GameObject Selected;
        public GameObject Lock;
    }

    [SerializeField] Button _start, _back;
    [SerializeField] SpawnMap _spawnMap;
    [Tooltip("Tên hiển thị, đúng thứ tự MapPrefaps của SpawnMap")]
    [SerializeField] List<string> _mapNames = new() { "Jungle", "Desert", "Dungeon" };
    [Tooltip("Same order as _mapNames")]
    [SerializeField] MapCard[] _cards;
    [SerializeField] TMP_InputField _nameInput;
    [SerializeField] TMP_Text _nameError;

    public int value;

    bool _isNameValid = true;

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

        for (int i = 0; i < _cards.Length; i++)
        {
            int index = i;
            bool isReady = _spawnMap.IsMapReady(i);
            _cards[i].Name.SetText(i < _mapNames.Count ? _mapNames[i] : "");
            _cards[i].Status.SetText(isReady ? "" : "COMING SOON");
            _cards[i].Lock.SetActive(!isReady);
            // A locked map cannot be picked at all (GDD MAP, D05)
            _cards[i].Button.interactable = isReady;
            _cards[i].Button.onClick.AddListener(() => this.SelectMap(index));
        }

        if (_nameInput != null)
        {
            _nameInput.characterLimit = PlayerProfile.k_MaxNameLength;
            _nameInput.SetTextWithoutNotify(PlayerProfile.Name);
            _nameInput.onValueChanged.AddListener(NameChanged);
        }
        this.NameChanged(_nameInput != null ? _nameInput.text : PlayerProfile.Name);
        this.SelectMap(value);
    }

    void SelectMap(int index)
    {
        value = index;
        for (int i = 0; i < _cards.Length; i++)
        {
            _cards[i].Selected.SetActive(i == index);
        }
        this.RefreshStart();
    }

    // The latest valid name is saved right away (GDD D12); an invalid one keeps Start off and shows why (LDB-8)
    void NameChanged(string text)
    {
        _isNameValid = PlayerProfile.TrySetName(text, out string error);
        if (_nameError != null) _nameError.SetText(error ?? "");
        this.RefreshStart();
    }

    // Map khóa hoặc tên sai thì không bấm Start được
    void RefreshStart()
    {
        _start.interactable = _spawnMap != null && _spawnMap.IsMapReady(value) && _isNameValid;
    }

    void StartClicked()
    {
        if (_spawnMap == null || !_spawnMap.IsMapReady(value) || !_isNameValid) return;
        EventBus.Instance.Notify(EventKeys.k_SpawnMaps, value);
        UIStateMain.Instance.SwitchState(UIState.InGameHub);
    }

    void BackClicked()
    {
        UIStateMain.Instance.Back();
    }
}
