using UnityEngine;

public class EnemyHPBarSpawner : MonoBehaviour
{
    // HP ref:
    [SerializeField] GameObject _hpBar, _hpParent;

    [SerializeField] GameObject _miniBossHp;

    public void EnemyHPBarSpawn(GameObject enemy, Vector3 SpawnPos)
    {
        //hp bay theo:
        GameObject a = ObjectPooling.Instant.GetObjects(_hpBar);
        a.transform.position = SpawnPos;
        a.transform.SetParent(_hpParent.transform, true);
        a.gameObject.SetActive(true);

        //lấy component để dùng hàm
        FollowTarget follow = a.GetComponent<FollowTarget>();
        follow.SetTarget(enemy.transform);
        BindBar(enemy, a);
        //Debug.Log("hp following: " + enemy.name);
    }

    public void MiniBossHPBarSpawn(GameObject enemy, Vector3 SpawnPos)
    {
        //hp bay theo:
        GameObject a = ObjectPooling.Instant.GetObjects(_miniBossHp);
        a.transform.position = SpawnPos;
        a.transform.SetParent(_hpParent.transform, true);
        a.gameObject.SetActive(true);

        //lấy component để dùng hàm
        FollowTarget follow = a.GetComponent<FollowTarget>();
        follow.SetTarget(enemy.transform);
        BindBar(enemy, a);
        //Debug.Log("hp following: " + enemy.name);
    }

    static void BindBar(GameObject enemy, GameObject bar)
    {
        if (enemy.TryGetComponent(out DamageReceiverControl receiver))
        {
            receiver.BindHpBar(bar.GetComponentInChildren<HpBar>(true));
        }
    }
}
