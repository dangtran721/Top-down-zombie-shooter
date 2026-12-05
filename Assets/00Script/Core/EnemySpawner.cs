using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    EnemyHPBarSpawner _enemyHP;
    [SerializeField] List<GameObject> _enemyList = new();
    [SerializeField] GameObject[] _miniBossPrefaps;

    void Awake()
    {
        this.LoadComponent();
    }
    void LoadComponent()
    {
        _enemyHP = this.GetComponent<EnemyHPBarSpawner>();
    }
    public void SpawnEnemy(int rand, Vector3 SpawnPos, Transform PlayerPos, bool isPhasing = false,
        float emergingSeconds = 0f)
    {
        GameObject enemy = ObjectPooling.Instant.GetObjects(_enemyList[rand]);
        SpawnPos = ToValidSpawn(SpawnPos);
        enemy.transform.position = SpawnPos;
        // Phasing trước để Steering đọc được cờ; quái thường đi vòng vật cản (GDD NAV-2, ENM-5)
        ObstaclePhasing.Apply(enemy, isPhasing);
        FlowFieldSteering.Ensure(enemy);
        enemy.transform.parent = this.transform;
        // Emerging is set before activation so OnEnable logic (boss skills) already sees it
        bool hasController = enemy.TryGetComponent<EnemyController>(out var ctrl);
        if (hasController) ctrl.BeginEmerging(emergingSeconds);
        enemy.gameObject.SetActive(true);
        EventBus.Instance.Notify(EventKeys.k_EventSpawnUpdate);

        if (hasController)
        {
            ctrl.PlayerPos = PlayerPos;
        }
        _enemyHP.EnemyHPBarSpawn(enemy, SpawnPos);
    }
    // Kẹp vào trong map và ra khỏi vật cản (GDD NAV-2, P07 Provisional)
    static Vector3 ToValidSpawn(Vector3 position)
    {
        return MapRuntime.Active != null ? (Vector3)MapRuntime.Active.ToValidSpawn(position) : position;
    }
    // Chọn ngẫu nhiên trong Boss Pool (GDD BOS-1). Tạm thời pool chung mọi map là danh sách này;
    // pool theo map đi cùng MapDefinition ở Batch 07. Picked at Warning so the warning can name the boss
    public GameObject PickBossPrefab()
    {
        return _miniBossPrefaps[Random.Range(0, _miniBossPrefaps.Length)];
    }

    public static string GetBossId(GameObject bossPrefab)
    {
        return bossPrefab.TryGetComponent(out ZombieBoss boss) && boss.Definition != null ? boss.Definition.Id : "";
    }

    public void MiniBossSpawner(GameObject prefab, Vector3 SpawnPos, Transform PlayerPos, float emergingSeconds)
    {
        GameObject MiniBoss = ObjectPooling.Instant.GetObjects(prefab);
        SpawnPos = ToValidSpawn(SpawnPos);
        MiniBoss.transform.position = SpawnPos;
        // Boss đi vòng vật cản như quái thường (GDD P31 Provisional)
        FlowFieldSteering.Ensure(MiniBoss);
        MiniBoss.transform.parent = this.transform;
        bool hasController = MiniBoss.TryGetComponent<EnemyController>(out var ctrl);
        // Set before activation because ZombieBoss starts its skill loop in OnEnable (GDD SPW-7 Emerging)
        if (hasController) ctrl.BeginEmerging(emergingSeconds);
        MiniBoss.gameObject.SetActive(true);
        EventBus.Instance.Notify(EventKeys.k_EventSpawnUpdate);

        if (hasController)
        {
            ctrl.PlayerPos = PlayerPos;
        }
        if (MiniBoss.TryGetComponent<BossDamageReceiver>(out var boss))
        {
            BossRegistry.Register(boss);
        }
        _enemyHP.MiniBossHPBarSpawn(MiniBoss, SpawnPos); 
    }  
}
