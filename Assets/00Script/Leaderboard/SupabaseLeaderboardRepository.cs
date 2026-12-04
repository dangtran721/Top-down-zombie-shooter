using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

// Leaderboard trên Supabase qua REST bằng UnityWebRequest, không SDK (TDD 5a, 6-NET).
// Schema và hàm submit_score: docs/supabase/leaderboard.sql. Chưa chạy thử với project thật
public class SupabaseLeaderboardRepository : ILeaderboardRepository
{
    readonly LeaderboardConfig _config;

    public SupabaseLeaderboardRepository(LeaderboardConfig config)
    {
        _config = config;
    }

    public IEnumerator Submit(RunResult result, Action<SubmitResponse> onDone)
    {
        string body = JsonUtility.ToJson(SubmitRequest.From(result));
        using UnityWebRequest request = this.CreateRequest("/rest/v1/rpc/submit_score", UnityWebRequest.kHttpVerbPOST);
        request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            onDone(new SubmitResponse { Outcome = SubmitOutcome.NetworkError, Message = request.error });
            yield break;
        }

        SubmitReply reply = JsonUtility.FromJson<SubmitReply>(request.downloadHandler.text);
        onDone(new SubmitResponse
        {
            Outcome = reply.status switch
            {
                "accepted" => SubmitOutcome.Accepted,
                "duplicate" => SubmitOutcome.Duplicate,
                _ => SubmitOutcome.Rejected,
            },
            Rank = reply.rank,
            Message = reply.reason,
        });
    }

    public IEnumerator LoadTop(string mapId, int limit, Action<LeaderboardPage> onDone)
    {
        string query = "/rest/v1/scores?select=player_name,wave,survival_seconds,kills,player_level,final_build,created_at" +
            $"&map_id=eq.{UnityWebRequest.EscapeURL(mapId)}" +
            $"&order=wave.desc,survival_seconds.desc,created_at.asc&limit={limit}";
        using UnityWebRequest request = this.CreateRequest(query, UnityWebRequest.kHttpVerbGET);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            onDone(new LeaderboardPage { MapId = mapId, State = LoadState.NetworkError, Message = request.error });
            yield break;
        }

        // JsonUtility không đọc được mảng gốc nên bọc lại thành object
        ScoreRows parsed = JsonUtility.FromJson<ScoreRows>("{\"rows\":" + request.downloadHandler.text + "}");
        ScoreRow[] source = parsed.rows ?? new ScoreRow[0];
        LeaderboardRow[] rows = new LeaderboardRow[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            rows[i] = source[i].ToRow(i + 1);
        }
        onDone(new LeaderboardPage
        {
            MapId = mapId,
            State = rows.Length == 0 ? LoadState.Empty : LoadState.Loaded,
            Rows = rows,
        });
    }

    UnityWebRequest CreateRequest(string path, string method)
    {
        UnityWebRequest request = new(_config.ProjectUrl.TrimEnd('/') + path, method);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.timeout = _config.TimeoutSeconds;
        request.SetRequestHeader("apikey", _config.AnonKey);
        request.SetRequestHeader("Authorization", "Bearer " + _config.AnonKey);
        return request;
    }

    // Tên field theo tên tham số / cột snake_case của Supabase
#pragma warning disable IDE1006
    [Serializable]
    class BuildEntryDto
    {
        public string id;
        public int level;
    }

    [Serializable]
    class FinalBuildDto
    {
        public BuildEntryDto main;
        public BuildEntryDto[] subs;
        public BuildEntryDto[] tomes;

        public static FinalBuildDto From(FinalBuild build)
        {
            return new FinalBuildDto
            {
                main = ToDto(build.Main),
                subs = ToDtos(build.Subs),
                tomes = ToDtos(build.Tomes),
            };
        }

        public FinalBuild ToBuild()
        {
            return new FinalBuild
            {
                Main = FromDto(main),
                Subs = FromDtos(subs),
                Tomes = FromDtos(tomes),
            };
        }

        static BuildEntryDto ToDto(BuildEntry entry) => new() { id = entry.Id, level = entry.Level };
        static BuildEntry FromDto(BuildEntryDto dto) => dto == null ? default : new BuildEntry(dto.id, dto.level);

        static BuildEntryDto[] ToDtos(BuildEntry[] entries)
        {
            entries ??= new BuildEntry[0];
            BuildEntryDto[] dtos = new BuildEntryDto[entries.Length];
            for (int i = 0; i < entries.Length; i++)
            {
                dtos[i] = ToDto(entries[i]);
            }
            return dtos;
        }

        static BuildEntry[] FromDtos(BuildEntryDto[] dtos)
        {
            dtos ??= new BuildEntryDto[0];
            BuildEntry[] entries = new BuildEntry[dtos.Length];
            for (int i = 0; i < dtos.Length; i++)
            {
                entries[i] = FromDto(dtos[i]);
            }
            return entries;
        }
    }

    [Serializable]
    class SubmitRequest
    {
        public string p_run_id;
        public string p_player_name;
        public string p_map_id;
        public int p_wave;
        public float p_survival_seconds;
        public int p_kills;
        public int p_player_level;
        public FinalBuildDto p_final_build;
        public string p_game_version;

        public static SubmitRequest From(RunResult result)
        {
            return new SubmitRequest
            {
                p_run_id = result.RunId,
                p_player_name = result.PlayerName,
                p_map_id = result.MapId,
                p_wave = result.Wave,
                p_survival_seconds = result.SurvivalSeconds,
                p_kills = result.Kills,
                p_player_level = result.PlayerLevel,
                p_final_build = FinalBuildDto.From(result.Build),
                p_game_version = result.GameVersion,
            };
        }
    }

    [Serializable]
    class SubmitReply
    {
        public string status;
        public string reason;
        public int rank;
    }

    [Serializable]
    class ScoreRow
    {
        public string player_name;
        public int wave;
        public float survival_seconds;
        public int kills;
        public int player_level;
        public FinalBuildDto final_build;
        public string created_at;

        public LeaderboardRow ToRow(int rank)
        {
            return new LeaderboardRow
            {
                Rank = rank,
                PlayerName = player_name,
                Wave = wave,
                SurvivalSeconds = survival_seconds,
                Kills = kills,
                PlayerLevel = player_level,
                Build = final_build != null ? final_build.ToBuild() : default,
                CreatedAtIso = created_at,
            };
        }
    }

    [Serializable]
    class ScoreRows
    {
        public ScoreRow[] rows;
    }
#pragma warning restore IDE1006
}
