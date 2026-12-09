using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One C04 upgrade card of the level-up popup (docs/UI-Design.md): tag, icon, name, level, stat, description and
// the PICK label. Shows the values of an UpgradeChoice as they are; never computes them (docs/UI-Contract.md §2)
public class UpgradeOption : MonoBehaviour
{
    [SerializeField] Button _button;
    [Tooltip("Stat line: current value → new value")]
    [SerializeField] TextMeshProUGUI _text;
    [SerializeField] TMP_Text _tag, _name, _level, _description;
    [SerializeField] Image _icon;
    [SerializeField] BuildIconCatalog _icons;

    int _index;
    Action<int> _onClick;

    void Awake()
    {
        _button.onClick.AddListener(Clicked);
    }

    void OnDestroy()
    {
        _button.onClick.RemoveListener(Clicked);
    }

    public void Bind(UpgradeChoice choice, int index, Action<int> onClick)
    {
        _index = index;
        _onClick = onClick;
        _tag.SetText(Tag(choice.Category));
        _name.SetText(choice.ItemName);
        _level.SetText(choice.IsNew ? $"Lv. {choice.NextLevel}" : $"Lv. {choice.CurrentLevel} → {choice.NextLevel}");
        _text.SetText(Stat(choice));
        // A new weapon has no attribute: its description takes the line instead
        _description.SetText(choice.HasAttribute ? AttributeName(choice.Attribute) : choice.Description);
        Sprite icon = _icons != null ? _icons.Find(choice.ItemId) : null;
        _icon.sprite = icon;
        _icon.enabled = icon != null;
    }

    void Clicked()
    {
        _onClick?.Invoke(_index);
    }

    static string Tag(UpgradeCategory category)
    {
        switch (category)
        {
            case UpgradeCategory.NewWeapon:
                return "NEW WEAPON";
            case UpgradeCategory.NewTome:
                return "NEW STICKER";
            default:
                return "UPGRADE";
        }
    }

    static string Stat(UpgradeChoice choice)
    {
        // A new weapon has no attribute values; the line still marks it so the card does not look empty
        if (!choice.HasAttribute) return "NEW!";
        if (choice.IsNew) return FormatValue(choice, choice.NewValue);
        return $"{FormatValue(choice, choice.CurrentValue)} → {FormatValue(choice, choice.NewValue)}";
    }

    // Tome cards carry the Tome's total bonus, weapon cards the stat itself
    static string FormatValue(UpgradeChoice choice, float value)
    {
        if (choice.IsPercentValue) return $"+{value * 100f:0.#}%";
        bool isTome = choice.Category == UpgradeCategory.NewTome || choice.Category == UpgradeCategory.TomeUpgrade;
        return isTome ? $"+{value:0.##}" : value.ToString("0.##");
    }

    // AttackSpeed → "Attack Speed"
    static string AttributeName(StatType attribute)
    {
        string name = attribute.ToString();
        StringBuilder builder = new StringBuilder(name.Length + 4);
        for (int i = 0; i < name.Length; i++)
        {
            if (i > 0 && char.IsUpper(name[i])) builder.Append(' ');
            builder.Append(name[i]);
        }
        return builder.ToString();
    }
}
