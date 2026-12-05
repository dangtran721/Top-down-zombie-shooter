using System;
using System.Collections.Generic;
using UnityEngine;
public enum WeaponType
{
    Rifle,
    Pistol
}
// Keeps the main weapon object active. The main weapon is always the Water Gun (Pistol in code); the Rifle object
// is left in the prefab but never shown since GDD R2.10. Star counting moved to StarPowerController
public class SwitchWeapon : MonoBehaviour
{
    [Serializable]
    struct WeaponSwitching
    {
        public WeaponType type;
        public GunBase weapon;
    }

    public WeaponType _current = WeaponType.Rifle;
    [SerializeField] List<WeaponSwitching> _weaponList = new();

    void Start()
    {
        foreach (WeaponSwitching weapon in _weaponList)
        {
            weapon.weapon.gameObject.SetActive(false);
        }
        this.SwitchWeapons(WeaponType.Pistol);
    }

    void SwitchWeapons(WeaponType nextWeapon)
    {
        if (nextWeapon == _current) return;
        foreach (WeaponSwitching weapon in _weaponList)
        {
            if (weapon.type == _current)
            {
                weapon.weapon.gameObject.SetActive(false);
            }
        }
        foreach (WeaponSwitching weapon in _weaponList)
        {
            if (weapon.type == nextWeapon)
            {
                weapon.weapon.gameObject.SetActive(true);
            }
        }
        _current = nextWeapon;
    }
}
