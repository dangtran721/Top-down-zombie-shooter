using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Level-up popup view: shows the cards from LevelUpController and sends the picked index back.
// It never computes stats or applies upgrades (docs/UI-Contract.md section 2)
public class LevelPopUp : MonoBehaviour
{
    [SerializeField] UpgradeOption _Button1, _Button2, _Button3;
    [Tooltip("UI-04 Level line under the title")]
    [SerializeField] TMP_Text _levelText;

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
        this.ShowLevel();
        for (int i = 0; i < _options.Length; i++)
        {
            bool hasChoice = i < choices.Count;
            _options[i].gameObject.SetActive(hasChoice);
            if (hasChoice) _options[i].Bind(choices[i], i, OptionPicked);
        }
    }

    // PlayerLevel already holds the final level when several level-ups are queued, so this popup is for the level
    // that is still RemainingAfterCurrent below it
    void ShowLevel()
    {
        if (_levelText == null) return;
        PlayerLevel player = PlayerLevel.Instance;
        LevelUpController controller = LevelUpController.Instance;
        if (player == null)
        {
            _levelText.SetText("");
            return;
        }
        int level = player.Level - (controller != null ? controller.RemainingAfterCurrent : 0);
        _levelText.SetText("LEVEL {0} → {1}", level - 1, level);
    }

    void OptionPicked(int index)
    {
        LevelUpController controller = LevelUpController.Instance;
        if (controller != null) controller.Choose(index);
    }
}
