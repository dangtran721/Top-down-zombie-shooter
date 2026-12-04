using UnityEngine;

public class EnemySpawnRate : MonoBehaviour
{
   [SerializeField] int _randEnemyNumber; // stt của enemy 
    public int RandEnemyNumber => _randEnemyNumber;

    public int GetSpawnRate(int commonEnemyChance)
    {
        _randEnemyNumber = Random.Range(0, 100);
        if (_randEnemyNumber < commonEnemyChance) _randEnemyNumber = 0;
        else _randEnemyNumber = 1;
        return _randEnemyNumber;
    }
}
