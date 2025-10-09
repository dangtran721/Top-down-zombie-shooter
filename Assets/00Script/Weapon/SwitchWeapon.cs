using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public enum WeaponType
{
    Rifle,
    Pistol
}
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
    
    void EventSwitch(object[] data)
    {
        StartCoroutine(SwitchingEnd());
    }
    void SwitchWeapons(WeaponType nextWeapon)
    {
        if (nextWeapon == _current) return;
        foreach (WeaponSwitching weapon in _weaponList)
        {
            if (weapon.type == _current)
            {
                Debug.LogError("switch");
                weapon.weapon.gameObject.SetActive(false);
            }
        }
        foreach (WeaponSwitching weapon in _weaponList)
        {
            if (weapon.type == nextWeapon)
            {
                Debug.LogError("switch");
                weapon.weapon.gameObject.SetActive(true);
            }
        }
        _current = nextWeapon;
    }
    void OnEnable()
    {
        // EventBus.Instance.Sub("SwitchWeapon", EventSwitch);
        EventBus.Instance.Sub("POWERbyStarcount", EventSwitch);
    }
    void OnDisable()
    {
        // EventBus.Instance.Unsub("SwitchWeapon", EventSwitch);
        EventBus.Instance.Unsub("POWERbyStarcount", EventSwitch);
    }
    IEnumerator SwitchingEnd()
    {
        this.SwitchWeapons(WeaponType.Rifle);
        yield return new WaitForSeconds(5f);
        this.SwitchWeapons(WeaponType.Pistol);
    }
}

