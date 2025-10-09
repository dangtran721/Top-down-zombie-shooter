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
        EventBus.Instance.Notify("EventSpawnUpdate");

//        EventBus.Instance.Notify("EnemyDeactive", enemy);

        if (enemy.TryGetComponent<EnemyController>(out var ctrl))
        {
            ctrl.PlayerPos = PlayerPos;
        }
        _enemyHP.EnemyHPBarSpawn(enemy, SpawnPos);
    }
    public void MiniBossSpawner(Vector3 SpawnPos, Transform PlayerPos)
    {
        GameObject MiniBoss = ObjectPooling.Instant.GetObjects(_miniBossPrefaps[0]);
        MiniBoss.transform.position = SpawnPos;
        MiniBoss.transform.parent = this.transform;
        MiniBoss.gameObject.SetActive(true);
        EventBus.Instance.Notify("EventSpawnUpdate");

       // EventBus.Instance.Notify("EnemyDeactive", MiniBoss);
        if (MiniBoss.TryGetComponent<EnemyController>(out var ctrl))
        {
            ctrl.PlayerPos = PlayerPos;
        }
        _enemyHP.MiniBossHPBarSpawn(MiniBoss, SpawnPos); 
    }  
}
