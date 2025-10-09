using UnityEngine;
using UnityEngine.InputSystem;

public class AvatarScript : MonoBehaviour
{

    void Update()
    {
        this.PlayerRotation();
    }
    void PlayerRotation() // fix cái bug scale của player - thì súng bị chỉa vô đầu
    {
        if (Input.GetAxisRaw("Horizontal") > 0)
        {
            Vector2 scale = this.transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            this.transform.localScale = scale;
        }
        if (Input.GetAxisRaw("Horizontal") < 0)
        {
            Vector2 scale = this.transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            this.transform.localScale = scale;
        }
    }
}
