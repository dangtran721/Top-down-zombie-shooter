using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD Dash (docs/UI-Design.md C10): the ring and the water in the tanks refill as the cooldown runs out.
// Cooldown has no event (docs/UI-Contract.md §1), so it is read every frame; the label changes only on ready / cooldown
public class HudDashView : MonoBehaviour
{
    [Tooltip("Radial 360 Filled image")]
    [SerializeField] Image _ring;
    [Tooltip("Vertical Filled image of the water inside the tanks")]
    [SerializeField] Image _tankFill;
    [SerializeField] TMP_Text _label;

    PlayerBuild _build;
    PlayerController _player;
    int _shownState = -1;

    void LateUpdate()
    {
        // The player is recreated every run; PlayerBuild.Active points at the current one
        if (PlayerBuild.Active != _build)
        {
            _build = PlayerBuild.Active;
            _player = _build != null ? _build.GetComponent<PlayerController>() : null;
        }
        float ready = 1f;
        if (_player != null && _player.DashCooldownDuration > 0f)
        {
            ready = 1f - _player.DashCooldownRemaining / _player.DashCooldownDuration;
        }
        _ring.fillAmount = ready;
        _tankFill.fillAmount = ready;
        int state = ready >= 1f ? 1 : 0;
        if (state == _shownState) return;
        _shownState = state;
        _label.SetText(state == 1 ? "DASH  E" : "DASH");
    }
}
