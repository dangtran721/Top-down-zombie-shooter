
using UnityEngine;

public class BouncingAnimScript : MonoBehaviour
{
    [SerializeField] float _bouncingDis = 0.5f;
    Vector3 _startPos;

    void Start()
    {
        _startPos = this.transform.localPosition;
    }

    void Update()
    {
        // Tạo hiệu ứng nhún cho Avatar
        float bounce = Mathf.PingPong(Time.time * 2f, _bouncingDis);
        this.transform.localPosition = _startPos + new Vector3(0, bounce, 0);
    }
}
