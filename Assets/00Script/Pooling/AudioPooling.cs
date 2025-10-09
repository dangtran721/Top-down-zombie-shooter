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
        List<AudioSource> list = new();
        if (!_pools.ContainsKey(key))
        {
            _pools.Add(key, list);
        }
        else
        {
            list = _pools[key];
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


