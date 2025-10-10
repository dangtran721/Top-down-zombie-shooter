using UnityEngine;
public enum Type
{
    Damage,
    DashCoolDown,
    MaxHp,
    FullHp
 }

[CreateAssetMenu(menuName = "Upgrade Stats")]
public class UpgradeStats : ScriptableObject
{
    [SerializeField] public string DisplayName;
    [SerializeField] public Type UpgradeType;

}
