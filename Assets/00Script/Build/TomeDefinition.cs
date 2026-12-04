using UnityEngine;

// Một Tome tăng một stat cố định, mỗi cấp một lượng cố định, cộng tuyến tính (GDD TOM-2)
[CreateAssetMenu(menuName = "Config/TomeDefinition")]
public class TomeDefinition : ScriptableObject
{
    [SerializeField] string _id;
    [SerializeField] string _displayName;
    [SerializeField] StatType _stat;
    [Tooltip("Mức tăng mỗi cấp (GDD B34). Phần trăm ghi dạng 0.1 = 10%")]
    [SerializeField] float _amountPerLevel;
    [SerializeField] bool _isPercent;
    [TextArea]
    [SerializeField] string _description;

    public string Id => _id;
    public string DisplayName => _displayName;
    public StatType Stat => _stat;
    public float AmountPerLevel => _amountPerLevel;
    public bool IsPercent => _isPercent;
    public string Description => _description;

    public static TomeDefinition Create(string id, string displayName, StatType stat, float amountPerLevel,
        bool isPercent, string description)
    {
        TomeDefinition definition = CreateInstance<TomeDefinition>();
        definition.hideFlags = HideFlags.HideAndDontSave;
        definition.name = id;
        definition._id = id;
        definition._displayName = displayName;
        definition._stat = stat;
        definition._amountPerLevel = amountPerLevel;
        definition._isPercent = isPercent;
        definition._description = description;
        return definition;
    }
}
