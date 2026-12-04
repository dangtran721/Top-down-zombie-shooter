using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Leaderboard giả trong bộ nhớ, dùng khi chưa có cấu hình Supabase để kiểm chứng flow (TDD 6-REPO).
// Kiểm tra giống hàm submit_score phía server; dữ liệu mất khi tắt game
public class MockLeaderboardRepository : ILeaderboardRepository
{
    const float k_FakeLatencySeconds = 0.5f;

    readonly List<RunResult> _rows = new();
    readonly HashSet<string> _runIds = new();

    // Bật để thử nhánh lỗi mạng (phím thử trong LeaderboardService)
    public bool FailNextRequest { get; set; }

    public IEnumerator Submit(RunResult result, Action<SubmitResponse> onDone)
    {
        yield return new WaitForSecondsRealtime(k_FakeLatencySeconds);
        if (this.ConsumeFailure())
        {
            onDone(new SubmitResponse { Outcome = SubmitOutcome.NetworkError, Message = "Mock network error" });
            yield break;
        }
        if (!LeaderboardRules.IsPlausible(result, out string reason))
        {
            onDone(new SubmitResponse { Outcome = SubmitOutcome.Rejected, Message = reason });
            yield break;
        }

        // Gửi lại cùng run_id không tạo dòng trùng (GDD LDB-6)
        bool isDuplicate = !_runIds.Add(result.RunId);
        if (!isDuplicate) _rows.Add(result);
        onDone(new SubmitResponse
        {
            Outcome = isDuplicate ? SubmitOutcome.Duplicate : SubmitOutcome.Accepted,
            Rank = this.GetRank(result),
        });
    }

    public IEnumerator LoadTop(string mapId, int limit, Action<LeaderboardPage> onDone)
    {
        yield return new WaitForSecondsRealtime(k_FakeLatencySeconds);
        if (this.ConsumeFailure())
        {
            onDone(new LeaderboardPage { MapId = mapId, State = LoadState.NetworkError, Message = "Mock network error" });
            yield break;
        }

        List<RunResult> sorted = this.GetSorted(mapId);
        int count = Mathf.Min(limit, sorted.Count);
        LeaderboardRow[] rows = new LeaderboardRow[count];
        for (int i = 0; i < count; i++)
        {
            RunResult row = sorted[i];
            rows[i] = new LeaderboardRow
            {
                Rank = i + 1,
                PlayerName = row.PlayerName,
                Wave = row.Wave,
                SurvivalSeconds = row.SurvivalSeconds,
                Kills = row.Kills,
                PlayerLevel = row.PlayerLevel,
                Build = row.Build,
            };
        }
        onDone(new LeaderboardPage
        {
            MapId = mapId,
            State = count == 0 ? LoadState.Empty : LoadState.Loaded,
            Rows = rows,
        });
    }

    bool ConsumeFailure()
    {
        if (!FailNextRequest) return false;
        FailNextRequest = false;
        return true;
    }

    int GetRank(RunResult result)
    {
        return this.GetSorted(result.MapId).IndexOf(result) + 1;
    }

    // Wave cao hơn, rồi thời gian sống dài hơn, rồi gửi trước (thứ tự thêm vào) đứng trên (GDD LDB-4)
    List<RunResult> GetSorted(string mapId)
    {
        List<RunResult> sorted = _rows.FindAll(row => row.MapId == mapId);
        List<RunResult> insertionOrder = new(sorted);
        sorted.Sort((a, b) =>
        {
            if (a.Wave != b.Wave) return b.Wave.CompareTo(a.Wave);
            if (!Mathf.Approximately(a.SurvivalSeconds, b.SurvivalSeconds))
            {
                return b.SurvivalSeconds.CompareTo(a.SurvivalSeconds);
            }
            return insertionOrder.IndexOf(a).CompareTo(insertionOrder.IndexOf(b));
        });
        return sorted;
    }
}
