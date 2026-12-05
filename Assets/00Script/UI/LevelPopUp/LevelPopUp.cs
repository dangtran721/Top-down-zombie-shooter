using System.Collections.Generic;
using UnityEngine;

// Level-up popup view: shows the cards from LevelUpController and sends the picked index back.
// It never computes stats or applies upgrades (docs/UI-Contract.md section 2)
public class LevelPopUp : MonoBehaviour
{
    [SerializeField] UpgradeOption _Button1, _Button2, _Button3;

    UpgradeOption[] _options;

    void Awake()
    {
        _options = new[] { _Button1, _Button2, _Button3 };
    }

    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_LevelUpShown, LevelUpShown);
        // Cards may already be up if this view was enabled after they were shown
        LevelUpController controller = LevelUpController.Instance;
        if (controller != null && controller.IsShowing) this.Show(controller.Choices);
    }

    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_LevelUpShown, LevelUpShown);
    }

    void LevelUpShown(object[] data)
    {
        this.Show((UpgradeChoice[])data[0]);
    }

    // Fewer than three cards: unused buttons are hidden (GDD P36 provisional)
    void Show(IReadOnlyList<UpgradeChoice> choices)
    {
        for (int i = 0; i < _options.Length; i++)
        {
            bool hasChoice = i < choices.Count;
            _options[i].gameObject.SetActive(hasChoice);
            if (hasChoice) _options[i].Bind(choices[i], i, OptionPicked);
        }
    }

    void OptionPicked(int index)
    {
        LevelUpController controller = LevelUpController.Instance;
        if (controller != null) controller.Choose(index);
    }
}
