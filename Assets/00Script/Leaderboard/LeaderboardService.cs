using System;
using UnityEngine;

// Gửi kết quả khi player chết, Gửi lại, tải top 10 (GDD LDB). Nằm cùng object với RunController.
// UI đọc Status và nghe event; không tự gửi hay xếp hạng (docs/UI-Contract.md mục 5)
public class LeaderboardService : MonoBehaviour
{
    public const int k_TopCount = 10;

    ILeaderboardRepository _repository;
    RunResult _pending;
    int _submitVersion;

    public static LeaderboardService Instance { get; private set; }

    public SubmitStatus Status { get; private set; }
    public bool IsUsingMock => _repository is MockLeaderboardRepository;

    // Tạm thay cho k_SubmitStatusChanged / k_LeaderboardLoaded tới khi EventKeys.cs được commit
    public event Action<SubmitStatus> SubmitStatusChanged;
    public event Action<LeaderboardPage> LeaderboardLoaded;

    void Awake()
    {
        Instance = this;
        LeaderboardConfig config = Resources.Load<LeaderboardConfig>(LeaderboardConfig.k_ResourcePath);
        _repository = config != null && config.IsConfigured
            ? new SupabaseLeaderboardRepository(config)
            : new MockLeaderboardRepository();
    }

    void Start()
    {
        RunController.Instance.RunStarted += OnRunStarted;
        RunController.Instance.RunEnded += OnRunEnded;
        RunController.Instance.RunDiscarded += Discard;
    }

    void OnDestroy()
    {
        if (RunController.Instance != null)
        {
            RunController.Instance.RunStarted -= OnRunStarted;
            RunController.Instance.RunEnded -= OnRunEnded;
            RunController.Instance.RunDiscarded -= Discard;
        }
    }

    // Chỉ hợp lệ khi lỗi mạng; dùng cùng RunId nên không tạo dòng trùng (GDD LDB-6)
    public void RetrySubmit()
    {
        if (_pending == null || Status.State != SubmitState.NetworkError) return;
        this.Submit(_pending);
    }

    public void LoadTop(string mapId)
    {
        LeaderboardLoaded?.Invoke(new LeaderboardPage { MapId = mapId, State = LoadState.Loading });
        StartCoroutine(_repository.LoadTop(mapId, k_TopCount, page => LeaderboardLoaded?.Invoke(page)));
    }

    void OnRunEnded(RunResult result)
    {
        _pending = result;
        this.Submit(result);
    }

    void Submit(RunResult result)
    {
        int version = ++_submitVersion;
        this.SetStatus(new SubmitStatus { State = SubmitState.Submitting });
        StartCoroutine(_repository.Submit(result, response =>
        {
            // Đã rời Game Over hoặc bắt đầu lượt mới: bỏ trả lời cũ
            if (version != _submitVersion) return;
            this.SetStatus(ToStatus(response));
        }));
    }

    // Lượt mới hoặc rời Game Over: bỏ kết quả chưa gửi xong (GDD LDB-6)
    void OnRunStarted()
    {
        this.Discard();
    }

    void Discard()
    {
        _pending = null;
        _submitVersion++;
        this.SetStatus(new SubmitStatus { State = SubmitState.Idle });
    }

    void SetStatus(SubmitStatus status)
    {
        Status = status;
        SubmitStatusChanged?.Invoke(status);
    }

    static SubmitStatus ToStatus(SubmitResponse response)
    {
        switch (response.Outcome)
        {
            case SubmitOutcome.Accepted:
            case SubmitOutcome.Duplicate:
                return new SubmitStatus { State = SubmitState.Submitted, Rank = response.Rank };
            case SubmitOutcome.Rejected:
                return new SubmitStatus { State = SubmitState.Rejected, Message = response.Message };
            default:
                return new SubmitStatus { State = SubmitState.NetworkError, Message = response.Message };
        }
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Phím thử khi chưa có UI leaderboard: F7 cho lần gửi / tải kế tiếp của Mock lỗi mạng,
    // F8 gửi lại, F9 tải top 10 map vừa chơi; kết quả ghi ra Console
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F7) && _repository is MockLeaderboardRepository mock)
        {
            mock.FailNextRequest = true;
            Debug.Log("[Leaderboard] Next mock request will fail");
        }
        if (Input.GetKeyDown(KeyCode.F8)) this.RetrySubmit();
        if (Input.GetKeyDown(KeyCode.F9))
        {
            RunResult last = RunController.Instance.LastResult;
            this.LoadTop(last != null ? last.MapId : RunController.GetMapId(0));
        }
    }

    void OnEnable()
    {
        SubmitStatusChanged += LogStatus;
        LeaderboardLoaded += LogPage;
    }

    void OnDisable()
    {
        SubmitStatusChanged -= LogStatus;
        LeaderboardLoaded -= LogPage;
    }

    static void LogStatus(SubmitStatus status)
    {
        Debug.Log($"[Leaderboard] Submit {status.State} rank={status.Rank} {status.Message}");
    }

    void LogPage(LeaderboardPage page)
    {
        Debug.Log($"[Leaderboard] {page.MapId} {page.State} rows={(page.Rows == null ? 0 : page.Rows.Length)} " +
            $"(mock={IsUsingMock}) {page.Message}");
    }
#endif
}
