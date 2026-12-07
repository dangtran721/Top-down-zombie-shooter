using System.Collections.Generic;
using UnityEngine;

// Level-up queue of one run (GDD LVL-1, LVL-2, LVL-6). Added at runtime next to PlayerLevel in the map prefab,
// so every new run (Retry, another map) starts with an empty queue (GDD FLW-4)
public class LevelUpController : MonoBehaviour
{
    const int k_ChoiceCount = 3;
    // Clicks right after the cards appear are ignored, so a double click or a held fire button
    // cannot pick a card of the next popup by accident
    const float k_InputLockSeconds = 0.4f;

    readonly List<UpgradeChoice> _choices = new(k_ChoiceCount);
    int _pendingLevels;
    float _shownAtUnscaledTime;
    bool _isOpenRequested;

    public static LevelUpController Instance { get; private set; }

    public bool IsShowing { get; private set; }
    public IReadOnlyList<UpgradeChoice> Choices => _choices;
    // Levels still waiting after the cards currently shown
    public int RemainingAfterCurrent => Mathf.Max(0, _pendingLevels - 1);

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        UIStateMain.Instance.OnStateChanged += UIStateChanged;
    }

    // Returning to play opens the queued popup here, after the code that switched the state has also set
    // Time.timeScale (Paused.ResumedClicked sets it to 1 right after switching), so the popup keeps play paused
    void LateUpdate()
    {
        if (!_isOpenRequested) return;
        _isOpenRequested = false;
        this.TryOpen();
    }

    void OnDisable()
    {
        if (UIStateMain.Instance != null) UIStateMain.Instance.OnStateChanged -= UIStateChanged;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Test key: F10 grants enough EXP for several levels at once
    const float k_DebugExp = 500f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F10) && PlayerLevel.Instance != null) PlayerLevel.Instance.GainExp(k_DebugExp);
    }
#endif

    public static LevelUpController GetOrAdd(GameObject owner)
    {
        if (!owner.TryGetComponent(out LevelUpController controller))
        {
            controller = owner.AddComponent<LevelUpController>();
        }
        return controller;
    }

    public void Enqueue(int levels)
    {
        if (levels <= 0) return;
        _pendingLevels += levels;
        this.TryOpen();
    }

    // UI calls this once per shown popup; wrong index, a second call or a too-early click is ignored
    public void Choose(int index)
    {
        if (!IsShowing || index < 0 || index >= _choices.Count)
        {
            Debug.LogWarning($"[LevelUpController] Ignored choice {index}");
            return;
        }
        if (Time.unscaledTime - _shownAtUnscaledTime < k_InputLockSeconds) return;

        IsShowing = false;
        this.Apply(_choices[index]);
        _pendingLevels--;
        if (_pendingLevels > 0)
        {
            // Roll again from the new build (GDD LVL-6)
            this.ShowNext();
        }
        else
        {
            this.Close();
        }
    }

    // Opens only during play: Pause or Settings keep the queue until play resumes, Game Over drops it
    void TryOpen()
    {
        if (IsShowing || _pendingLevels <= 0) return;
        UIState state = UIStateMain.Instance.CurrentState;
        bool isRunOver = state == UIState.GameOver
            || (RunController.Instance != null && !RunController.Instance.IsRunning);
        if (isRunOver)
        {
            this.ResetQueue();
            return;
        }
        if (state != UIState.InGameHub) return;

        Time.timeScale = 0f;
        UIStateMain.Instance.SwitchState(UIState.LevelPopUp);
        this.ShowNext();
    }

    void ShowNext()
    {
        PlayerBuild build = PlayerBuild.Active;
        if (build != null)
        {
            UpgradePool.Roll(build.Build, k_ChoiceCount, _choices);
        }
        else
        {
            _choices.Clear();
        }
        // No valid card at all: skip the popup (GDD P36 provisional)
        if (_choices.Count == 0)
        {
            _pendingLevels = 0;
            this.Close();
            return;
        }
        IsShowing = true;
        _shownAtUnscaledTime = Time.unscaledTime;
        EventBus.Instance.Notify(EventKeys.k_LevelUpShown, _choices.ToArray(), RemainingAfterCurrent);
    }

    void Close()
    {
        IsShowing = false;
        _choices.Clear();
        EventBus.Instance.Notify(EventKeys.k_LevelUpClosed);
        if (UIStateMain.Instance.CurrentState != UIState.LevelPopUp) return;
        UIStateMain.Instance.SwitchState(UIState.InGameHub);
        Time.timeScale = 1f;
    }

    void Apply(UpgradeChoice choice)
    {
        PlayerBuild build = PlayerBuild.Active;
        if (build == null) return;
        switch (choice.Category)
        {
            case UpgradeCategory.NewWeapon:
                build.TryAddSubWeapon(choice.Weapon);
                break;
            case UpgradeCategory.WeaponUpgrade:
                WeaponRuntime weapon = build.Build.FindWeapon(choice.Weapon);
                if (weapon != null) build.UpgradeWeapon(weapon, choice.Upgrade);
                break;
            case UpgradeCategory.NewTome:
                build.TryAddTome(choice.Tome);
                break;
            case UpgradeCategory.TomeUpgrade:
                TomeRuntime tome = build.Build.FindTome(choice.Tome);
                if (tome != null) build.UpgradeTome(tome);
                break;
            default:
                Debug.LogError($"[LevelUpController] Unknown category {choice.Category}");
                break;
        }
    }

    void UIStateChanged(UIState state)
    {
        if (state == UIState.GameOver)
        {
            this.ResetQueue();
        }
        else if (state == UIState.InGameHub)
        {
            _isOpenRequested = true;
        }
    }

    void ResetQueue()
    {
        _isOpenRequested = false;
        _pendingLevels = 0;
        IsShowing = false;
        _choices.Clear();
    }
}
