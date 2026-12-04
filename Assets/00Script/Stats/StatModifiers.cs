using System;

// Tổng modifier theo từng StatType: phần cộng thẳng và phần trăm (0.1 = 10%).
// Mảng cố định theo enum nên đọc trong Update không cấp phát
public class StatModifiers
{
    public static readonly int k_Size = GetSize();

    readonly float[] _flat = new float[k_Size];
    readonly float[] _percent = new float[k_Size];

    public float GetFlat(StatType stat) => _flat[(int)stat];
    public float GetPercent(StatType stat) => _percent[(int)stat];

    public void AddFlat(StatType stat, float value)
    {
        _flat[(int)stat] += value;
    }

    public void AddPercent(StatType stat, float value)
    {
        _percent[(int)stat] += value;
    }

    public void Clear()
    {
        Array.Clear(_flat, 0, k_Size);
        Array.Clear(_percent, 0, k_Size);
    }

    static int GetSize()
    {
        int max = 0;
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            max = Math.Max(max, (int)stat);
        }
        return max + 1;
    }
}
