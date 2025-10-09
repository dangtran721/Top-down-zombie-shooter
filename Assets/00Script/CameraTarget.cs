using UnityEngine;

public class CameraTarget : MonoBehaviour
{
    [SerializeField] float _offSetCameraDistance = 1.5f;
    void Start()
    {
        EventBus.Instance.Notify("CameraTarget",this.gameObject);
    }
    void Update()
    // này là do cinemachine nó nhìn dô thằng này 
    // chủ yếu để tạo hiệu ứng camera trượt thêm 1 đoạn 1.5f phía trước nữa
    {   // lấy tọa độ chuột
        Vector3 MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        MousePos.z = 0;
        this.transform.position = MousePos;

        //  tính khoảng cách 
        Vector3 dir = MousePos - this.transform.parent.position;

        // lấy tọa độ tương đối ( khác vs position )
        this.transform.localPosition = dir.normalized * _offSetCameraDistance;
    }
}
