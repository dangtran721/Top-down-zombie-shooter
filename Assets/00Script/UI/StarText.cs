using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Display only; StarPowerController owns the star count. HUD star panel (docs/UI-Design.md C09): progress toward
// the next Star Power as "n / threshold" with a fill, and the Powered time left while it is active
public class StarText : MonoBehaviour
{
    [Tooltip("Horizontal Filled image of the progress bar (optional)")]
    [SerializeField] Image _progressFill;
    [Tooltip("Shows the Powered time left; hidden while accumulating (optional)")]
    [SerializeField] TMP_Text _poweredText;

    TextMeshProUGUI _text;
    int _shownSeconds = -1;

    void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_StarCountUpdate, EventStarCountUpdate);
    }

    // Remaining Powered time has no event (docs/UI-Contract.md §1); the text changes once per second
    void Update()
    {
        if (_poweredText == null) return;
        StarPowerController power = StarPowerController.Active;
        bool isPowered = power != null && power.IsPowered;
        if (_poweredText.gameObject.activeSelf != isPowered)
        {
            _poweredText.gameObject.SetActive(isPowered);
            _shownSeconds = -1;
        }
        if (!isPowered) return;
        int seconds = Mathf.CeilToInt(power.RemainingSeconds);
        if (seconds == _shownSeconds) return;
        _shownSeconds = seconds;
        _poweredText.SetText("POWERED {0}s", seconds);
    }

    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_StarCountUpdate, EventStarCountUpdate);
    }

    void EventStarCountUpdate(object[] data)
    {
        StarSnapshot stars = (StarSnapshot)data[0];
        if (_progressFill == null)
        {
            _text.SetText("{0}", stars.Collected);
            return;
        }
        _text.SetText("{0} / {1}", stars.Progress, stars.Threshold);
        _progressFill.fillAmount = stars.Threshold > 0 ? (float)stars.Progress / stars.Threshold : 0f;
    }
}
