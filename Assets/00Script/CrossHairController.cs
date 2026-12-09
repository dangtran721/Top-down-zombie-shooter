using UnityEngine;

public class CrossHairController : MonoBehaviour
{
    SpriteRenderer _sr;
    // Scene scale sizes the sprite (UiSkinBuilder sets it for 40 px); the click pulse scales relative to it
    Vector3 _baseScale;
    void Awake()
    {
        _sr = this.GetComponent<SpriteRenderer>();
        _baseScale = this.transform.localScale;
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
        Cursor.visible = !ingame;
        _sr.enabled = ingame;
    }
    void CrosshairAnim()
    {
        if (Input.GetMouseButton(0))
        {
            this.gameObject.transform.localScale = _baseScale * 1.2f;
            return;
        }
        this.gameObject.transform.localScale = _baseScale * 0.8f;
    }
}