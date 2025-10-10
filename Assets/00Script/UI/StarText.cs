using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StarText : MonoBehaviour
{
    TextMeshProUGUI _text;
    int _starCount = 0;
    void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
        
    }

    void EventTextUpdate(object[] data)
    {
        _starCount++;
        _text.text = _starCount.ToString();
        if (_starCount % 20 == 0)
        {
            EventBus.Instance.Notify("POWERbyStarcount");
        }
    }

    void ResetStarText(object[] data)
    {
        _starCount = 0;
    _text.text = _starCount.ToString();
    }

    void OnEnable()
    {
        _text.text = _starCount.ToString();
        EventBus.Instance.Sub("StarText", EventTextUpdate);
        EventBus.Instance.Sub("ResetStarText", ResetStarText);
    }
    
    void OnDisable()
    {
        EventBus.Instance.Unsub("StarText", EventTextUpdate);
        EventBus.Instance.Unsub("ResetStarText", ResetStarText);
    }
    
}
