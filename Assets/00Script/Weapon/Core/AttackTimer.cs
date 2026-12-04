using UnityEngine;

// Nhịp đánh của một vũ khí. Cộng dồn thời gian nên nhịp ngắn hơn một frame vẫn đánh đủ số lượt
// (TDD 5-TICK). Giới hạn kỹ thuật k_MaxAttacksPerFrame chặn vòng lặp khi tốc đánh tăng không giới hạn
public struct AttackTimer
{
    public const int k_MaxAttacksPerFrame = 8;

    static bool _hasWarned;
    float _elapsed;

    public void Advance(float deltaTime)
    {
        _elapsed += deltaTime;
    }

    public bool IsReady(float interval) => _elapsed >= interval;

    // Chưa có mục tiêu: giữ ở mức vừa đủ một lượt, không tích thêm lượt (GDD WPN-6)
    public void HoldReady(float interval)
    {
        _elapsed = Mathf.Min(_elapsed, interval);
    }

    public void SetReady(float interval)
    {
        _elapsed = interval;
    }

    // Trả về số lượt đánh của frame này và giữ phần dư sang frame sau
    public int Consume(float interval)
    {
        interval = Mathf.Max(interval, 0.0001f);
        int count = Mathf.FloorToInt(_elapsed / interval);
        if (count <= 0) return 0;

        if (count > k_MaxAttacksPerFrame)
        {
            if (!_hasWarned)
            {
                _hasWarned = true;
                Debug.LogWarning($"[AttackTimer] Attack interval {interval:0.####}s hit the technical limit of " +
                    $"{k_MaxAttacksPerFrame} attacks per frame (TDD 5-TICK)");
            }
            _elapsed = 0f;
            return k_MaxAttacksPerFrame;
        }
        _elapsed -= count * interval;
        return count;
    }
}
