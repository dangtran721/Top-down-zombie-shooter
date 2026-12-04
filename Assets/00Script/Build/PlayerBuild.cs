using System;
using UnityEngine;

// Giữ BuildState của lượt và các Sub Weapon đang chạy. Thêm lúc chạy trên Player như PlayerStats;
// Player bị Destroy khi hết lượt nên build reset theo (GDD BLD-5, FLW-4)
public class PlayerBuild : MonoBehaviour
{
    PlayerStats _stats;

    public static PlayerBuild Active { get; private set; }

    public BuildState Build { get; private set; }

    // UI nghe để vẽ lại ô build (docs/UI-Contract.md)
    public event Action Changed;

    void Awake()
    {
        Active = this;
        _stats = PlayerStats.GetOrAdd(this.gameObject);
        Build = new BuildState(WeaponCatalog.Main, _stats);
        EventBus.Instance.Sub(EventKeys.k_AddDmg, AddMainDamage);
    }

    void OnDestroy()
    {
        EventBus.Instance.Unsub(EventKeys.k_AddDmg, AddMainDamage);
        if (Active == this) Active = null;
    }

    public static PlayerBuild GetOrAdd(GameObject player)
    {
        if (!player.TryGetComponent(out PlayerBuild build))
        {
            build = player.AddComponent<PlayerBuild>();
        }
        return build;
    }

    public bool TryAddSubWeapon(WeaponDefinition definition)
    {
        if (!Build.TryAddSubWeapon(definition, out WeaponRuntime weapon)) return false;
        this.SpawnBehaviour(weapon);
        Changed?.Invoke();
        return true;
    }

    public void UpgradeWeapon(WeaponRuntime weapon, UpgradeAttribute attribute)
    {
        weapon.ApplyUpgrade(attribute);
        Changed?.Invoke();
    }

    public bool TryAddTome(TomeDefinition definition)
    {
        if (!Build.TryAddTome(definition, out _)) return false;
        Changed?.Invoke();
        return true;
    }

    public void UpgradeTome(TomeRuntime tome)
    {
        Build.UpgradeTome(tome);
        Changed?.Invoke();
    }

    void SpawnBehaviour(WeaponRuntime weapon)
    {
        System.Type behaviourType = GetBehaviourType(weapon.Definition.Kind);
        if (behaviourType == null)
        {
            Debug.LogWarning($"[PlayerBuild] {weapon.Definition.Id} has no behaviour yet");
            return;
        }
        GameObject child = new(weapon.Definition.DisplayName);
        child.transform.SetParent(this.transform, false);
        SubWeaponBehaviour behaviour = (SubWeaponBehaviour)child.AddComponent(behaviourType);
        behaviour.Init(weapon, this.transform);
    }

    static System.Type GetBehaviourType(WeaponKind kind)
    {
        switch (kind)
        {
            case WeaponKind.Boomerang:
                return typeof(BoomerangWeapon);
            case WeaponKind.Fireball:
                return typeof(FireballWeapon);
            case WeaponKind.MagicAura:
                return typeof(MagicAuraWeapon);
            default:
                return null;
        }
    }

    // Nâng cấp Damage cũ (B25) tới khi Upgrade Pool thay: cộng cho Main Weapon, hai dạng dùng chung (GDD WPN-4)
    void AddMainDamage(object[] data)
    {
        Build.MainWeapon.AddBonus(StatType.Damage, (float)data[0], false);
        Changed?.Invoke();
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Phím thử khi chưa có Upgrade Pool (Batch 05): F1–F3 nhận Boomerang / Fireball / Aura,
    // F4 nâng một thuộc tính ngẫu nhiên của một vũ khí ngẫu nhiên, F5 nhận hoặc nâng một Tome ngẫu nhiên
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) this.DebugAddSub(WeaponKind.Boomerang);
        if (Input.GetKeyDown(KeyCode.F2)) this.DebugAddSub(WeaponKind.Fireball);
        if (Input.GetKeyDown(KeyCode.F3)) this.DebugAddSub(WeaponKind.MagicAura);
        if (Input.GetKeyDown(KeyCode.F4)) this.DebugUpgradeWeapon();
        if (Input.GetKeyDown(KeyCode.F5)) this.DebugTome();
    }

    void DebugAddSub(WeaponKind kind)
    {
        bool added = this.TryAddSubWeapon(WeaponCatalog.FindSub(kind));
        Debug.Log($"[PlayerBuild] Add {kind}: {(added ? "ok" : "slot full or owned")}");
    }

    void DebugUpgradeWeapon()
    {
        int index = UnityEngine.Random.Range(-1, Build.SubWeapons.Count);
        WeaponRuntime weapon = index < 0 ? Build.MainWeapon : Build.SubWeapons[index];
        UpgradeAttribute[] upgrades = weapon.Definition.Upgrades;
        UpgradeAttribute attribute = upgrades[UnityEngine.Random.Range(0, upgrades.Length)];
        this.UpgradeWeapon(weapon, attribute);
        Debug.Log($"[PlayerBuild] {weapon.Definition.DisplayName} Lv{weapon.Level}: +{attribute.Stat}");
    }

    void DebugTome()
    {
        TomeDefinition definition = TomeCatalog.All[UnityEngine.Random.Range(0, TomeCatalog.All.Length)];
        TomeRuntime owned = Build.FindTome(definition);
        if (owned != null)
        {
            this.UpgradeTome(owned);
        }
        else if (!this.TryAddTome(definition) && Build.Tomes.Count > 0)
        {
            owned = Build.Tomes[UnityEngine.Random.Range(0, Build.Tomes.Count)];
            this.UpgradeTome(owned);
        }
        owned = owned ?? Build.FindTome(definition);
        Debug.Log($"[PlayerBuild] {owned.Definition.DisplayName} Lv{owned.Level}");
    }
#endif
}
