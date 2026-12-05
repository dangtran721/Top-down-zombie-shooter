using UnityEngine;

// Star counter and Star Power timer of one run (GDD STP-1..5, ITM-3). Added at runtime on the player next to
// PlayerBuild; the player is destroyed with the map, so every run starts with no stars and not powered
public class StarPowerController : MonoBehaviour
{
    int _collected;
    PlayerBuild _build;

    public static StarPowerController Active { get; private set; }

    public bool IsPowered { get; private set; }
    // Gameplay time left; it stops while the game is paused or a popup is open (scaled time)
    public float RemainingSeconds { get; private set; }
    public float DurationSeconds => this.Config.StarPowerSeconds;
    public int Threshold => this.Config.StarsPerPower;

    ProgressionConfig Config => PlayerLevel.Instance != null ? PlayerLevel.Instance.Config : ProgressionConfig.Default;

    void Awake()
    {
        Active = this;
        _build = PlayerBuild.GetOrAdd(this.gameObject);
    }

    void OnEnable()
    {
        EventBus.Instance.Sub(EventKeys.k_StarCollected, StarCollected);
        EventBus.Instance.Sub(EventKeys.k_ResetStarCount, ResetStarCount);
    }

    void Start()
    {
        this.PublishStars();
    }

    void Update()
    {
        if (!IsPowered) return;
        RemainingSeconds -= Time.deltaTime;
        if (RemainingSeconds <= 0f) this.End();
    }

    void OnDisable()
    {
        EventBus.Instance.Unsub(EventKeys.k_StarCollected, StarCollected);
        EventBus.Instance.Unsub(EventKeys.k_ResetStarCount, ResetStarCount);
    }

    void OnDestroy()
    {
        if (Active == this) Active = null;
    }

    public static StarPowerController GetOrAdd(GameObject player)
    {
        if (!player.TryGetComponent(out StarPowerController controller))
        {
            controller = player.AddComponent<StarPowerController>();
        }
        return controller;
    }

    // Starts Star Power, or refills the timer when already powered without stacking the boost (GDD STP-3, D06)
    public void Activate()
    {
        RemainingSeconds = this.DurationSeconds;
        if (IsPowered)
        {
            EventBus.Instance.Notify(EventKeys.k_StarPowerRefreshed);
            return;
        }
        IsPowered = true;
        _build.SetPowered(true);
        EventBus.Instance.Notify(EventKeys.k_StarPowerStarted);
    }

    void End()
    {
        IsPowered = false;
        RemainingSeconds = 0f;
        _build.SetPowered(false);
        EventBus.Instance.Notify(EventKeys.k_StarPowerEnded);
    }

    // Every Threshold stars triggers Star Power; stars keep counting while powered (GDD STP-1)
    void StarCollected(object[] data)
    {
        _collected++;
        this.PublishStars();
        if (this.Threshold > 0 && _collected % this.Threshold == 0) this.Activate();
    }

    void ResetStarCount(object[] data)
    {
        _collected = 0;
        this.PublishStars();
    }

    void PublishStars()
    {
        EventBus.Instance.Notify(EventKeys.k_StarCountUpdate, new StarSnapshot(_collected, this.Threshold));
    }
}
