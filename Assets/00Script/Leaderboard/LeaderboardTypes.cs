using System;

// Kiểu dữ liệu leaderboard dùng chung cho repository và UI (docs/UI-Contract.md mục 5)
public enum SubmitState
{
    Idle,
    Submitting,
    Submitted,
    NetworkError,
    Rejected
}

public enum LoadState
{
    Loading,
    Loaded,
    Empty,
    NetworkError
}

public struct SubmitStatus
{
    public SubmitState State;
    // 0 khi chưa có hạng
    public int Rank;
    public string Message;
}

[Serializable]
public struct LeaderboardRow
{
    public int Rank;
    public string PlayerName;
    public int Wave;
    public float SurvivalSeconds;
    public int Kills;
    public int PlayerLevel;
    public FinalBuild Build;
    public string CreatedAtIso;
}

public struct LeaderboardPage
{
    public string MapId;
    public LoadState State;
    public LeaderboardRow[] Rows;
    public string Message;
}

// Trả lời của server khi gửi: Accepted / Duplicate (đã có run_id) đều tính là đã gửi (GDD LDB-6)
public enum SubmitOutcome
{
    Accepted,
    Duplicate,
    Rejected,
    NetworkError
}

public struct SubmitResponse
{
    public SubmitOutcome Outcome;
    public int Rank;
    public string Message;
}
