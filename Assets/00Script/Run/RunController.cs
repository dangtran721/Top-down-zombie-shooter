using System;
using UnityEngine;

// Vòng đời một lượt và Run Statistics (GDD RUN, FLW-3, FLW-4). Tự tạo khi scene nạp, sống suốt game,
// nên không cần sửa scene; nghe event có sẵn của EventBus, không sửa code UI
public class RunController : MonoBehaviour
{
    // Map ID ổn định theo thứ tự map hiện tại; đổi sang MapDefinition ở Batch 07 (TDD 5a)
    static readonly string[] _mapIds = { "jungle", "desert", "dungeon" };

    int _mapIndex = -1;
    bool _isRunning;
    SpawnerStats _spawnerStats;

    public static RunController Instance { get; private set; }

    public float SurvivalSeconds { get; private set; }
    public int Kills { get; private set; }
    public bool IsRunning => _isRunning;
    public string MapId => GetMapId(_mapIndex);
    // Kết quả lượt vừa chết; null khi đang chơi hoặc đã rời Game Over
    public RunResult LastResult { get; private set; }

    // Tạm thay cho k_RunStarted / k_RunEnded tới khi EventKeys.cs được commit (docs/UI-Contract.md)
    public event Action RunStarted;
    public event Action<RunResult> RunEnded;
    // Rời lượt hoặc rời Game Over: kết quả chưa gửi bị bỏ (GDD RUN-4, LDB-6)
    public event Action RunDiscarded;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;
        GameObject host = new("RunController");
        DontDestroyOnLoad(host);
        host.AddComponent<RunController>();
        host.AddComponent<LeaderboardService>();
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        EventBus.Instance.Sub(EventKeys.k_SpawnMaps, OnRunStarted);
        EventBus.Instance.Sub(EventKeys.k_ResetMap, OnMapReset);
        EventBus.Instance.Sub(EventKeys.k_GameOver, OnPlayerDied);
        EventBus.Instance.Sub(EventKeys.k_DestroyTempMap, OnRunLeft);
        EventBus.Instance.Sub(EventKeys.k_EnemyCountControl, OnEnemyKilled);
        EventBus.Instance.Sub(EventKeys.k_MiniBossCountControl, OnEnemyKilled);
    }

    void OnDestroy()
    {
        if (EventBus.Instance == null) return;
        EventBus.Instance.Unsub(EventKeys.k_SpawnMaps, OnRunStarted);
        EventBus.Instance.Unsub(EventKeys.k_ResetMap, OnMapReset);
        EventBus.Instance.Unsub(EventKeys.k_GameOver, OnPlayerDied);
        EventBus.Instance.Unsub(EventKeys.k_DestroyTempMap, OnRunLeft);
        EventBus.Instance.Unsub(EventKeys.k_EnemyCountControl, OnEnemyKilled);
        EventBus.Instance.Unsub(EventKeys.k_MiniBossCountControl, OnEnemyKilled);
    }

    // Scaled time: Pause, popup lên cấp, Game Over đặt timeScale = 0 nên không được tính (GDD RUN-2)
    void Update()
    {
        if (_isRunning) SurvivalSeconds += Time.deltaTime;
    }

    public static string GetMapId(int index)
    {
        return index >= 0 && index < _mapIds.Length ? _mapIds[index] : "unknown";
    }

    // Start (chọn map) và Retry đều gửi k_SpawnMaps; k_ResetMap không dùng làm mốc vì Game Over → Main Menu
    // cũng gửi nó, còn Retry gửi hai lần
    void OnRunStarted(object[] data)
    {
        _mapIndex = (int)data[0];
        SurvivalSeconds = 0f;
        Kills = 0;
        LastResult = null;
        _isRunning = true;
        RunStarted?.Invoke();
    }

    void OnEnemyKilled(object[] data)
    {
        if (_isRunning) Kills++;
    }

    void OnPlayerDied(object[] data)
    {
        if (!_isRunning) return;
        _isRunning = false;
        LastResult = this.CreateResult();
        RunEnded?.Invoke(LastResult);
    }

    // Pause → Main Menu: bỏ lượt, không gửi (GDD RUN-4)
    void OnRunLeft(object[] data)
    {
        this.Discard();
    }

    // Game Over → Retry / Main Menu gửi k_ResetMap khi không còn chơi: bỏ kết quả chưa gửi (GDD LDB-6).
    // k_ResetMap trong lúc chơi (do SpawnMap gửi sau khi tạo map) thì bỏ qua
    void OnMapReset(object[] data)
    {
        if (!_isRunning) this.Discard();
    }

    void Discard()
    {
        _isRunning = false;
        LastResult = null;
        RunDiscarded?.Invoke();
    }

    RunResult CreateResult()
    {
        if (_spawnerStats == null) _spawnerStats = FindAnyObjectByType<SpawnerStats>();
        PlayerBuild build = PlayerBuild.Active;
        return new RunResult
        {
            RunId = Guid.NewGuid().ToString(),
            PlayerName = PlayerProfile.Name,
            MapId = GetMapId(_mapIndex),
            Wave = _spawnerStats != null ? _spawnerStats.CurrentWave : 1,
            SurvivalSeconds = SurvivalSeconds,
            Kills = Kills,
            PlayerLevel = PlayerLevel.Instance != null ? PlayerLevel.Instance.Level : 1,
            Build = build != null ? build.Build.CreateSnapshot() : default,
            GameVersion = Application.version,
        };
    }
}
