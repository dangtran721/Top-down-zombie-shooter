using TMPro;
using UnityEngine;

// Chỉ hiển thị số sao; bộ đếm nằm ở SwitchWeapon
public class StarText : MonoBehaviour
{
    TextMeshProUGUI _text;

    void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    void EventStarCountUpdate(object[] data)
    {
        _text.SetText("{0}", (int)data[0]);
    }

    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_StarCountUpdate, EventStarCountUpdate);
    }

    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_StarCountUpdate, EventStarCountUpdate);
    }
}
