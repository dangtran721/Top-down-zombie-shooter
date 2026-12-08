using UnityEngine;

// Static combat prefabs that runtime code spawns (weapon hits, projectiles, short visuals, placeholder obstacles), so
// no art is built at runtime (Base TD rule: runtime only binds static assets). One small asset in Resources, loaded
// once and cached (PERF-NO-RESOURCES exception, TDD Decision Log). Built by the editor tool CombatPrefabBuilder
[CreateAssetMenu(menuName = "Config/CombatPrefabLibrary")]
public class CombatPrefabLibrary : ScriptableObject
{
    const string k_ResourcePath = "CombatPrefabLibrary";

    [SerializeField] ErasingHand _erasingHand;
    [SerializeField] WaterBalloon _waterBalloon;
    [SerializeField] BoomerangProjectile _boomerang;
    [SerializeField] FireballProjectile _fireball;
    [SerializeField] Transform _auraVisual;
    [SerializeField] ExplosionVisual _explosion;
    [SerializeField] ExplosionVisual _bolt;
    [SerializeField] Obstacle _placeholderObstacle;

    static CombatPrefabLibrary _instance;
    static bool _hasLoaded;
    static bool _hasWarnedMissing;

    public static CombatPrefabLibrary Instance
    {
        get
        {
            if (!_hasLoaded)
            {
                _hasLoaded = true;
                _instance = Resources.Load<CombatPrefabLibrary>(k_ResourcePath);
            }
            return _instance;
        }
    }

    public ErasingHand ErasingHand => _erasingHand;
    public WaterBalloon WaterBalloon => _waterBalloon;
    public BoomerangProjectile Boomerang => _boomerang;
    public FireballProjectile Fireball => _fireball;
    // Unit-diameter circle; the aura scales it to its radius
    public Transform AuraVisual => _auraVisual;
    // Unit-diameter circle that hides itself after Play; the sprite sits on a child
    public ExplosionVisual Explosion => _explosion;
    // Unit-length bar that hides itself after Play
    public ExplosionVisual Bolt => _bolt;
    // Unit box with collider; MapRuntime scales it to a merged row of blocked cells
    public Obstacle PlaceholderObstacle => _placeholderObstacle;

    // Logs once when the library or one of its prefabs is missing (run the builder) and returns null
    public static T Get<T>(System.Func<CombatPrefabLibrary, T> pick, string name) where T : Object
    {
        T prefab = Instance != null ? pick(Instance) : null;
        if (prefab == null && !_hasWarnedMissing)
        {
            _hasWarnedMissing = true;
            Debug.LogError("[CombatPrefabLibrary] Missing " + name + "; run INK PANIC/Combat/Build Combat Prefabs");
        }
        return prefab;
    }
}
