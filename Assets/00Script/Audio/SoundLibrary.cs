using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;
[Serializable]
public struct SoundEffect // nội dung của cái menu
{
   public string GroupID;
    public AudioClip[] Clips;
}
public class SoundLibrary : MonoBehaviour
{
    [SerializeField] SoundEffect [] soundEffect; // khai báo menu ra 

    public AudioClip GetClips(string name)
    {
        foreach (SoundEffect a in soundEffect)
        {
            if (a.GroupID == name)
            {
                return a.Clips[Random.Range(0, a.Clips.Length)];
            }
        }
        return null;
    }
}
