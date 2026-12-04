using UnityEngine;

// Định nghĩa một loại boss (GDD BOS-1). Chỉ số chiến đấu và skill của boss hiện có vẫn nằm trên prefab
// (ZombieBoss, B11–B14); ở đây là phần dùng chung: ID, tên hiển thị, thưởng, danh sách skill
[CreateAssetMenu(menuName = "Config/BossDefinition")]
public class BossDefinition : ScriptableObject
{
    [SerializeField] string _id;
    [SerializeField] string _displayName;
    [Tooltip("EXP khi giết (GDD ENM-4, B15)")]
    [SerializeField] float _expReward = 100f;
    [Tooltip("Số sao rơi khi giết (GDD ENM-4, B15)")]
    [Min(1)]
    [SerializeField] int _starReward = 5;
    [Tooltip("ID skill để UI và báo hiệu nhận biết")]
    [SerializeField] string[] _skillIds = new string[0];

    public string Id => _id;
    public string DisplayName => _displayName;
    public float ExpReward => _expReward;
    public int StarReward => _starReward;
    public string[] SkillIds => _skillIds;

    public static BossDefinition Create(string id, string displayName, float expReward, int starReward,
        string[] skillIds)
    {
        BossDefinition definition = CreateInstance<BossDefinition>();
        definition.hideFlags = HideFlags.HideAndDontSave;
        definition.name = id;
        definition._id = id;
        definition._displayName = displayName;
        definition._expReward = expReward;
        definition._starReward = starReward;
        definition._skillIds = skillIds;
        return definition;
    }
}
