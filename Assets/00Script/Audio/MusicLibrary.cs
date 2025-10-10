using System;
using System.Collections;
using UnityEngine;

    [Serializable]
 public struct MusicSound
    {
       public string GroupID;
       public AudioClip [] Clips;
    }

public class MusicLibrary : MonoBehaviour
{
    [SerializeField] MusicSound[] musicSound;

    public AudioClip MusicClips(string name)
    {
        foreach (MusicSound s in musicSound)
        {
            if (s.GroupID == name)
            {
                return s.Clips[UnityEngine.Random.Range(0, s.Clips.Length)];
            }
        }
        return null;
    }

    
}

