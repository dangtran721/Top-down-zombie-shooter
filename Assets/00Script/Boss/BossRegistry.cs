using System;
using System.Collections.Generic;
using UnityEngine;

public struct BossSnapshot
{
    public int InstanceId;
    public string Id;
    public string Name;
    public float Hp;
    public float MaxHp;
}

// A boss is about to rise at a gate; there is no boss object yet (GDD SPW-7 Warning)
public struct BossGateWarningInfo
{
    public string BossId;
    public Vector2 Position;
    public float Seconds;
}

public struct BossTelegraph
{
    public int InstanceId;
    public string SkillId;
    public float Seconds;
    public Vector2 Position;
    public Vector2 Direction;
}

// Boss đang sống và event cho UI: xuất hiện, HP, chết, báo hiệu skill (GDD BOS-1, BOS-3; docs/UI-Contract.md
// mục 3). Hỗ trợ nhiều boss cùng lúc qua InstanceId. C# event tạm thay key EventBus tới khi EventKeys.cs
// được commit
public static class BossRegistry
{
    static readonly List<BossDamageReceiver> _active = new();

    public static IReadOnlyList<BossDamageReceiver> Active => _active;

    public static event Action<BossSnapshot> BossSpawned;
    public static event Action<BossSnapshot> BossHpChanged;
    public static event Action<int> BossDied;
    public static event Action<BossTelegraph> SkillTelegraphed;
    public static event Action<BossGateWarningInfo> BossGateWarning;

    public static void Register(BossDamageReceiver boss)
    {
        if (_active.Contains(boss)) return;
        _active.Add(boss);
        BossSpawned?.Invoke(boss.CreateSnapshot());
    }

    public static void Unregister(BossDamageReceiver boss)
    {
        _active.Remove(boss);
    }

    public static void NotifyHpChanged(BossDamageReceiver boss)
    {
        BossHpChanged?.Invoke(boss.CreateSnapshot());
    }

    public static void NotifyDied(BossDamageReceiver boss)
    {
        _active.Remove(boss);
        BossDied?.Invoke(boss.GetInstanceID());
    }

    public static void NotifyTelegraph(BossTelegraph telegraph)
    {
        SkillTelegraphed?.Invoke(telegraph);
    }

    public static void NotifyGateWarning(BossGateWarningInfo warning)
    {
        BossGateWarning?.Invoke(warning);
    }
}
