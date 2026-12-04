using System;

// Kết quả một lượt, chụp một lần khi player chết; không sửa sau khi tạo (GDD RUN-1, RUN-3)
[Serializable]
public class RunResult
{
    public string RunId;
    public string PlayerName;
    public string MapId;
    public int Wave;
    public float SurvivalSeconds;
    public int Kills;
    public int PlayerLevel;
    public FinalBuild Build;
    public string GameVersion;
}
