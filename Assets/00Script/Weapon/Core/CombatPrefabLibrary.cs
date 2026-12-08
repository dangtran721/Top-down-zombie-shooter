using UnityEngine;

// Static combat prefabs that runtime code spawns (weapon hits, projectiles), so no art is built at runtime
// (Base TD rule: runtime only binds static assets). One small asset in Resources, loaded once and cached
// (PERF-NO-RESOURCES exception, TDD Decision Log). Built by the editor tool CombatPrefabBuilder
[CreateAssetMenu(menuName = "Config/CombatPrefabLibrary")]
public class CombatPrefabLibrary : ScriptableObject
{
    const string k_ResourcePath = "CombatPrefabLibrary";

    [SerializeField] ErasingHand _erasingHand;
    [SerializeField] WaterBalloon _waterBalloon;

    static CombatPrefabLibrary _instance;
    static bool _hasLoaded;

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
}
