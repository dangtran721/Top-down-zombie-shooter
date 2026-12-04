using UnityEngine;

// Tên người chơi: lưu tên nhập gần nhất trên máy (GDD D12), luật tên theo LDB-8
public static class PlayerProfile
{
    public const int k_MaxNameLength = 12;
    const string k_PrefsKey = "PlayerName";
    const string k_DefaultName = "Player";

    public static string Name
    {
        get
        {
            string saved = PlayerPrefs.GetString(k_PrefsKey, k_DefaultName);
            return IsValidName(saved) ? saved.Trim() : k_DefaultName;
        }
    }

    // 1–12 ký tự sau khi bỏ khoảng trắng đầu cuối; chữ cái (kể cả có dấu) và chữ số; không lọc từ
    public static bool IsValidName(string name)
    {
        if (name == null) return false;
        string trimmed = name.Trim();
        if (trimmed.Length < 1 || trimmed.Length > k_MaxNameLength) return false;
        foreach (char c in trimmed)
        {
            if (!char.IsLetterOrDigit(c) && c != ' ') return false;
        }
        return true;
    }

    public static bool TrySetName(string name, out string error)
    {
        if (!IsValidName(name))
        {
            error = $"Name must be 1-{k_MaxNameLength} letters or digits.";
            return false;
        }
        PlayerPrefs.SetString(k_PrefsKey, name.Trim());
        PlayerPrefs.Save();
        error = null;
        return true;
    }
}
