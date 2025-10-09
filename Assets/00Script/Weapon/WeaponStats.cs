using UnityEngine;

[CreateAssetMenu(menuName = "WeaponStats")]
public class WeaponStats : ScriptableObject
{
   [SerializeField] WeaponType weapon ;
    [SerializeField] public float dmg, atkSpeed, bulletSpeed;
}
