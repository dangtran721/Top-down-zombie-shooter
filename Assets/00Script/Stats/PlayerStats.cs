using System;
using UnityEngine;

// Stat của player trong một lượt (GDD PLY-6): giá trị gốc lấy từ field cũ trên prefab, cộng modifier của Tome.
// Prefab chưa có component này thì được thêm lúc chạy (TDD Decision Log), nên không cần sửa map prefab
public class PlayerStats : MonoBehaviour
{
    [Tooltip("HP hồi mỗi giây lúc bắt đầu lượt (GDD B32)")]
    [Min(0)]
    [SerializeField] float _baseHpRegen;

    readonly float[] _base = new float[StatModifiers.k_Size];
    readonly StatModifiers _modifiers = new();

    // Một player mỗi lượt; Retry tạo player mới trước khi player cũ bị Destroy
    public static PlayerStats Active { get; private set; }

    public StatModifiers Modifiers => _modifiers;

    public event Action Changed;

    void Awake()
    {
        Active = this;
        _base[(int)StatType.ExpGain] = 1f;
        _base[(int)StatType.HpRegen] = _baseHpRegen;
    }

    void OnDestroy()
    {
        if (Active == this)
        {
            Active = null;
        }
    }

    public static PlayerStats GetOrAdd(GameObject player)
    {
        if (!player.TryGetComponent(out PlayerStats stats))
        {
            stats = player.AddComponent<PlayerStats>();
        }
        return stats;
    }

    public float Get(StatType stat) => StatFormula.Evaluate(stat, _base[(int)stat], _modifiers);

    public float GetBase(StatType stat) => _base[(int)stat];

    public void SetBase(StatType stat, float value)
    {
        _base[(int)stat] = value;
        Changed?.Invoke();
    }

    public void AddFlat(StatType stat, float value)
    {
        _modifiers.AddFlat(stat, value);
        Changed?.Invoke();
    }

    public void AddPercent(StatType stat, float value)
    {
        _modifiers.AddPercent(stat, value);
        Changed?.Invoke();
    }

    public void ClearModifiers()
    {
        _modifiers.Clear();
        Changed?.Invoke();
    }
}
