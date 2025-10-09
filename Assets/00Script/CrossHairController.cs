using UnityEngine;

public class CrossHairController : MonoBehaviour
{
    SpriteRenderer _sr;
    void Awake()
    {
        _sr = this.GetComponent<SpriteRenderer>();
        UIStateMain.Instance.OnStateChanged += CursorInvisible;
        this.CursorInvisible(UIStateMain.Instance.CurrentState);

    }
    void Update()
    {
        this.CursorFollow();
        this.CrosshairAnim();
    }
    void CursorFollow()
    {
        // lấy tọa độ chuột
        Vector3 MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        MousePos.z = 0;
        this.transform.position = MousePos;
    }
    void CursorInvisible(UIState state)
    {
        bool ingame = state == UIState.InGameHub;
        Debug.Log("ingame: " + ingame);
        Cursor.visible = !ingame;
        _sr.enabled = ingame;
    }
    void CrosshairAnim()
    {
        if (Input.GetMouseButton(0))
        {
            this.gameObject.transform.localScale = new Vector3(1.2f, 1.2f);
            return;
        }
        this.gameObject.transform.localScale = new Vector3(0.8f,0.8f);
    }
}