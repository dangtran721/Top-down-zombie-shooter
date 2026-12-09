using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD WeaponRow (Main + 3 Sub) and StickerRow (3 Tome) from PlayerBuild (docs/UI-Contract.md §1, UI-Design C06).
// Display only: the build lives in PlayerBuild. Slots exist in the scene (built by UiSkinBuilder); this only binds
public class HudBuildView : MonoBehaviour
{
    [Serializable]
    struct Slot
    {
        public Image Frame;
        public Image Icon;
        public GameObject Badge;
        public TMP_Text Level;
        public GameObject Powered;
    }

    [Serializable]
    struct IconEntry
    {
        public string Id;
        public Sprite Icon;
    }

    [Tooltip("0 = Main Weapon, then Sub Weapons in pickup order")]
    [SerializeField] Slot[] _weaponSlots;
    [SerializeField] Slot[] _stickerSlots;
    [SerializeField] Sprite _weaponFrame;
    [SerializeField] Sprite _stickerFrame;
    [SerializeField] Sprite _emptyFrame;
    [Tooltip("Definition.Id → icon; the Main Weapon id is \"main\"")]
    [SerializeField] IconEntry[] _weaponIcons;
    [SerializeField] IconEntry[] _stickerIcons;

    PlayerBuild _build;

    // PlayerBuild is recreated every run (player prefab), so follow Active instead of binding once
    void LateUpdate()
    {
        if (PlayerBuild.Active == _build) return;
        this.Bind(PlayerBuild.Active);
    }

    void OnDisable()
    {
        this.Bind(null);
    }

    void Bind(PlayerBuild build)
    {
        if (_build != null) _build.Changed -= Refresh;
        _build = build;
        if (_build != null) _build.Changed += Refresh;
        this.Refresh();
    }

    void Refresh()
    {
        BuildState state = _build != null ? _build.Build : null;
        for (int i = 0; i < _weaponSlots.Length; i++)
        {
            WeaponRuntime weapon = state == null ? null
                : i == 0 ? state.MainWeapon
                : i - 1 < state.SubWeapons.Count ? state.SubWeapons[i - 1] : null;
            if (weapon == null)
            {
                this.ShowEmpty(_weaponSlots[i]);
                continue;
            }
            this.Show(_weaponSlots[i], _weaponFrame, FindIcon(_weaponIcons, weapon.Definition.Id), weapon.Level,
                weapon.IsPowered);
        }
        for (int i = 0; i < _stickerSlots.Length; i++)
        {
            TomeRuntime tome = state != null && i < state.Tomes.Count ? state.Tomes[i] : null;
            if (tome == null)
            {
                this.ShowEmpty(_stickerSlots[i]);
                continue;
            }
            this.Show(_stickerSlots[i], _stickerFrame, FindIcon(_stickerIcons, tome.Definition.Id), tome.Level, false);
        }
    }

    void Show(Slot slot, Sprite frame, Sprite icon, int level, bool isPowered)
    {
        slot.Frame.sprite = frame;
        slot.Icon.sprite = icon;
        slot.Icon.enabled = icon != null;
        slot.Badge.SetActive(true);
        slot.Level.SetText("{0}", level);
        slot.Powered.SetActive(isPowered);
    }

    void ShowEmpty(Slot slot)
    {
        slot.Frame.sprite = _emptyFrame;
        slot.Icon.enabled = false;
        slot.Badge.SetActive(false);
        slot.Powered.SetActive(false);
    }

    static Sprite FindIcon(IReadOnlyList<IconEntry> icons, string id)
    {
        for (int i = 0; i < icons.Count; i++)
        {
            if (icons[i].Id == id) return icons[i].Icon;
        }
        return null;
    }
}
