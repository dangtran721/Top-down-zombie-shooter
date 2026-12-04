using System;
using UnityEngine;

// Giữ BuildState của lượt và các Sub Weapon đang chạy. Thêm lúc chạy trên Player như PlayerStats;
// Player bị Destroy khi hết lượt nên build reset theo (GDD BLD-5, FLW-4)
public class PlayerBuild : MonoBehaviour
{
    PlayerStats _stats;

    public static PlayerBuild Active { get; private set; }

    public BuildState Build { get; private set; }
    public bool IsPowered { get; private set; }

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
        // Nhận giữa lúc Powered thì được cường hóa ngay, dùng thời gian còn lại (GDD STP-5)
        weapon.SetPowered(IsPowered);
        this.SpawnBehaviour(weapon);
        Changed?.Invoke();
        return true;
    }

    // Star Power bật / tắt cường hóa của mọi vũ khí. Gọi lại khi đang Powered (refresh) không áp thêm lần nữa
    // (GDD STP-2, STP-5). Người gọi: StarPowerController (Batch 06), tạm thời phím thử F6
    public void SetPowered(bool isPowered)
    {
        if (IsPowered == isPowered) return;
        IsPowered = isPowered;
        Build.MainWeapon.SetPowered(isPowered);
        foreach (WeaponRuntime weapon in Build.SubWeapons)
        {
            weapon.SetPowered(isPowered);
        }
        Changed?.Invoke();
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
            case WeaponKind.Lightning:
                return typeof(LightningWeapon);
            case WeaponKind.OrbitingBlade:
                return typeof(OrbitingBladeWeapon);
            case WeaponKind.Bomb:
                return typeof(BombWeapon);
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
    // Phím thử khi chưa có Upgrade Pool và StarPowerController (Batch 05, 06):
    // F1–F3 nhận Boomerang / Fireball / Aura, Shift + F1–F3 nhận Lightning / Orbiting Blade / Bomb,
    // F4 nâng một thuộc tính ngẫu nhiên của một vũ khí ngẫu nhiên, F5 nhận hoặc nâng một Tome ngẫu nhiên,
    // F6 bật Star Power 5 s (bấm lại khi đang Powered thì đặt lại thời gian)
    const float k_DebugPowerSeconds = 5f;
    float _debugPowerLeft;

    void Update()
    {
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (Input.GetKeyDown(KeyCode.F1)) this.DebugAddSub(shift ? WeaponKind.Lightning : WeaponKind.Boomerang);
        if (Input.GetKeyDown(KeyCode.F2)) this.DebugAddSub(shift ? WeaponKind.OrbitingBlade : WeaponKind.Fireball);
        if (Input.GetKeyDown(KeyCode.F3)) this.DebugAddSub(shift ? WeaponKind.Bomb : WeaponKind.MagicAura);
        if (Input.GetKeyDown(KeyCode.F4)) this.DebugUpgradeWeapon();
        if (Input.GetKeyDown(KeyCode.F5)) this.DebugTome();
        if (Input.GetKeyDown(KeyCode.F6))
        {
            _debugPowerLeft = k_DebugPowerSeconds;
            this.SetPowered(true);
        }
        if (_debugPowerLeft > 0f)
        {
            _debugPowerLeft -= Time.deltaTime;
            if (_debugPowerLeft <= 0f) this.SetPowered(false);
        }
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
