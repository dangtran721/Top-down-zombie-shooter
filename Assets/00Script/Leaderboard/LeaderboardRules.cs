using UnityEngine;

// Kiểm tra hợp lý cơ bản của một kết quả (GDD LDB-7). Mock dùng trực tiếp; server Supabase làm lại
// cùng các luật trong hàm submit_score (docs/supabase/leaderboard.sql). Không phải chống gian lận
public static class LeaderboardRules
{
    // Dung sai số wave so với thời gian sống (B31, giá trị thử)
    const int k_WaveTolerance = 1;

    static readonly string[] _knownMaps = { "jungle", "desert", "dungeon" };

    public static bool IsPlausible(RunResult result, out string reason)
    {
        if (!PlayerProfile.IsValidName(result.PlayerName))
        {
            reason = "Invalid name";
            return false;
        }
        if (System.Array.IndexOf(_knownMaps, result.MapId) < 0)
        {
            reason = "Unknown map";
            return false;
        }
        if (result.Wave < 1 || result.SurvivalSeconds < 0f || result.Kills < 0 || result.PlayerLevel < 1)
        {
            reason = "Invalid values";
            return false;
        }

        float waveDuration = SpawnConfig.Default.WaveDuration;
        int maxWave = Mathf.FloorToInt(result.SurvivalSeconds / waveDuration) + 1 + k_WaveTolerance;
        if (result.Wave > maxWave)
        {
            reason = "Wave too high for survival time";
            return false;
        }
        reason = null;
        return true;
    }
}
