using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One card button of the level-up popup. Shows the data of an UpgradeChoice as text; placeholder until the new
// popup design (docs/UI-Design.md)
public class UpgradeOption : MonoBehaviour
{
    [SerializeField] Button _button;
    [SerializeField] TextMeshProUGUI _text;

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
        _text.text = Describe(choice);
    }

    void Clicked()
    {
        _onClick?.Invoke(_index);
    }

    static string Describe(UpgradeChoice choice)
    {
        switch (choice.Category)
        {
            case UpgradeCategory.NewWeapon:
                return $"NEW  {choice.ItemName}\n{choice.Description}";
            case UpgradeCategory.NewTome:
                return $"NEW  {choice.ItemName}\n{choice.Attribute} {FormatValue(choice, choice.NewValue)}";
            default:
                return $"{choice.ItemName}  Lv {choice.CurrentLevel} > {choice.NextLevel}\n" +
                    $"{choice.Attribute} {FormatValue(choice, choice.CurrentValue)} > " +
                    FormatValue(choice, choice.NewValue);
        }
    }

    // Tome cards carry the Tome's total bonus, weapon cards the stat itself
    static string FormatValue(UpgradeChoice choice, float value)
    {
        if (choice.IsPercentValue) return $"+{value * 100f:0.#}%";
        bool isTome = choice.Category == UpgradeCategory.NewTome || choice.Category == UpgradeCategory.TomeUpgrade;
        return isTome ? $"+{value:0.##}" : value.ToString("0.##");
    }
}
