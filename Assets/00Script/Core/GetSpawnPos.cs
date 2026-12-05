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
    // World rect seen by the main camera
    public Rect GetCameraRect()
    {
        Vector3 min = cam.ViewportToWorldPoint(new Vector3(0f, 0f, cam.nearClipPlane));
        Vector3 max = cam.ViewportToWorldPoint(new Vector3(1f, 1f, cam.nearClipPlane));
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

   public Vector3 GetRandomEnemySpawnPos()
    {
        return this.GetEnemySpawnPos(Random.Range(1, 5));
    }

    // Point beyond one camera side: 1 top, 2 bottom, 3 right, 4 left
    public Vector3 GetEnemySpawnPos(int side)
    {
        switch (side)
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
                _spawnPos = new Vector3(right.x + _offSetCameraDistance, right.y, 0f);

                break;
            case 4:
                Vector3 left = RandY(0);
                _spawnPos = new Vector3(left.x - _offSetCameraDistance, left.y, 0f);

                break;
        }
        return _spawnPos;

    }
}
