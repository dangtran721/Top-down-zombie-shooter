using UnityEngine;

public class GetSpawnPos : MonoBehaviour
{
    [SerializeField] float _offSetCameraDistance = 3f;
    Vector3 _spawnPos = Vector3.zero;
   public Vector3 SpawnPos => _spawnPos;
    Camera cam;
    void Awake()
    {
        cam = Camera.main;
    }
     Vector3 RandX(float y)
    {
        Vector3 RandX = cam.ViewportToWorldPoint
        (new Vector3(Random.value, y, cam.nearClipPlane));
        return RandX;
    }
    Vector3 RandY(float x)
    {
        Vector3 RandY = cam.ViewportToWorldPoint(
        new Vector3(x, Random.value, cam.nearClipPlane));
        return RandY;
    }
   public Vector3 GetRandomEnemySpawnPos()
    {
        int SideRand = Random.Range(1, 4);
        switch (SideRand)
        {
            case 1:
                Vector3 top = RandX(1f);
                _spawnPos = new Vector3(top.x, top.y + _offSetCameraDistance, 0f);

                break;
            case 2:
                Vector3 bottom = RandX(0);
                _spawnPos = new Vector3(bottom.x, bottom.y - _offSetCameraDistance, 0f);

                break;
            case 3:
                Vector3 right = RandY(1f);
                _spawnPos = new Vector3(right.x, right.y + _offSetCameraDistance, 0f);

                break;
            case 4:
                Vector3 left = RandX(0);
                _spawnPos = new Vector3(left.x, left.y - _offSetCameraDistance, 0f);

                break;
        }
        return _spawnPos;

    }
}
