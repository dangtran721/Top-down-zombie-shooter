using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Automated Play Mode smoke test, meant for batch mode with the editor closed:
//   Unity -batchmode -projectPath <project> -executeMethod SmokeTest.Run -logFile <log> [-smokeTestResult <file>]
// Drives one run through code calls instead of input: start, level-up queue, pause / settings, star power,
// contact damage, spawn sources, boss gate, death and retry. Writes PASS / FAIL lines to the result file and
// exits with 0 only when every check passed. It checks logic, not visuals
[InitializeOnLoad]
public static class SmokeTest
{
    const string k_ActiveKey = "SmokeTest.Active";
    const string k_ResultKey = "SmokeTest.ResultPath";
    const string k_ScenePath = "Assets/Scenes/NewScene.unity";
    const string k_DefaultResultPath = "Temp/SmokeTestResult.txt";
    const double k_TimeoutSeconds = 300;
    // LevelUpController ignores clicks for 0.4 s after the cards appear
    const double k_PickDelaySeconds = 0.45;
    const BindingFlags k_AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    static readonly List<string> _lines = new();
    static readonly List<string> _errors = new();
    static readonly HashSet<int> _activeEnemies = new();
    // Nested step groups run like coroutines: yielding an IEnumerator runs it to the end first
    static readonly Stack<IEnumerator> _steps = new();
    static Func<bool> _wait;
    static bool _isRunning;
    static bool _autoPick;
    static double _startTime;
    static double _popupSeenTime = -1;
    static int _failures;
    static int _checks;
    static int _hpDrops;
    static float _lastHp = -1f;
    static StarSnapshot _lastStars;
    static int _gateWarnings;
    static string _lastWarningBossId;
    static float _lastWarningTime = -1f;
    static float _lastBossSpawnTime = -1f;

    static SmokeTest()
    {
        if (!SessionState.GetBool(k_ActiveKey, false)) return;
        EditorApplication.playModeStateChanged += PlayModeChanged;
        if (EditorApplication.isPlaying) Begin();
    }

    public static void Run()
    {
        SessionState.SetBool(k_ActiveKey, true);
        SessionState.SetString(k_ResultKey, GetArgument("-smokeTestResult") ?? k_DefaultResultPath);
        EditorSceneManager.OpenScene(k_ScenePath);
        EditorApplication.playModeStateChanged += PlayModeChanged;
        EditorApplication.EnterPlaymode();
    }

    static void PlayModeChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.EnteredPlayMode) Begin();
    }

    static void Begin()
    {
        if (_isRunning) return;
        _isRunning = true;
        _startTime = EditorApplication.timeSinceStartup;
        Application.logMessageReceived += LogReceived;
        _steps.Clear();
        _steps.Push(Steps());
        EditorApplication.update += Tick;
        Log("Smoke test started");
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup - _startTime > k_TimeoutSeconds)
        {
            Check(false, "Whole test finishes before the timeout");
            Finish();
            return;
        }
        PickPopupIfAllowed();
        if (_wait != null && !_wait()) return;
        _wait = null;
        while (_steps.Count > 0)
        {
            IEnumerator current = _steps.Peek();
            bool hasMore;
            try
            {
                hasMore = current.MoveNext();
            }
            catch (Exception exception)
            {
                Check(false, "Test step runs without exception", exception.ToString());
                _steps.Clear();
                break;
            }
            if (!hasMore)
            {
                _steps.Pop();
                continue;
            }
            if (current.Current is IEnumerator nested)
            {
                _steps.Push(nested);
                continue;
            }
            _wait = current.Current as Func<bool>;
            return;
        }
        Finish();
    }

    // Kills during long waits level the hero up; outside level-up checks the popup is answered like a player would
    static void PickPopupIfAllowed()
    {
        LevelUpController level = LevelUpController.Instance;
        if (!_autoPick || level == null || !level.IsShowing)
        {
            _popupSeenTime = -1;
            return;
        }
        if (_popupSeenTime < 0) _popupSeenTime = EditorApplication.timeSinceStartup;
        if (EditorApplication.timeSinceStartup - _popupSeenTime < k_PickDelaySeconds) return;
        _popupSeenTime = -1;
        level.Choose(0);
    }

    static IEnumerator Steps()
    {
        yield return Real(1.5);
        UIStateMain ui = UIStateMain.Instance;
        Check(ui != null, "UIStateMain exists after the scene loads");
        if (ui == null) yield break;
        EventBus.Instance.Sub(EventKeys.k_HpUpdate, HpUpdated);
        EventBus.Instance.Sub(EventKeys.k_StarCountUpdate, StarsUpdated);
        BossRegistry.BossGateWarning += GateWarned;
        BossRegistry.BossSpawned += BossSpawned;

        // A. Start a run on Jungle through the map screen
        ui.SwitchState(UIState.Start01);
        yield return Real(0.3);
        Call(Find<Start01>(), "StartClicked");
        yield return Until(() => PlayerBuild.Active != null && MapRuntime.Active != null
            && LevelUpController.Instance != null && StarPowerController.Active != null, 5);
        Check(PlayerBuild.Active != null && MapRuntime.Active != null, "Run starts: player build and map exist");
        Check(LevelUpController.Instance != null && StarPowerController.Active != null,
            "Run starts: level-up and star power controllers are added");
        if (PlayerBuild.Active == null || LevelUpController.Instance == null) yield break;
        Check(ui.CurrentState == UIState.InGameHub && Time.timeScale == 1f, "Run starts in play with time running");
        Check(RunController.Instance != null && RunController.Instance.IsRunning, "RunController counts the run");
        // Plenty of HP so enemies cannot end the run before the death check (PLY-7 raises current HP too)
        PlayerStats.Active.AddFlat(StatType.MaxHp, 100000f);
        yield return Game(1f);

        yield return LevelUpChecks(ui);
        yield return SlotFullChecks();
        yield return PauseChecks(ui);
        yield return StarPowerChecks();
        // Weapons picked at random during the level-up checks would add their own hands, balloons and knockback to
        // the weapon checks below; switch them off and let their attacks in flight finish
        SetHeroSubWeapons(false);
        yield return Game(1.5f);
        yield return ErasingHandChecks();
        yield return StickerChecks();
        yield return WaterBalloonChecks();
        yield return DeathEventChecks();
        yield return WeaponRuleChecks();
        yield return ObstacleRuleChecks();
        yield return ContactDamageChecks();
        SetHeroSubWeapons(true);
        yield return SpawnChecks();
        yield return TechChecks();
        yield return BossPoolChecks();
        yield return BossChecks();
        yield return PhasingChecks();
        yield return DeathAndRetryChecks(ui);

        string detail = _errors.Count == 0 ? "" : string.Join(" | ", _errors.GetRange(0, Math.Min(5, _errors.Count)));
        Check(_errors.Count == 0, $"No errors or exceptions in the log ({_errors.Count})", detail);
    }

    // B. Several levels at once, early click, double click, queue closes (GDD LVL-1, LVL-2, LVL-6)
    static IEnumerator LevelUpChecks(UIStateMain ui)
    {
        _autoPick = false;
        LevelUpController level = LevelUpController.Instance;
        BuildState build = PlayerBuild.Active.Build;
        PlayerLevel.Instance.GainExp(500f);
        yield return null;
        Check(level.IsShowing && ui.CurrentState == UIState.LevelPopUp, "Level-up opens the popup");
        Check(Time.timeScale == 0f, "Level-up pauses gameplay");
        Check(level.Choices.Count >= 1 && level.Choices.Count <= 3, $"Popup shows 1-3 cards ({level.Choices.Count})");
        Check(!HasDuplicateCards(level.Choices), "No two cards share item and attribute");
        int queued = level.RemainingAfterCurrent + 1;
        Check(queued >= 2, $"EXP for several levels queues several popups ({queued})");

        int levelSum = LevelSum(build);
        level.Choose(0);
        Check(LevelSum(build) == levelSum, "A click inside the first 0.4 s is ignored");
        yield return Real(k_PickDelaySeconds);
        level.Choose(0);
        level.Choose(0);
        Check(LevelSum(build) == levelSum + 1, "A double click applies one choice");

        int guard = 30;
        while (level.IsShowing && guard-- > 0)
        {
            yield return Real(k_PickDelaySeconds);
            level.Choose(0);
        }
        Check(!level.IsShowing && ui.CurrentState == UIState.InGameHub && Time.timeScale == 1f,
            "Queue closes and gameplay resumes");
        Check(LevelSum(build) == levelSum + queued,
            $"Every queued level applied one upgrade ({LevelSum(build) - levelSum})");
        _autoPick = true;
    }

    // B2. Full slots offer only upgrades (GDD LVL-5, BLD-3)
    static IEnumerator SlotFullChecks()
    {
        _autoPick = false;
        PlayerBuild player = PlayerBuild.Active;
        foreach (WeaponDefinition weapon in WeaponCatalog.SubWeapons)
        {
            if (player.Build.IsSubWeaponSlotFull) break;
            player.TryAddSubWeapon(weapon);
        }
        foreach (TomeDefinition tome in TomeCatalog.All)
        {
            if (player.Build.IsTomeSlotFull) break;
            player.TryAddTome(tome);
        }
        Check(player.Build.IsSubWeaponSlotFull && player.Build.IsTomeSlotFull,
            "Sub weapon and tome slots fill to 3 / 3");
        GainOneLevel();
        yield return null;
        LevelUpController level = LevelUpController.Instance;
        bool onlyUpgrades = level.IsShowing;
        foreach (UpgradeChoice choice in level.Choices)
        {
            if (choice.IsNew) onlyUpgrades = false;
        }
        Check(onlyUpgrades, "With full slots the popup offers no new weapon or tome");
        yield return PickAll(level);
        _autoPick = true;
    }

    // C. Level-up while paused waits for Resume and then keeps gameplay paused; Settings Back returns to Pause
    static IEnumerator PauseChecks(UIStateMain ui)
    {
        _autoPick = false;
        Paused paused = Find<Paused>();
        LevelUpController level = LevelUpController.Instance;
        ui.SwitchState(UIState.Paused);
        Time.timeScale = 0f;
        GainOneLevel();
        yield return null;
        Check(!level.IsShowing, "Level-up while paused does not open the popup yet");
        Call(paused, "ResumedClicked");
        yield return Real(0.2);
        Check(level.IsShowing, "Popup opens after Resume");
        Check(Time.timeScale == 0f, "Gameplay stays paused under a popup opened by Resume",
            $"timeScale = {Time.timeScale}, state = {ui.CurrentState}");
        yield return PickAll(level);
        Check(ui.CurrentState == UIState.InGameHub && Time.timeScale == 1f, "Play resumes after the popup");

        ui.SwitchState(UIState.Paused);
        Time.timeScale = 0f;
        Call(paused, "SettingsClicked");
        Check(ui.CurrentState == UIState.Settings, "Pause opens Settings");
        Call(Find<Settings01>(), "BackClicked");
        Check(ui.CurrentState == UIState.Paused, "Settings Back returns to Pause");
        Call(paused, "ResumedClicked");
        yield return null;
        Check(ui.CurrentState == UIState.InGameHub && Time.timeScale == 1f, "Resume returns to play");
        _autoPick = true;
    }

    // E. Twenty stars trigger Star Power; a refill does not stack; it ends after the duration (GDD STP-1..5)
    static IEnumerator StarPowerChecks()
    {
        StarPowerController star = StarPowerController.Active;
        WeaponRuntime main = PlayerBuild.Active.Build.MainWeapon;
        int before = _lastStars.Collected;
        for (int i = 0; i < star.Threshold; i++)
        {
            EventBus.Instance.Notify(EventKeys.k_StarCollected);
        }
        Check(_lastStars.Collected == before + star.Threshold,
            $"Star count reaches +{star.Threshold} ({_lastStars.Collected})");
        Check(star.IsPowered && PlayerBuild.Active.IsPowered && main.IsPowered, "Threshold stars start Star Power");
        SwitchWeapon switcher = Find<SwitchWeapon>();
        Check(switcher != null && switcher._current == WeaponType.Pistol, "Star Power keeps the Water Gun (no Rifle)");

        yield return Game(2f);
        float poweredDamage = main.GetDisplayValue(StatType.Damage);
        star.Activate();
        Check(star.IsPowered && Mathf.Abs(star.RemainingSeconds - star.DurationSeconds) < 0.1f,
            "Activating while powered refills the timer");
        Check(Mathf.Approximately(main.GetDisplayValue(StatType.Damage), poweredDamage),
            "A refill does not stack the boost");
        yield return Game(star.DurationSeconds + 0.5f);
        Check(!star.IsPowered && !main.IsPowered, "Star Power ends after its duration");
    }

    // E2. W05 Erasing Hand: data, sticker links, powered values, unique targets, hands on targets (GDD R14)
    static IEnumerator ErasingHandChecks()
    {
        WeaponDefinition definition = WeaponCatalog.FindSub(WeaponKind.ErasingHand);
        HashSet<StatType> upgrades = new();
        foreach (UpgradeAttribute upgrade in definition.Upgrades) upgrades.Add(upgrade.Stat);
        StatType[] expectedUpgrades =
        {
            StatType.Damage, StatType.AttackSpeed, StatType.ProjectileCount, StatType.TargetRange,
        };
        Check(upgrades.SetEquals(expectedUpgrades),
            "W05 upgrades are Damage, Attack Speed, Projectile Count, Targeting Range");
        Check(definition.IsCompatible(StatType.Damage) && definition.IsCompatible(StatType.AttackSpeed)
            && definition.IsCompatible(StatType.ProjectileCount) && definition.IsCompatible(StatType.Area)
            && !definition.IsCompatible(StatType.Knockback) && !definition.IsCompatible(StatType.ProjectileSpeed),
            "W05 takes stickers T01, T02, T03, T05 but not T04, T06");

        WeaponRuntime bare = new(definition, null);
        Check(bare.GetProjectileCount() == 1 && Mathf.Approximately(bare.Get(StatType.Damage), 25f)
            && Mathf.Approximately(bare.Get(StatType.TargetRange), 4f) && Mathf.Approximately(bare.GetInterval(), 2f),
            "W05 base values: 1 hand, 25 damage, 4 range, 2 s");
        bare.SetPowered(true);
        Check(bare.GetProjectileCount() == 3 && Mathf.Approximately(bare.Get(StatType.Damage), 37.5f),
            $"Super Erasing Hand: +2 hands, damage x1.5 ({bare.GetProjectileCount()}, {bare.Get(StatType.Damage)})");

        PlayerStats stats = PlayerStats.Active;
        WeaponRuntime withTomes = new(definition, stats);
        float rangeBefore = withTomes.Get(StatType.TargetRange);
        stats.AddPercent(StatType.Area, 0.5f);
        float rangeAfter = withTomes.Get(StatType.TargetRange);
        stats.AddPercent(StatType.Area, -0.5f);
        Check(rangeAfter > rangeBefore + 0.01f,
            $"The Area sticker raises W05 Targeting Range ({rangeBefore} -> {rangeAfter})");

        Transform hero = PlayerBuild.Active.transform;
        yield return Until(() => ActiveEnemies().Count >= 2, 15);
        List<EnemyController> held = ActiveEnemies().GetRange(0, Math.Min(2, ActiveEnemies().Count));
        foreach (EnemyController enemy in held)
        {
            if (enemy.TryGetComponent(out DamageReceiverControl health)) SetField(health, "_currentHeal", 1e9f);
        }
        WeaponRuntime runtime = new(definition, null);
        runtime.ApplyUpgrade(new UpgradeAttribute(StatType.ProjectileCount, 1f, false));
        runtime.ApplyUpgrade(new UpgradeAttribute(StatType.ProjectileCount, 1f, false));
        GameObject holder = new("SmokeErasingHand");
        ErasingHandWeapon weapon = holder.AddComponent<ErasingHandWeapon>();
        for (int i = 0; i < held.Count; i++)
        {
            held[i].transform.position = hero.position + new Vector3(1.2f * (i + 1), 0.5f, 0f);
        }
        weapon.Init(runtime, hero);
        yield return null;
        List<DamageReceiverControl> inRange = new();
        EnemyRegistry.CollectInRange(hero.position, runtime.Get(StatType.TargetRange), inRange);
        List<ErasingHand> hands = new();
        foreach (ErasingHand hand in UnityEngine.Object.FindObjectsByType<ErasingHand>(FindObjectsSortMode.None))
        {
            if (hand.isActiveAndEnabled) hands.Add(hand);
        }
        HashSet<DamageReceiverControl> targets = new();
        bool onTarget = true;
        foreach (ErasingHand hand in hands)
        {
            DamageReceiverControl target = GetField<DamageReceiverControl>(hand, "_target");
            if (target != null) targets.Add(target);
            if (target == null || Vector2.Distance(hand.transform.position, target.transform.position) > 0.05f)
            {
                onTarget = false;
            }
        }
        int expected = Mathf.Min(3, inRange.Count);
        Check(hands.Count == expected, $"W05 sends min(hands, targets in range) hands ({hands.Count} / {expected})");
        Check(targets.Count == hands.Count, $"W05 hands pick different targets ({targets.Count} targets)");
        Check(onTarget, "W05 hands sit on their targets");
        yield return Game(definition.ImpactDelay + 0.15f);
        int stillActive = 0;
        foreach (ErasingHand hand in hands)
        {
            if (hand.isActiveAndEnabled) stillActive++;
        }
        Check(stillActive == 0, $"W05 hands disappear after impact ({stillActive} left)");
        UnityEngine.Object.Destroy(holder);
    }

    // E3. Sticker x Weapon baseline, stat aliases applied once, Powered directions (GDD TOM-6, WS01–WS05)
    static IEnumerator StickerChecks()
    {
        StatType[] stickers =
        {
            StatType.Damage, StatType.AttackSpeed, StatType.ProjectileCount, StatType.Knockback, StatType.Area,
            StatType.ProjectileSpeed,
        };
        (WeaponDefinition weapon, string row)[] matrix =
        {
            (WeaponCatalog.Main, "YYYYNY"),
            (WeaponCatalog.FindSub(WeaponKind.Boomerang), "YYYYNY"),
            (WeaponCatalog.FindSub(WeaponKind.Fireball), "YYYYYY"),
            (WeaponCatalog.FindSub(WeaponKind.MagicAura), "YYNYYN"),
            (WeaponCatalog.FindSub(WeaponKind.Lightning), "YYYNYN"),
            (WeaponCatalog.FindSub(WeaponKind.ErasingHand), "YYYNYN"),
            (WeaponCatalog.FindSub(WeaponKind.WaterBalloon), "YYYYYY"),
        };
        foreach ((WeaponDefinition weapon, string row) in matrix)
        {
            string actual = "";
            foreach (StatType sticker in stickers) actual += weapon.IsCompatible(sticker) ? "Y" : "N";
            Check(actual == row, $"{weapon.Id} sticker row {actual} matches baseline {row}");
        }

        PlayerStats stats = PlayerStats.Active;
        WeaponDefinition aura = WeaponCatalog.FindSub(WeaponKind.MagicAura);
        WeaponRuntime auraRuntime = new(aura, stats);
        float tickBefore = auraRuntime.GetInterval();
        // Stickers picked earlier in the run are already in the player stats
        float expectedTick = StatFormula.AttackInterval(aura.BaseInterval,
            stats.Modifiers.GetPercent(StatType.AttackSpeed) + 0.5f);
        stats.AddPercent(StatType.AttackSpeed, 0.5f);
        float tickAfter = auraRuntime.GetInterval();
        stats.AddPercent(StatType.AttackSpeed, -0.5f);
        Check(Mathf.Approximately(tickAfter, expectedTick),
            $"Attack Speed sticker raises W03 Tick Rate once ({tickBefore} -> {tickAfter})");

        WeaponDefinition chain = WeaponCatalog.FindSub(WeaponKind.Lightning);
        WeaponRuntime chainRuntime = new(chain, stats);
        float rangeBefore = chainRuntime.Get(StatType.ChainRange);
        int countBefore = chainRuntime.GetCount(StatType.ChainCount);
        float knockbackBefore = chainRuntime.Get(StatType.Knockback);
        stats.AddPercent(StatType.Area, 0.5f);
        stats.AddFlat(StatType.ProjectileCount, 1f);
        stats.AddFlat(StatType.Knockback, 1f);
        float rangeAfter = chainRuntime.Get(StatType.ChainRange);
        int countAfter = chainRuntime.GetCount(StatType.ChainCount);
        float knockbackAfter = chainRuntime.Get(StatType.Knockback);
        stats.AddPercent(StatType.Area, -0.5f);
        stats.AddFlat(StatType.ProjectileCount, -1f);
        stats.AddFlat(StatType.Knockback, -1f);
        Check(Mathf.Approximately(rangeAfter - rangeBefore, chain.GetBase(StatType.ChainRange) * 0.5f),
            $"Area sticker raises W04 Chain Range once ({rangeBefore} -> {rangeAfter})");
        Check(countAfter == countBefore + 1, $"Projectile Count sticker adds one chain target ({countBefore} -> {countAfter})");
        Check(Mathf.Approximately(knockbackAfter, knockbackBefore), "Knockback sticker does not affect W04 (P63)");

        foreach ((WeaponDefinition weapon, string _) in matrix)
        {
            bool hasDamage = false;
            foreach (UpgradeAttribute modifier in weapon.PoweredModifiers)
            {
                hasDamage |= modifier.Stat == StatType.Damage;
            }
            Check(hasDamage && weapon.PoweredModifiers.Length == 2,
                $"{weapon.Id} Powered is Damage plus one stat (WS05)");
        }
        yield break;
    }

    // E4. W06 Water Balloon: data, densest landing, separate clusters or stacking, fixed landing, burst (GDD P48, WS08)
    static IEnumerator WaterBalloonChecks()
    {
        WeaponDefinition definition = WeaponCatalog.FindSub(WeaponKind.WaterBalloon);
        HashSet<StatType> upgrades = new();
        foreach (UpgradeAttribute upgrade in definition.Upgrades) upgrades.Add(upgrade.Stat);
        StatType[] expectedUpgrades =
        {
            StatType.Damage, StatType.AttackSpeed, StatType.ProjectileCount, StatType.Knockback, StatType.Area,
            StatType.ProjectileSpeed,
        };
        Check(upgrades.SetEquals(expectedUpgrades), "W06 upgrades are the six P48 attributes");
        WeaponRuntime runtime = new(definition, null);
        Check(Mathf.Approximately(runtime.Get(StatType.Damage), 30f) && Mathf.Approximately(runtime.GetInterval(), 3f)
            && Mathf.Approximately(runtime.Get(StatType.Area), 1.5f) && Mathf.Approximately(definition.TargetRange, 5f)
            && runtime.GetProjectileCount() == 1, "W06 base values: 30 damage, 3 s, radius 1.5, range 5, 1 balloon");
        runtime.SetPowered(true);
        Check(Mathf.Approximately(runtime.Get(StatType.Damage), 45f) && Mathf.Approximately(runtime.Get(StatType.Area), 2.25f),
            "Giant Balloon: damage and radius x1.5");
        runtime.SetPowered(false);
        runtime.ApplyUpgrade(new UpgradeAttribute(StatType.ProjectileCount, 1f, false));

        Transform hero = PlayerBuild.Active.transform;
        yield return Until(() => ActiveEnemies().Count >= 3, 15);
        List<EnemyController> held = ActiveEnemies().GetRange(0, Math.Min(3, ActiveEnemies().Count));
        Vector3[] offsets = { new(2.5f, 0f, 0f), new(2.8f, 0.2f, 0f), new(-2.5f, 0f, 0f) };
        for (int i = 0; i < held.Count; i++)
        {
            if (held[i].TryGetComponent(out DamageReceiverControl health)) SetField(health, "_currentHeal", 1e5f);
            held[i].transform.position = hero.position + offsets[i];
        }

        // Freeze the world so the scoring below sees the same positions the weapon saw
        float timeScale = Time.timeScale;
        Time.timeScale = 0f;
        GameObject holder = new("SmokeWaterBalloon");
        // A separate owner at the hero's position, so balloons of a Water Balloon the hero picked are not counted
        holder.transform.position = hero.position;
        WaterBalloonWeapon weapon = holder.AddComponent<WaterBalloonWeapon>();
        weapon.Init(runtime, holder.transform);
        yield return null;
        List<WaterBalloon> balloons = new();
        foreach (WaterBalloon balloon in UnityEngine.Object.FindObjectsByType<WaterBalloon>(FindObjectsSortMode.None))
        {
            if (balloon.isActiveAndEnabled && GetField<Transform>(balloon, "_owner") == holder.transform)
            {
                balloons.Add(balloon);
            }
        }
        float radius = runtime.Get(StatType.Area);
        List<DamageReceiverControl> nearby = new();
        EnemyRegistry.CollectInRange(hero.position, definition.TargetRange + radius, nearby);
        int CountAt(Vector2 point)
        {
            int count = 0;
            foreach (DamageReceiverControl enemy in nearby)
            {
                if (((Vector2)enemy.transform.position - point).sqrMagnitude <= radius * radius) count++;
            }
            return count;
        }
        int densest = 0;
        foreach (DamageReceiverControl enemy in nearby)
        {
            if (Vector2.Distance(enemy.transform.position, hero.position) <= definition.TargetRange)
            {
                densest = Math.Max(densest, CountAt(enemy.transform.position));
            }
        }
        Check(balloons.Count == 2, $"W06 throws Projectile Count balloons ({balloons.Count})");
        if (balloons.Count == 2)
        {
            Vector2 first = GetField<Vector2>(balloons[0], "_landing");
            Vector2 second = GetField<Vector2>(balloons[1], "_landing");
            Check(Math.Max(CountAt(first), CountAt(second)) == densest,
                $"W06 lands on the densest cluster ({Math.Max(CountAt(first), CountAt(second))} / {densest})");
            float apart = Vector2.Distance(first, second);
            Check(apart >= 2f * radius - 0.01f || apart < 0.01f,
                $"W06 balloons take separate clusters or stack on one ({apart:0.00})");
        }
        Time.timeScale = timeScale;

        Vector2 landing = balloons.Count > 0 ? GetField<Vector2>(balloons[0], "_landing") : Vector2.zero;
        Vector3 heroStart = holder.transform.position;
        holder.transform.position += new Vector3(1f, 1f, 0f);
        yield return Game(0.2f);
        Check(balloons.Count > 0 && GetField<Vector2>(balloons[0], "_landing") == landing,
            "W06 landing stays fixed when the Hero moves");
        holder.transform.position = heroStart;
        yield return Game(1f);
        int flying = 0;
        foreach (WaterBalloon balloon in balloons)
        {
            if (balloon.isActiveAndEnabled) flying++;
        }
        Check(flying == 0, $"W06 balloons burst on landing ({flying} still flying)");
        UnityEngine.Object.Destroy(holder);
    }

    // E5. k_EnemyDied carries the killing weapon and its death style; one event per death (GDD R11, P60 pending)
    static IEnumerator DeathEventChecks()
    {
        List<EnemyDeathInfo> deaths = new();
        void OnDied(object[] data) => deaths.Add((EnemyDeathInfo)data[0]);
        EventBus.Instance.Sub(EventKeys.k_EnemyDied, OnDied);
        try
        {
            WeaponDefinition hand = WeaponCatalog.FindSub(WeaponKind.ErasingHand);
            WeaponDefinition eraser = WeaponCatalog.FindSub(WeaponKind.Fireball);
            WeaponDefinition chain = WeaponCatalog.FindSub(WeaponKind.Lightning);
            Check(hand.DeathStyle == EnemyDeathStyle.EraseAway && eraser.DeathStyle == EnemyDeathStyle.EraseAway
                && chain.DeathStyle == EnemyDeathStyle.MeltDown && WeaponCatalog.Main.DeathStyle == EnemyDeathStyle.MeltDown,
                "Only W02 and W05 use Erase Away");

            (WeaponDefinition weapon, string id, EnemyDeathStyle style)[] cases =
            {
                (hand, "W05", EnemyDeathStyle.EraseAway),
                (chain, "W04", EnemyDeathStyle.MeltDown),
                (null, "", EnemyDeathStyle.MeltDown),
            };
            foreach ((WeaponDefinition weapon, string id, EnemyDeathStyle style) in cases)
            {
                yield return Until(() => ActiveEnemies().Count >= 1, 15);
                DamageReceiverControl enemy = ActiveEnemies()[0].GetComponent<DamageReceiverControl>();
                SetField(enemy, "_currentHeal", 1f);
                deaths.Clear();
                if (weapon != null)
                {
                    WeaponHit.Deal(enemy, 5f, enemy.transform.position, 0f, weapon);
                }
                else
                {
                    enemy.takeDamage(5f);
                }
                Check(deaths.Count == 1 && deaths[0].SourceId == id && deaths[0].Style == style && !deaths[0].IsBoss,
                    $"Death by '{id}' sends one k_EnemyDied with {style} ({deaths.Count})");
            }

            // Two hits in one frame: the first processed one kills and is credited, the second is ignored
            yield return Until(() => ActiveEnemies().Count >= 1, 15);
            DamageReceiverControl target = ActiveEnemies()[0].GetComponent<DamageReceiverControl>();
            SetField(target, "_currentHeal", 1f);
            deaths.Clear();
            WeaponHit.Deal(target, 5f, target.transform.position, 0f, chain);
            WeaponHit.Deal(target, 5f, target.transform.position, 0f, hand);
            Check(deaths.Count == 1 && deaths[0].SourceId == "W04",
                $"Same-frame hits: one death credited to the first hit ({deaths.Count})");
        }
        finally
        {
            EventBus.Instance.Unsub(EventKeys.k_EnemyDied, OnDied);
        }
    }

    // E6. Weapon Final Rules: W01 / W02 focus the nearest enemy (WR04), W03 knockback cooldown (WR03),
    // Projectile Count sums whole numbers (WR08)
    static IEnumerator WeaponRuleChecks()
    {
        Transform hero = PlayerBuild.Active.transform;
        yield return Until(() => ActiveEnemies().Count >= 3, 15);
        List<EnemyController> held = ActiveEnemies().GetRange(0, 3);
        Vector3[] offsets = { new(1.5f, 0f, 0f), new(0f, 2.5f, 0f), new(-3f, -1f, 0f) };
        for (int i = 0; i < held.Count; i++)
        {
            if (held[i].TryGetComponent(out DamageReceiverControl health)) SetField(health, "_currentHeal", 1e5f);
            held[i].transform.position = hero.position + offsets[i];
        }

        float timeScale = Time.timeScale;
        Time.timeScale = 0f;
        foreach (WeaponKind kind in new[] { WeaponKind.Boomerang, WeaponKind.Fireball })
        {
            WeaponDefinition definition = WeaponCatalog.FindSub(kind);
            WeaponRuntime runtime = new(definition, null);
            runtime.ApplyUpgrade(new UpgradeAttribute(StatType.ProjectileCount, 1f, false));
            runtime.ApplyUpgrade(new UpgradeAttribute(StatType.ProjectileCount, 1f, false));
            GameObject holder = new("SmokeFocus" + kind);
            holder.transform.position = hero.position;
            SubWeaponBehaviour weapon = kind == WeaponKind.Boomerang
                ? holder.AddComponent<BoomerangWeapon>()
                : holder.AddComponent<FireballWeapon>();
            weapon.Init(runtime, holder.transform);
            yield return null;
            DamageReceiverControl nearest = EnemyRegistry.FindNearest(hero.position, definition.TargetRange);
            Vector2 expected = ((Vector2)(nearest.transform.position - hero.position)).normalized;
            int launched = 0;
            bool focused = true;
            foreach (Component projectile in ActiveProjectiles(kind))
            {
                if (GetField<Transform>(projectile, "_owner") != holder.transform) continue;
                launched++;
                if (Vector2.Distance(GetField<Vector2>(projectile, "_direction"), expected) > 0.01f) focused = false;
            }
            Check(launched == 3 && focused,
                $"{definition.Id} sends all {launched} projectiles at the nearest enemy (WR04)");
            UnityEngine.Object.Destroy(holder);
        }
        Time.timeScale = timeScale;

        WeaponDefinition zone = WeaponCatalog.FindSub(WeaponKind.MagicAura);
        WeaponRuntime zoneRuntime = new(zone, PlayerStats.Active);
        GameObject zoneHolder = new("SmokeZoneKnockback");
        MagicAuraWeapon aura = zoneHolder.AddComponent<MagicAuraWeapon>();
        aura.Init(zoneRuntime, hero);
        DamageReceiverControl pushed = held[0].GetComponent<DamageReceiverControl>();
        MethodInfo knockBack = typeof(MagicAuraWeapon).GetMethod("KnockBack", k_AnyInstance);
        Dictionary<DamageReceiverControl, float> readyAt =
            GetField<Dictionary<DamageReceiverControl, float>>(aura, "_knockbackReadyAt");
        List<DamageReceiverControl> hits = GetField<List<DamageReceiverControl>>(aura, "_hits");
        hits.Clear();
        hits.Add(pushed);
        knockBack.Invoke(aura, new object[] { (Vector2)hero.position, 1f });
        float first = readyAt.TryGetValue(pushed, out float value) ? value : -1f;
        knockBack.Invoke(aura, new object[] { (Vector2)hero.position, 1f });
        bool held05 = readyAt.TryGetValue(pushed, out value) && Mathf.Approximately(value, first);
        Check(first > 0f && held05 && Mathf.Approximately(first - Time.time, 0.5f),
            "W03 knockback waits 0.5 s per enemy between pushes (WR03)");
        yield return Game(0.6f);
        hits.Clear();
        hits.Add(pushed);
        knockBack.Invoke(aura, new object[] { (Vector2)hero.position, 1f });
        Check(readyAt.TryGetValue(pushed, out value) && value > first + 0.5f, "W03 knockback is ready again after 0.5 s");
        float intervalBefore = zoneRuntime.GetInterval();
        PlayerStats.Active.AddPercent(StatType.AttackSpeed, 1f);
        bool cooldownFixed = zoneRuntime.GetInterval() < intervalBefore && Mathf.Approximately(zone.KnockbackCooldown, 0.5f);
        PlayerStats.Active.AddPercent(StatType.AttackSpeed, -1f);
        Check(cooldownFixed, "Attack Speed shortens W03 ticks but not its knockback cooldown");
        UnityEngine.Object.Destroy(zoneHolder);

        WeaponRuntime counted = new(WeaponCatalog.FindSub(WeaponKind.Boomerang), PlayerStats.Active);
        int countBefore = counted.GetProjectileCount();
        counted.ApplyUpgrade(new UpgradeAttribute(StatType.ProjectileCount, 1f, false));
        PlayerStats.Active.AddFlat(StatType.ProjectileCount, 1f);
        counted.SetPowered(true);
        int countAfter = counted.GetProjectileCount();
        PlayerStats.Active.AddFlat(StatType.ProjectileCount, -1f);
        Check(countAfter == countBefore + 3,
            $"Projectile Count adds base + upgrade + sticker + Powered as whole numbers ({countBefore} -> {countAfter})");
    }

    static void SetHeroSubWeapons(bool isEnabled)
    {
        if (PlayerBuild.Active == null) return;
        foreach (SubWeaponBehaviour weapon in PlayerBuild.Active.GetComponentsInChildren<SubWeaponBehaviour>(true))
        {
            weapon.enabled = isEnabled;
        }
    }

    // E7. Obstacles (GDD WPN-8, R18): W01 bounces back from a wall on the way out; W04 does not see through a wall
    // thicker than its limit but does through a thin one
    static IEnumerator ObstacleRuleChecks()
    {
        Transform hero = PlayerBuild.Active.transform;
        Vector2 origin = hero.position;

        // Owner far to the left and a second wall on the way back: bounce off the first, end at the second
        GameObject wall = CreateTestWall(origin + new Vector2(1.5f, 0f), new Vector2(0.5f, 3f));
        GameObject backWall = CreateTestWall(origin + new Vector2(-1.5f, 0f), new Vector2(0.3f, 3f));
        GameObject owner = new("SmokeBoomerangOwner");
        owner.transform.position = origin + new Vector2(-6f, 0f);
        BoomerangProjectile prefab = CombatPrefabLibrary.Instance.Boomerang;
        GameObject boomerang = ObjectPooling.Instant.GetObjects(prefab.gameObject);
        boomerang.transform.position = origin;
        WeaponDefinition boomerangDefinition = WeaponCatalog.FindSub(WeaponKind.Boomerang);
        BoomerangProjectile projectile = boomerang.GetComponent<BoomerangProjectile>();
        projectile.Setup(boomerangDefinition, owner.transform, Vector2.right, 0f, 8f, 10f, 0f);
        boomerang.SetActive(true);
        yield return Game(0.25f);
        bool returning = GetField<bool>(projectile, "_isReturning");
        float distanceLeft = GetField<float>(projectile, "_distanceLeft");
        Check(returning && boomerang.activeSelf && distanceLeft > 5f,
            $"W01 bounces back from a wall on the way out (returning {returning}, {distanceLeft:0.0} of 10 left)");
        yield return Game(0.6f);
        float endX = boomerang.transform.position.x - origin.x;
        Check(!boomerang.activeSelf && endX > -2.5f,
            $"W01 ends at a wall on the way back instead of reaching the owner (stopped at x {endX:0.0})");
        boomerang.SetActive(false);
        UnityEngine.Object.Destroy(owner);
        UnityEngine.Object.Destroy(wall);
        UnityEngine.Object.Destroy(backWall);
        yield return null;

        // Measure against the map's own obstacles first so the test wall is isolated
        Vector2 far = origin + new Vector2(5f, 0f);
        Physics2D.SyncTransforms();
        float baseline = ObstacleSight.ThicknessBetween(origin, far);
        GameObject thick = CreateTestWall(origin + new Vector2(2.5f, 0f), new Vector2(2f, 4f));
        float thickWall = ObstacleSight.ThicknessBetween(origin, far) - baseline;
        UnityEngine.Object.Destroy(thick);
        yield return null;
        GameObject thin = CreateTestWall(origin + new Vector2(2.5f, 0f), new Vector2(0.5f, 4f));
        float thinWall = ObstacleSight.ThicknessBetween(origin, far) - baseline;
        Check(Mathf.Abs(thickWall - 2f) < 0.05f && Mathf.Abs(thinWall - 0.5f) < 0.05f,
            $"Wall thickness along a line is measured ({thickWall:0.00}, {thinWall:0.00})");
        UnityEngine.Object.Destroy(thin);
        yield return null;

        WeaponDefinition chain = WeaponCatalog.FindSub(WeaponKind.Lightning);
        yield return Until(() => ActiveEnemies().Count >= 1, 15);
        DamageReceiverControl hidden = ActiveEnemies()[0].GetComponent<DamageReceiverControl>();
        SetField(hidden, "_currentHeal", 1e5f);
        hidden.transform.position = far;
        GameObject blocker = CreateTestWall(origin + new Vector2(2.5f, 0f), new Vector2(2f, 4f));
        GameObject holder = new("SmokeChainSight");
        LightningWeapon weapon = holder.AddComponent<LightningWeapon>();
        weapon.Init(new WeaponRuntime(chain, null), holder.transform);
        weapon.enabled = false;
        MethodInfo find = typeof(LightningWeapon).GetMethod("FindNearestInSight", k_AnyInstance);
        bool hiddenPicked = false;
        bool seenWhenOpen = false;
        Physics2D.SyncTransforms();
        foreach (DamageReceiverControl enemy in CollectEnemiesInRange(origin, chain.TargetRange))
        {
            if (enemy == hidden) continue;
            // Others closer than the hidden one would hide the result; push them out of range
            if (Vector2.Distance(enemy.transform.position, origin) <= 5.5f)
            {
                enemy.transform.position = origin + new Vector2(0f, -30f);
            }
        }
        Physics2D.SyncTransforms();
        hiddenPicked = (DamageReceiverControl)find.Invoke(weapon, new object[] { origin, 5.5f }) == hidden;
        UnityEngine.Object.Destroy(blocker);
        yield return null;
        Physics2D.SyncTransforms();
        seenWhenOpen = (DamageReceiverControl)find.Invoke(weapon, new object[] { origin, 5.5f }) == hidden;
        Check(Mathf.Approximately(chain.MaxWallThickness, 1f) && !hiddenPicked && seenWhenOpen,
            $"W04 skips a target behind a thick wall and sees it without the wall ({hiddenPicked}, {seenWhenOpen})");
        UnityEngine.Object.Destroy(holder);
    }

    static List<DamageReceiverControl> CollectEnemiesInRange(Vector2 origin, float range)
    {
        List<DamageReceiverControl> result = new();
        EnemyRegistry.CollectInRange(origin, range, result);
        return result;
    }

    static GameObject CreateTestWall(Vector2 center, Vector2 size)
    {
        GameObject wall = new("SmokeWall");
        wall.transform.position = center;
        wall.AddComponent<BoxCollider2D>().size = size;
        wall.AddComponent<Obstacle>();
        Physics2D.SyncTransforms();
        return wall;
    }

    static HashSet<Component> ActiveProjectiles(WeaponKind kind)
    {
        HashSet<Component> result = new();
        Component[] found = kind == WeaponKind.Boomerang
            ? UnityEngine.Object.FindObjectsByType<BoomerangProjectile>(FindObjectsSortMode.None)
            : UnityEngine.Object.FindObjectsByType<FireballProjectile>(FindObjectsSortMode.None);
        foreach (Component projectile in found)
        {
            if (projectile.gameObject.activeInHierarchy) result.Add(projectile);
        }
        return result;
    }

    // D. An enemy held on the hero hits on a rhythm, not only once (GDD CMB-2)
    static IEnumerator ContactDamageChecks()
    {
        yield return Until(() => FindEnemy(false) != null, 15);
        EnemyController enemy = FindEnemy(false);
        Check(enemy != null, "An enemy is available for the contact damage check");
        if (enemy == null) yield break;
        Transform hero = PlayerBuild.Active.transform;
        // The hero's weapons would kill the held enemy before the rhythm shows; keep it alive for the check
        if (enemy.TryGetComponent(out DamageReceiverControl health)) SetField(health, "_currentHeal", 1e9f);
        // Knockback from weapons picked at level up would push the held enemy out of range between frames
        if (!enemy.TryGetComponent(out KnockbackReceiver knockback))
        {
            knockback = enemy.gameObject.AddComponent<KnockbackReceiver>();
        }
        float resistance = GetField<float>(knockback, "_resistance");
        SetField(knockback, "_resistance", 1f);
        int drops = _hpDrops;
        float end = Time.time + 3f;
        while (Time.time < end && enemy != null && enemy.isActiveAndEnabled)
        {
            enemy.transform.position = hero.position + new Vector3(0.3f, 0f, 0f);
            yield return null;
        }
        Check(_hpDrops - drops >= 2,
            $"Contact damage repeats while the enemy stays in range ({_hpDrops - drops} hits in 3 s)",
            $"enemy active {enemy != null && enemy.isActiveAndEnabled}, timeScale {Time.timeScale}, " +
            $"hero hp {PlayerBuild.Active.GetComponent<DamageReceiverControl>().Hp}");
        if (knockback != null) SetField(knockback, "_resistance", resistance);
    }

    // F. Hero at the river edge: in-view spawns must be emerging, the hero cannot enter the river (GDD SPW-5, SPW-6)
    static IEnumerator SpawnChecks()
    {
        MapRuntime map = MapRuntime.Active;
        Transform hero = PlayerBuild.Active.transform;
        hero.position = new Vector3(map.Bounds.min.x + 0.5f, map.Bounds.center.y, hero.position.z);
        yield return Game(0.2f);
        Check(hero.position.x >= map.Bounds.min.x + map.RiverWidth - 0.05f, "Hero cannot stand in the Ink River",
            $"x = {hero.position.x}, land starts at {map.Bounds.min.x + map.RiverWidth}");

        SnapshotActiveEnemies();
        SpawnerStats stats = Find<SpawnerStats>();
        int spawned = 0;
        int emerging = 0;
        int poppedInView = 0;
        bool overCap = false;
        EnemyController emergingEnemy = null;
        float end = Time.time + 12f;
        while (Time.time < end)
        {
            Rect view = CameraRect();
            foreach (EnemyController enemy in NewEnemies())
            {
                spawned++;
                bool inView = view.Contains(enemy.transform.position);
                if (enemy.IsEmerging)
                {
                    emerging++;
                    if (emergingEnemy == null) emergingEnemy = enemy;
                }
                else if (inView && enemy.GetComponent<BossDamageReceiver>() == null)
                {
                    poppedInView++;
                }
            }
            if (stats.EnemyCount > stats.MaxEnemy) overCap = true;
            yield return null;
        }
        Check(spawned > 0, $"Enemies keep spawning ({spawned} in 12 s)");
        Check(emerging > 0, $"River spawns appear while the hero is at the edge ({emerging})");
        Check(poppedInView == 0, $"No enemy appears inside the view without emerging ({poppedInView})");
        Check(!overCap, "Enemy count never exceeds the cap");
        if (emergingEnemy != null)
        {
            yield return Game(0.6f);
            Check(emergingEnemy == null || !emergingEnemy.IsEmerging, "Emerging ends after about 0.5 s");
        }
        hero.position = map.Bounds.center;
    }

    // F1. Known tech issues (TDD section 8): HP bar bound per enemy, one-shot audio without a coroutine, configs
    // loaded from their Resources asset
    static IEnumerator TechChecks()
    {
        Check(AssetDatabase.GetAssetPath(SpawnConfig.Default) == "Assets/Resources/Config/SpawnConfig.asset"
            && AssetDatabase.GetAssetPath(ProgressionConfig.Default) == "Assets/Resources/Config/ProgressionConfig.asset",
            "SpawnConfig and ProgressionConfig defaults come from their Resources assets");

        yield return Until(() => ActiveEnemies().Count >= 1, 15);
        DamageReceiverControl enemy = ActiveEnemies()[0].GetComponent<DamageReceiverControl>();
        // Private field of the base class: look it up there, not on the concrete receiver type
        HpBar bar = (HpBar)typeof(DamageReceiverControl).GetField("_hpBar", k_AnyInstance).GetValue(enemy);
        SetField(enemy, "_currentHeal", enemy.MaxHp);
        enemy.takeDamage(enemy.MaxHp * 0.5f);
        float fill = bar != null ? GetField<UnityEngine.UI.Image>(bar, "_fill").fillAmount : -1f;
        Check(bar != null && Mathf.Abs(fill - enemy.Hp / enemy.MaxHp) < 0.01f,
            $"A hit updates the enemy's own HP bar directly ({fill:0.00})");

        AudioSource sound = AudioManager.Instance.GetSound("ZombieDealDamage");
        List<AudioSource> playing = GetField<List<AudioSource>>(AudioManager.Instance, "_playing");
        Check(playing.Contains(sound), "A one-shot sound is tracked without a coroutine");
        yield return Until(() => !sound.gameObject.activeSelf, 5);
        Check(!sound.gameObject.activeSelf && !playing.Contains(sound), "The sound returns to the pool when it ends");
    }

    // F0. Boss Pool per map (GDD BOS-1, BOS-4): three Boss IDs each; a catalog boss with no prefab yet falls back to
    // the prototype boss (P30 provisional)
    static IEnumerator BossPoolChecks()
    {
        (string map, string ids)[] pools =
        {
            ("jungle", "B01,B02,B03"), ("desert", "B04,B05,B06"), ("dungeon", "B07,B08,B09"),
        };
        foreach ((string map, string ids) in pools)
        {
            string actual = string.Join(",", BossCatalog.GetPool(map));
            Check(actual == ids, $"{map} Boss Pool is {actual} (expected {ids})");
        }
        Check(BossCatalog.GetPool("unknown").Count == 0, "An unknown map has an empty Boss Pool");

        EnemySpawner spawner = Find<EnemySpawner>();
        Check(spawner != null, "EnemySpawner exists for the Boss Pool check");
        if (spawner == null) yield break;
        bool allPrototype = true;
        foreach (string map in new[] { "jungle", "desert", "unknown" })
        {
            for (int i = 0; i < 10; i++)
            {
                GameObject prefab = spawner.PickBossPrefab(map);
                if (prefab == null || EnemySpawner.GetBossId(prefab) != BossCatalog.k_PrototypeBossId) allPrototype = false;
            }
        }
        Check(allPrototype && spawner.FindBossPrefab("B01") == null,
            "Catalog bosses without a prefab fall back to the prototype boss");
    }

    // G. Boss wave: warning first, boss after the warning time, emerging then active (GDD SPW-3, SPW-7)
    static IEnumerator BossChecks()
    {
        SpawnerStats stats = Find<SpawnerStats>();
        SpawnerControl control = Find<SpawnerControl>();
        int warnings = _gateWarnings;
        float bossSpawnBefore = _lastBossSpawnTime;
        stats.CurrentWave = stats.Config.BossWaveInterval;
        control.OnWaveChanged();
        yield return Until(() => _gateWarnings > warnings, 10);
        Check(_gateWarnings > warnings, "Boss wave raises a Boss Gate warning");
        if (_gateWarnings == warnings) yield break;
        Check(Mathf.Approximately(_lastBossSpawnTime, bossSpawnBefore), "No boss object exists during the warning");
        yield return Until(() => _lastBossSpawnTime > _lastWarningTime, 10);
        float delay = _lastBossSpawnTime - _lastWarningTime;
        float expected = stats.Config.BossWarningSeconds;
        Check(delay >= expected - 0.1f && delay <= expected + 0.5f, $"Boss appears after the warning ({delay:0.00} s)");
        EnemyController boss = BossRegistry.Active.Count > 0
            ? BossRegistry.Active[BossRegistry.Active.Count - 1].GetComponent<EnemyController>()
            : null;
        Check(boss != null && boss.IsEmerging, "Boss is emerging when it appears");
        BossDamageReceiver bossHealth = boss != null ? boss.GetComponent<BossDamageReceiver>() : null;
        Check(bossHealth != null && bossHealth.Definition.Id == BossCatalog.k_PrototypeBossId
            && _lastWarningBossId == BossCatalog.k_PrototypeBossId,
            $"Prototype boss uses its own id, not catalog B01 ({_lastWarningBossId})");
        yield return Game(stats.Config.BossEmergingSeconds + 0.2f);
        Check(boss != null && !boss.IsEmerging, "Boss becomes active after emerging");
    }

    // G2. Phasing is its own archetype built on the Normal enemy, never a Heavy (GDD ENM-5, R7)
    static IEnumerator PhasingChecks()
    {
        SpawnerStats stats = Find<SpawnerStats>();
        SpawnerControl control = Find<SpawnerControl>();
        int savedMax = stats.MaxEnemy;
        stats.MaxEnemy = 100000;
        if (stats.CurrentWave < 5) stats.CurrentWave = 5;
        SnapshotActiveEnemies();
        int phasing = 0;
        int heavyPhasing = 0;
        int spawned = 0;
        for (int i = 0; i < 150; i++)
        {
            control.EnemySpawn();
            foreach (EnemyController enemy in NewEnemies())
            {
                if (enemy.GetComponent<BossDamageReceiver>() != null) continue;
                spawned++;
                if (!enemy.TryGetComponent(out ObstaclePhasing phase) || !phase.IsPhasing) continue;
                phasing++;
                if (enemy is ZombieHard) heavyPhasing++;
            }
        }
        stats.MaxEnemy = savedMax;
        Check(spawned >= 100, $"Forced spawns for the Phasing check ({spawned})");
        Check(phasing > 0 && phasing < spawned / 4, $"About 10% of spawns are Phasing ({phasing} / {spawned})");
        Check(heavyPhasing == 0, $"No Heavy enemy is Phasing ({heavyPhasing})");
        yield return null;
    }

    // H. Death ends the run and drops the queue; Retry resets build, stars, power and the popup (GDD FLW-3, FLW-4)
    static IEnumerator DeathAndRetryChecks(UIStateMain ui)
    {
        _autoPick = false;
        PlayerBuild oldBuild = PlayerBuild.Active;
        Find<PlayerDamageReceiver>().takeDamage(float.MaxValue);
        yield return Real(0.5);
        Check(ui.CurrentState == UIState.GameOver && Time.timeScale == 0f, "Death shows Game Over and stops time");
        Check(RunController.Instance != null && !RunController.Instance.IsRunning, "Death ends the run");
        PlayerLevel.Instance.GainExp(500f);
        yield return null;
        Check(LevelUpController.Instance == null || !LevelUpController.Instance.IsShowing,
            "No level-up popup after death");

        Call(Find<GameOver>(), "RetryClicked");
        yield return Until(() => PlayerBuild.Active != null && PlayerBuild.Active != oldBuild
            && StarPowerController.Active != null, 5);
        yield return Real(0.5);
        BuildState build = PlayerBuild.Active != null ? PlayerBuild.Active.Build : null;
        Check(build != null && PlayerBuild.Active != oldBuild, "Retry creates a new player");
        if (build == null) yield break;
        Check(build.SubWeapons.Count == 0 && build.Tomes.Count == 0 && build.MainWeapon.Level == 1,
            "Retry empties the build");
        Check(!StarPowerController.Active.IsPowered && _lastStars.Collected == 0, "Retry resets stars and Star Power");
        Check(LevelUpController.Instance != null && !LevelUpController.Instance.IsShowing,
            "Retry starts with no popup");
        Check(ui.CurrentState == UIState.InGameHub && Time.timeScale == 1f, "Retry returns to play with time running");
        Check(RunController.Instance.IsRunning, "Retry starts a new run");
        int warnings = _gateWarnings;
        _autoPick = true;
        yield return Game(4f);
        Check(_gateWarnings == warnings, "No boss warning carries over into the new run");
    }

    static IEnumerator PickAll(LevelUpController level)
    {
        int guard = 30;
        while (level.IsShowing && guard-- > 0)
        {
            yield return Real(k_PickDelaySeconds);
            level.Choose(0);
        }
    }

    // EXP for exactly one more level, read from PlayerLevel and the hero's EXP gain
    static void GainOneLevel()
    {
        PlayerLevel level = PlayerLevel.Instance;
        float current = GetField<float>(level, "_currentExp");
        float max = GetField<float>(level, "_playerMaxExp");
        float gain = PlayerStats.Active != null ? PlayerStats.Active.Get(StatType.ExpGain) : 1f;
        level.GainExp((max - current + 0.01f) / Mathf.Max(0.01f, gain));
    }

    static int LevelSum(BuildState build)
    {
        int sum = build.MainWeapon.Level;
        foreach (WeaponRuntime weapon in build.SubWeapons) sum += weapon.Level;
        foreach (TomeRuntime tome in build.Tomes) sum += tome.Level;
        return sum;
    }

    static bool HasDuplicateCards(IReadOnlyList<UpgradeChoice> choices)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            for (int j = i + 1; j < choices.Count; j++)
            {
                bool sameItem = choices[i].ItemId == choices[j].ItemId;
                bool sameAttribute = choices[i].HasAttribute == choices[j].HasAttribute
                    && (!choices[i].HasAttribute || choices[i].Attribute == choices[j].Attribute);
                if (sameItem && sameAttribute) return true;
            }
        }
        return false;
    }

    static EnemyController FindEnemy(bool allowBoss)
    {
        EnemySpawner spawner = Find<EnemySpawner>();
        if (spawner == null) return null;
        foreach (Transform child in spawner.transform)
        {
            if (!child.gameObject.activeInHierarchy || !child.TryGetComponent(out EnemyController enemy)) continue;
            if (enemy.IsEmerging || (!allowBoss && child.GetComponent<BossDamageReceiver>() != null)) continue;
            return enemy;
        }
        return null;
    }

    static void SnapshotActiveEnemies()
    {
        _activeEnemies.Clear();
        foreach (EnemyController enemy in ActiveEnemies()) _activeEnemies.Add(enemy.GetInstanceID());
    }

    // Enemies that became active since the last call (pooled objects keep their id, so ids are tracked per activation)
    static List<EnemyController> NewEnemies()
    {
        List<EnemyController> result = new();
        HashSet<int> now = new();
        foreach (EnemyController enemy in ActiveEnemies())
        {
            int id = enemy.GetInstanceID();
            now.Add(id);
            if (!_activeEnemies.Contains(id)) result.Add(enemy);
        }
        _activeEnemies.Clear();
        _activeEnemies.UnionWith(now);
        return result;
    }

    static List<EnemyController> ActiveEnemies()
    {
        List<EnemyController> result = new();
        EnemySpawner spawner = Find<EnemySpawner>();
        if (spawner == null) return result;
        foreach (Transform child in spawner.transform)
        {
            if (!child.gameObject.activeInHierarchy) continue;
            if (child.TryGetComponent(out EnemyController enemy)) result.Add(enemy);
        }
        return result;
    }

    static Rect CameraRect()
    {
        Camera camera = Camera.main;
        Vector3 min = camera.ViewportToWorldPoint(new Vector3(0f, 0f, camera.nearClipPlane));
        Vector3 max = camera.ViewportToWorldPoint(new Vector3(1f, 1f, camera.nearClipPlane));
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    static void HpUpdated(object[] data)
    {
        float hp = Convert.ToSingle(data[0]);
        if (_lastHp >= 0f && hp < _lastHp) _hpDrops++;
        _lastHp = hp;
    }

    static void StarsUpdated(object[] data)
    {
        if (data.Length > 0 && data[0] is StarSnapshot stars) _lastStars = stars;
    }

    static void GateWarned(BossGateWarningInfo warning)
    {
        _lastWarningBossId = warning.BossId;
        _gateWarnings++;
        _lastWarningTime = Time.time;
    }

    static void BossSpawned(BossSnapshot boss)
    {
        _lastBossSpawnTime = Time.time;
    }

    static void LogReceived(string message, string stackTrace, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
        if (message.StartsWith("[SmokeTest]")) return;
        _errors.Add(message);
    }

    static Func<bool> Real(double seconds)
    {
        double until = EditorApplication.timeSinceStartup + seconds;
        return () => EditorApplication.timeSinceStartup >= until;
    }

    // Gameplay seconds; popups are answered meanwhile when auto-pick is on
    static Func<bool> Game(float seconds)
    {
        float until = Time.time + seconds;
        return () => Time.time >= until;
    }

    static Func<bool> Until(Func<bool> condition, double timeoutSeconds)
    {
        double until = EditorApplication.timeSinceStartup + timeoutSeconds;
        return () => condition() || EditorApplication.timeSinceStartup >= until;
    }

    static T Find<T>() where T : UnityEngine.Object
    {
        return UnityEngine.Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
    }

    static void Call(object target, string method)
    {
        if (target == null)
        {
            Check(false, $"Target for {method} exists");
            return;
        }
        MethodInfo info = target.GetType().GetMethod(method, k_AnyInstance);
        info.Invoke(target, null);
    }

    static T GetField<T>(object target, string field)
    {
        FieldInfo info = target.GetType().GetField(field, k_AnyInstance);
        return (T)info.GetValue(target);
    }

    static void SetField(object target, string field, object value)
    {
        target.GetType().GetField(field, k_AnyInstance).SetValue(target, value);
    }

    static void Check(bool passed, string name, string detail = "")
    {
        _checks++;
        if (!passed) _failures++;
        string line = (passed ? "PASS  " : "FAIL  ") + name + (passed || detail.Length == 0 ? "" : "  -> " + detail);
        Log(line);
    }

    static void Log(string line)
    {
        _lines.Add(line);
        Debug.Log("[SmokeTest] " + line);
    }

    static void Finish()
    {
        EditorApplication.update -= Tick;
        Application.logMessageReceived -= LogReceived;
        Log($"Done: {_checks - _failures} / {_checks} passed in {EditorApplication.timeSinceStartup - _startTime:0} s");
        string path = SessionState.GetString(k_ResultKey, k_DefaultResultPath);
        SessionState.EraseBool(k_ActiveKey);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        File.WriteAllLines(path, _lines);
        EditorApplication.Exit(_failures == 0 ? 0 : 1);
    }

    static string GetArgument(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name) return args[i + 1];
        }
        return null;
    }
}
