using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-10000)]    // chạy siêu sớm
public class AudioPooling : MonoBehaviour
{
  
    #region Singleton
    private static AudioPooling _instant;
    public static AudioPooling Instant => _instant;

    void Awake()
    {
        if (_instant != null && _instant != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instant = this;
    }
    #endregion

    Dictionary<AudioSource, List<AudioSource>> _pools = new();
    public AudioSource GetAudio(AudioSource key)
    {
        // Chỉ tạo List khi gặp source mới, không cấp phát mỗi lần Get
        if (!_pools.TryGetValue(key, out List<AudioSource> list))
        {
            list = new List<AudioSource>();
            _pools.Add(key, list);
        }
        foreach (AudioSource g in list)
        {
            if (g.gameObject.activeSelf)
            {
                continue;
            }
            return g;
        }
        AudioSource g2 = Instantiate(key);
        g2.gameObject.SetActive(false);
        list.Add(g2);
        return g2;
    }
  
}


