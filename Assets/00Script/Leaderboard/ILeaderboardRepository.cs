using System;
using System.Collections;

// Nơi lưu leaderboard (TDD 6-REPO). Hàm trả về coroutine để LeaderboardService chạy; kết quả qua callback
public interface ILeaderboardRepository
{
    IEnumerator Submit(RunResult result, Action<SubmitResponse> onDone);
    IEnumerator LoadTop(string mapId, int limit, Action<LeaderboardPage> onDone);
}
