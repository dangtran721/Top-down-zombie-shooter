using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SoundGroup
{
    public string ID;
    public AudioClip[] Clips;
}

[CreateAssetMenu(menuName = "Audio/SoundLibrary")]
public class AudioTest : ScriptableObject
{
    [SerializeField] SoundGroup[] groups;
    Dictionary<string, AudioClip[]> _map;

    public void Build()
    {
        _map = new Dictionary<string, AudioClip[]>(StringComparer.Ordinal);
        foreach (var g in groups)
        {
            if (string.IsNullOrEmpty(g.ID) || g.Clips == null || g.Clips.Length == 0) continue;
            if (!_map.ContainsKey(g.ID))
                _map.Add(g.ID, g.Clips);
        }
    }

    public AudioClip Get(string id)
    {
        if (_map == null) Build();
        if (_map.TryGetValue(id, out var clips) && clips.Length > 0)
            return clips[UnityEngine.Random.Range(0, clips.Length)];
        return null;
    }
}
