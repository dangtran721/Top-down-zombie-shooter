using UnityEngine;

// Đánh dấu vật cản không phá được (GDD NAV-1). Nhận diện bằng component thay vì layer riêng, để không phải
// đổi cài đặt project; collider của vật cản là collider thường (không trigger) nên chặn player và quái
public class Obstacle : MonoBehaviour
{
}
