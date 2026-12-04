using UnityEngine;

// Cấu hình Supabase. Đặt asset tên "LeaderboardConfig" trong một thư mục Resources; chưa có asset
// hoặc để trống thì LeaderboardService dùng Mock. Chỉ ghi khóa anon, không bao giờ ghi service_role (TDD 6-NET)
[CreateAssetMenu(menuName = "Config/LeaderboardConfig")]
public class LeaderboardConfig : ScriptableObject
{
    public const string k_ResourcePath = "LeaderboardConfig";

    [Tooltip("Ví dụ https://xxxx.supabase.co")]
    [SerializeField] string _projectUrl;
    [Tooltip("Khóa anon public")]
    [SerializeField] string _anonKey;
    [Min(1)]
    [SerializeField] int _timeoutSeconds = 10;

    public string ProjectUrl => _projectUrl;
    public string AnonKey => _anonKey;
    public int TimeoutSeconds => _timeoutSeconds;
    public bool IsConfigured => !string.IsNullOrWhiteSpace(_projectUrl) && !string.IsNullOrWhiteSpace(_anonKey);
}
