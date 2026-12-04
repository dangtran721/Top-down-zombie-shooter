using UnityEngine;

// Hình nổ placeholder: hiện một lúc rồi tắt để trả về pool
public class ExplosionVisual : MonoBehaviour
{
    float _remaining;

    public void Play(float seconds)
    {
        _remaining = seconds;
    }

    void Update()
    {
        _remaining -= Time.deltaTime;
        if (_remaining <= 0f) this.gameObject.SetActive(false);
    }
}
