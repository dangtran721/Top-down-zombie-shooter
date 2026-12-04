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
    public void SpawnEnemy(int rand, Vector3 SpawnPos, Transform PlayerPos)
    {
        GameObject enemy = ObjectPooling.Instant.GetObjects(_enemyList[rand]);
        enemy.transform.position = SpawnPos;
        enemy.transform.parent = this.transform;
        enemy.gameObject.SetActive(true);
        EventBus.Instance.Notify(EventKeys.k_EventSpawnUpdate);

        if (enemy.TryGetComponent<EnemyController>(out var ctrl))
        {
            ctrl.PlayerPos = PlayerPos;
        }
        _enemyHP.EnemyHPBarSpawn(enemy, SpawnPos);
    }
    public void MiniBossSpawner(Vector3 SpawnPos, Transform PlayerPos)
    {
        // Chọn ngẫu nhiên trong Boss Pool (GDD BOS-1). Tạm thời pool chung mọi map là danh sách này;
        // pool theo map đi cùng MapDefinition ở Batch 07
        GameObject prefab = _miniBossPrefaps[Random.Range(0, _miniBossPrefaps.Length)];
        GameObject MiniBoss = ObjectPooling.Instant.GetObjects(prefab);
        MiniBoss.transform.position = SpawnPos;
        MiniBoss.transform.parent = this.transform;
        MiniBoss.gameObject.SetActive(true);
        EventBus.Instance.Notify(EventKeys.k_EventSpawnUpdate);

        if (MiniBoss.TryGetComponent<EnemyController>(out var ctrl))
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
