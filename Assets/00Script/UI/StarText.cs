using TMPro;
using UnityEngine;

// Display only; StarPowerController owns the star count
public class StarText : MonoBehaviour
{
    TextMeshProUGUI _text;

    void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    void EventStarCountUpdate(object[] data)
    {
        StarSnapshot stars = (StarSnapshot)data[0];
        _text.SetText("{0}", stars.Collected);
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
