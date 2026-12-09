using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// UI-07 Run Summary (docs/UI-Design.md): stats, rank, final build and submit status from RunController and
// LeaderboardService (docs/UI-Contract.md §4, §5). Shows them only; sending and ranking stay in LeaderboardService
public class GameOver : MonoBehaviour
{
    [Serializable]
    struct Slot
    {
        public Image Frame;
        public Image Icon;
        public GameObject Badge;
        public TMP_Text Level;
    }

    [SerializeField] Button _retry, _mainMenu;
    [SerializeField] SpawnMap _temp;
    [SerializeField] Start01 _start01;
    [SerializeField] TextMeshProUGUI _waveText;
    [SerializeField] TMP_Text _timeText, _killsText, _levelText, _rankText;
    [Tooltip("Main + 3 Sub, then 3 Sticker (UI-07 BuildRow)")]
    [SerializeField] Slot[] _buildSlots;
    [SerializeField] Sprite _weaponFrame, _stickerFrame, _emptyFrame;
    [SerializeField] BuildIconCatalog _icons;
    [SerializeField] GameObject _submitStatus;
    [SerializeField] Image _submitIcon;
    [SerializeField] TMP_Text _submitText;
    [SerializeField] Sprite _loadingIcon, _successIcon, _errorIcon, _rejectedIcon;
    [Tooltip("Only while the submit failed with a network error (LDB-7)")]
    [SerializeField] Button _resubmit;

    const int k_WeaponSlots = 4;

    void Awake()
    {
        EventBus.Instance.Sub(EventKeys.k_GameOver, ShowGameOver);
        EventBus.Instance.Sub(EventKeys.k_DestroyTempMap,EventDestroyTempMap);
    }

    void Start()
    {
        _retry.onClick.AddListener(RetryClicked);
        _mainMenu.onClick.AddListener(MainMenuClicked);
        if (_resubmit != null) _resubmit.onClick.AddListener(ResubmitClicked);
        // Both live on the RunController object, created after the scene loads and before Start
        if (RunController.Instance != null) RunController.Instance.RunEnded += ShowResult;
        if (LeaderboardService.Instance != null) LeaderboardService.Instance.SubmitStatusChanged += ShowSubmitStatus;
    }

    // k_GameOver reaches this view before RunController has made the result; RunEnded fills it right after
    void ShowGameOver(object[] data)
    {
        UIStateMain.Instance.SwitchState(UIState.GameOver);
        Time.timeScale = 0;
        RunController run = RunController.Instance;
        this.ShowResult(run != null ? run.LastResult : null);
        LeaderboardService leaderboard = LeaderboardService.Instance;
        this.ShowSubmitStatus(leaderboard != null ? leaderboard.Status : default);
    }

    void ShowResult(RunResult result)
    {
        if (result == null)
        {
            _waveText.SetText("");
            _timeText.SetText("");
            _killsText.SetText("");
            _levelText.SetText("");
            this.ShowBuild(default);
            return;
        }
        _waveText.SetText("WAVE {0}", result.Wave);
        int seconds = Mathf.FloorToInt(result.SurvivalSeconds);
        _timeText.SetText($"TIME  {seconds / 60:00}:{seconds % 60:00}");
        _killsText.SetText("KILLS  {0}", result.Kills);
        _levelText.SetText("LEVEL  {0}", result.PlayerLevel);
        this.ShowBuild(result.Build);
    }

    // Empty slots are left out of FinalBuild, so the row is filled in order and the rest stays empty
    void ShowBuild(FinalBuild build)
    {
        for (int i = 0; i < _buildSlots.Length; i++)
        {
            bool isWeapon = i < k_WeaponSlots;
            BuildEntry? entry = isWeapon ? WeaponEntry(build, i) : Entry(build.Tomes, i - k_WeaponSlots);
            Slot slot = _buildSlots[i];
            if (entry == null)
            {
                slot.Frame.sprite = _emptyFrame;
                slot.Icon.enabled = false;
                slot.Badge.SetActive(false);
                continue;
            }
            slot.Frame.sprite = isWeapon ? _weaponFrame : _stickerFrame;
            Sprite icon = _icons != null ? _icons.Find(entry.Value.Id) : null;
            slot.Icon.sprite = icon;
            slot.Icon.enabled = icon != null;
            slot.Badge.SetActive(true);
            slot.Level.SetText("{0}", entry.Value.Level);
        }
    }

    static BuildEntry? WeaponEntry(FinalBuild build, int index)
    {
        if (index == 0) return string.IsNullOrEmpty(build.Main.Id) ? null : build.Main;
        return Entry(build.Subs, index - 1);
    }

    static BuildEntry? Entry(BuildEntry[] entries, int index)
    {
        return entries != null && index < entries.Length ? entries[index] : null;
    }

    // C12: icon + text; Idle hides the line. Rank shows once the server gave one
    void ShowSubmitStatus(SubmitStatus status)
    {
        _rankText.SetText(status.Rank > 0 ? $"RANK #{status.Rank}" : "");
        _submitStatus.SetActive(status.State != SubmitState.Idle);
        _resubmit.gameObject.SetActive(status.State == SubmitState.NetworkError);
        switch (status.State)
        {
            case SubmitState.Submitting:
                this.SetSubmitLine(_loadingIcon, "Sending score...");
                break;
            case SubmitState.Submitted:
                this.SetSubmitLine(_successIcon, "Score submitted");
                break;
            case SubmitState.NetworkError:
                this.SetSubmitLine(_errorIcon, "Could not send the score");
                break;
            case SubmitState.Rejected:
                this.SetSubmitLine(_rejectedIcon, "Score not accepted");
                break;
        }
    }

    void SetSubmitLine(Sprite icon, string text)
    {
        _submitIcon.sprite = icon;
        _submitText.SetText(text);
    }

    void ResubmitClicked()
    {
        if (LeaderboardService.Instance != null) LeaderboardService.Instance.RetrySubmit();
    }

    void RetryClicked()
    {
        Destroy(_temp.TempMap);
        // tắt enemy khi map bị destroy

        EventBus.Instance.NotifySnapShot(EventKeys.k_EnemySelfDeactive);

        EventBus.Instance.Notify(EventKeys.k_ResetMap);

        UIStateMain.Instance.SwitchState(UIState.InGameHub);
        EventBus.Instance.Notify(EventKeys.k_SpawnMaps, _start01.value);
        Time.timeScale = 1;
    }
    void MainMenuClicked()
    {
        Destroy(_temp.TempMap);
        // tắt enemy khi map bị destroy
        EventBus.Instance.NotifySnapShot(EventKeys.k_EnemySelfDeactive);

        //reset wave của map
        EventBus.Instance.Notify(EventKeys.k_ResetMap);

        UIStateMain.Instance.SwitchState(UIState.MainMenu);
        Time.timeScale = 1;
    }
    void EventDestroyTempMap(object[] data)
    {
        Destroy(_temp.TempMap);
    }

    void OnDestroy()
    {
        EventBus.Instance.Unsub(EventKeys.k_GameOver, ShowGameOver);
        EventBus.Instance.Unsub(EventKeys.k_DestroyTempMap,EventDestroyTempMap);
        if (RunController.Instance != null) RunController.Instance.RunEnded -= ShowResult;
        if (LeaderboardService.Instance != null) LeaderboardService.Instance.SubmitStatusChanged -= ShowSubmitStatus;
    }

}
