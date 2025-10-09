using System;
using UnityEngine;

[Serializable]
public struct FX
{
    public string ID;
    public GameObject Fx;
}

public class FXLibrary : MonoBehaviour
{
    [SerializeField] FX[] _fx;
    public GameObject GetFXByName(string name)
    {
        foreach (FX fx in _fx)
        {
            if (fx.ID != null && fx.ID.Equals (name))
            {
                return fx.Fx;
            }
        }
        return null;
    }

}
