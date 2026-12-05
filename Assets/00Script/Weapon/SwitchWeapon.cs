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
    int _starCount;

    void Start()
    {
        foreach (WeaponSwitching weapon in _weaponList)
        {
            weapon.weapon.gameObject.SetActive(false);
        }
        this.SwitchWeapons(WeaponType.Pistol);
        // Map mới bắt đầu từ 0 sao, báo cho HUD
        EventBus.Instance.Notify(EventKeys.k_StarCountUpdate, _starCount);
    }

    // Đủ số sao thì kích hoạt star power (GDD ITM-3, WPN-2)
    void EventStarCollected(object[] data)
    {
        _starCount++;
        EventBus.Instance.Notify(EventKeys.k_StarCountUpdate, _starCount);
        if (_starCount % PlayerLevel.Instance.Config.StarsPerPower == 0)
        {
            StartCoroutine(SwitchingEnd());
        }
    }
    void EventResetStarCount(object[] data)
    {
        _starCount = 0;
        EventBus.Instance.Notify(EventKeys.k_StarCountUpdate, _starCount);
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
    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_StarCollected, EventStarCollected);
        EventBus.Instance.Sub(EventKeys.k_ResetStarCount, EventResetStarCount);
    }
    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_StarCollected, EventStarCollected);
        EventBus.Instance.Unsub(EventKeys.k_ResetStarCount, EventResetStarCount);
    }
    IEnumerator SwitchingEnd()
    {
        this.SwitchWeapons(WeaponType.Rifle);
        yield return new WaitForSeconds(5f);
        this.SwitchWeapons(WeaponType.Pistol);
    }
}

