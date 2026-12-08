using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Editor-only tool: applies the Scribble Splash skin to existing screens of NewScene
// (docs/UI-Design.md UI-01 Main Menu, UI-03 HUD, UI-04 Level Up, UI-05 Pause, UI-06 Settings, UI-07 Game Over). Runs only from the menu or batch mode; every change is undoable and the
// old objects it no longer needs are deactivated, not deleted. Runtime scripts keep their references.
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildPauseAndSettingsBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildMainMenuBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildHudBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildLevelUpBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildGameOverBatch -quit -logFile <log>
public static class UiSkinBuilder
{
    const string k_ScenePath = "Assets/Scenes/NewScene.unity";
    const string k_SpriteDir = "Assets/06Art/UI/";
    const float k_RefWidth = 1920f;
    const float k_RefHeight = 1080f;

    static readonly Color k_Ink = new Color32(0x30, 0x26, 0x30, 0xFF);
    static readonly Color k_Dim = new Color32(0x30, 0x26, 0x30, 0x8C);

    // Sprite border (left, bottom, right, top) in source pixels; zero means not sliced (docs/Asset-Manifest.md §0)
    static readonly Dictionary<string, Vector4> k_Borders = new()
    {
        { "panel_paper", new Vector4(160, 160, 160, 160) },
        { "button_primary", new Vector4(48, 40, 48, 40) },
        { "button_secondary", new Vector4(48, 40, 48, 40) },
        { "slider_track", new Vector4(12, 0, 12, 0) },
        { "slider_fill", new Vector4(12, 0, 12, 0) },
        { "slider_thumb", Vector4.zero },
        { "bar_frame", new Vector4(28, 0, 28, 0) },
        { "bar_empty", new Vector4(28, 0, 28, 0) },
        { "bar_fill_hp", new Vector4(28, 0, 28, 0) },
        { "bar_fill_exp", new Vector4(28, 0, 28, 0) },
        { "star_master", Vector4.zero },
        { "card_upgrade", new Vector4(48, 48, 48, 48) },
        { "card_tape", Vector4.zero },
        { "GameOver/ink_edge", Vector4.zero },
        { "MainMenu/paper_bg", Vector4.zero },
        { "MainMenu/menu_jungle_stage", Vector4.zero },
        { "MainMenu/ink_border", Vector4.zero },
        { "MainMenu/logo_ink_panic", Vector4.zero },
    };

    [MenuItem("INK PANIC/UI/Apply Skin to Pause and Settings")]
    static void BuildFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Apply UI skin",
                "Restyle the Pause and Settings panels in NewScene? You can undo it with Ctrl+Z.", "Apply", "Cancel"))
        {
            return;
        }
        Build();
    }

    [MenuItem("INK PANIC/UI/Apply Skin to Main Menu")]
    static void BuildMainMenuFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Apply UI skin",
                "Restyle the Main Menu in NewScene? You can undo it with Ctrl+Z.", "Apply", "Cancel"))
        {
            return;
        }
        BuildMainMenuScreen();
    }

    public static void BuildMainMenuBatch()
    {
        EditorSceneManager.OpenScene(k_ScenePath);
        BuildMainMenuScreen();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    [MenuItem("INK PANIC/UI/Apply Skin to HUD")]
    static void BuildHudFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Apply UI skin",
                "Restyle the gameplay HUD in NewScene? You can undo it with Ctrl+Z.", "Apply", "Cancel"))
        {
            return;
        }
        BuildHudScreen();
    }

    public static void BuildHudBatch()
    {
        EditorSceneManager.OpenScene(k_ScenePath);
        BuildHudScreen();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    [MenuItem("INK PANIC/UI/Apply Skin to Level Up")]
    static void BuildLevelUpFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Apply UI skin",
                "Restyle the Level Up popup in NewScene? You can undo it with Ctrl+Z.", "Apply", "Cancel"))
        {
            return;
        }
        BuildLevelUpScreen();
    }

    public static void BuildLevelUpBatch()
    {
        EditorSceneManager.OpenScene(k_ScenePath);
        BuildLevelUpScreen();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    [MenuItem("INK PANIC/UI/Apply Skin to Game Over")]
    static void BuildGameOverFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Apply UI skin",
                "Restyle the Game Over screen in NewScene? You can undo it with Ctrl+Z.", "Apply", "Cancel"))
        {
            return;
        }
        BuildGameOverScreen();
    }

    public static void BuildGameOverBatch()
    {
        EditorSceneManager.OpenScene(k_ScenePath);
        BuildGameOverScreen();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    public static void BuildPauseAndSettingsBatch()
    {
        EditorSceneManager.OpenScene(k_ScenePath);
        Build();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    static void Build()
    {
        ConfigureSprites();
        UIStateMain stateMain = Object.FindFirstObjectByType<UIStateMain>(FindObjectsInactive.Include);
        if (stateMain == null)
        {
            Debug.LogError("UiSkinBuilder: UIStateMain not found in the open scene");
            return;
        }
        GameObject pause = FindHub(stateMain, UIState.Paused);
        GameObject settings = FindHub(stateMain, UIState.Settings);
        if (pause == null || settings == null)
        {
            Debug.LogError("UiSkinBuilder: Pause or Settings hub missing in UIStateMain entries");
            return;
        }
        BuildPause(pause);
        BuildSettings(settings);
        EditorSceneManager.MarkSceneDirty(pause.scene);
        Debug.Log("UiSkinBuilder: Pause and Settings restyled");
    }

    static void BuildMainMenuScreen()
    {
        ConfigureSprites();
        UIStateMain stateMain = Object.FindFirstObjectByType<UIStateMain>(FindObjectsInactive.Include);
        GameObject hub = stateMain != null ? FindHub(stateMain, UIState.MainMenu) : null;
        if (hub == null)
        {
            Debug.LogError("UiSkinBuilder: Main Menu hub not found in UIStateMain entries");
            return;
        }
        BuildMainMenu(hub);
        EditorSceneManager.MarkSceneDirty(hub.scene);
        Debug.Log("UiSkinBuilder: Main Menu restyled");
    }

    static void BuildHudScreen()
    {
        ConfigureSprites();
        UIManager manager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
        if (manager == null)
        {
            Debug.LogError("UiSkinBuilder: UIManager not found in the open scene");
            return;
        }
        BuildHud(manager);
        EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
        Debug.Log("UiSkinBuilder: HUD restyled");
    }

    static void BuildLevelUpScreen()
    {
        ConfigureSprites();
        UIStateMain stateMain = Object.FindFirstObjectByType<UIStateMain>(FindObjectsInactive.Include);
        GameObject hub = stateMain != null ? FindHub(stateMain, UIState.LevelPopUp) : null;
        LevelPopUp popUp = Object.FindFirstObjectByType<LevelPopUp>(FindObjectsInactive.Include);
        if (hub == null || popUp == null)
        {
            Debug.LogError("UiSkinBuilder: Level Up hub or LevelPopUp not found");
            return;
        }
        BuildLevelUp(hub, popUp);
        EditorSceneManager.MarkSceneDirty(hub.scene);
        Debug.Log("UiSkinBuilder: Level Up restyled");
    }

    static void BuildGameOverScreen()
    {
        ConfigureSprites();
        UIStateMain stateMain = Object.FindFirstObjectByType<UIStateMain>(FindObjectsInactive.Include);
        GameObject hub = stateMain != null ? FindHub(stateMain, UIState.GameOver) : null;
        GameOver gameOver = Object.FindFirstObjectByType<GameOver>(FindObjectsInactive.Include);
        if (hub == null || gameOver == null)
        {
            Debug.LogError("UiSkinBuilder: Game Over hub or GameOver not found");
            return;
        }
        BuildGameOver(hub, gameOver);
        EditorSceneManager.MarkSceneDirty(hub.scene);
        Debug.Log("UiSkinBuilder: Game Over restyled");
    }

    #region Sprites
    static void ConfigureSprites()
    {
        foreach (KeyValuePair<string, Vector4> pair in k_Borders)
        {
            string path = SpritePath(pair.Key);
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                Debug.LogError($"UiSkinBuilder: missing sprite {path}");
                continue;
            }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spriteBorder = pair.Value;
            importer.SaveAndReimport();
        }
    }

    static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath(name));
    }

    // Names without a folder are the shared components in Common
    static string SpritePath(string name)
    {
        return k_SpriteDir + (name.Contains("/") ? name : "Common/" + name) + ".png";
    }
    #endregion

    #region Screens
    // UI-01: paper background, jungle stage in the HeroStage area, ink border, logo, Play and Settings, controls line.
    // No Quit on web (GDD D15). Leaderboard has no UIState yet (UI-Design §3.2): its "SCORES" button is shown disabled
    // with a COMING SOON tag, the rule for every feature that is not open yet.
    static void BuildMainMenu(GameObject hub)
    {
        Transform root = hub.transform;
        MainMenu menu = Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
        SerializedObject menuData = new SerializedObject(menu);
        Button start = (Button)menuData.FindProperty("_start").objectReferenceValue;
        Button settings = (Button)menuData.FindProperty("_settings").objectReferenceValue;

        Transform background = Child(root, "UI_BG");
        if (background != null)
        {
            Image image = background.GetComponent<Image>();
            Undo.RecordObject(image, "Menu background");
            image.sprite = LoadSprite("MainMenu/paper_bg");
            image.type = Image.Type.Simple;
            image.color = Color.white;
            Stretch((RectTransform)background);
        }
        foreach (string old in new[] { "LEFT", "TOP_LEFT", "BOTTOM_RIGHT", "TOP", "Quit" })
        {
            Transform target = Child(root, old);
            if (target != null)
            {
                Undo.RecordObject(target.gameObject, "Hide old menu object");
                target.gameObject.SetActive(false);
            }
        }

        // Square jungle art centered in the HeroStage rect 920,120,900,810
        Image stage = EnsureImage(root, "JungleStage", 1, "MainMenu/menu_jungle_stage");
        Place(stage.rectTransform, 965, 120, 810, 810);
        Image border = EnsureImage(root, "InkBorder", 2, "MainMenu/ink_border");
        Stretch(border.rectTransform);
        border.raycastTarget = false;
        Image logo = EnsureImage(root, "Logo", 3, "MainMenu/logo_ink_panic");
        logo.preserveAspect = true;
        Place(logo.rectTransform, 96, 100, 780, 260);

        SetButton(start, "button_primary", "PLAY", 160, 420, 640, 112);
        SetButton(settings, "button_secondary", "SETTINGS", 160, 680, 640, 96);
        EnsureComingSoonButton(root, settings, "Scores", "SCORES", 160, 560, 640, 96);

        TMP_Text controls = EnsureText(root, "Controls", start);
        if (controls != null)
        {
            StyleText(controls, "WASD move  ·  Mouse aim, hold left click to shoot  ·  E dash  ·  Esc pause", 28);
            controls.alignment = TextAlignmentOptions.Left;
            Place((RectTransform)controls.transform, 96, 950, 800, 64);
        }
    }


    // UI-05: Dim, Panel 600,220,720,640, Title, Resume (primary), Settings and Main Menu (secondary)
    static void BuildPause(GameObject hub)
    {
        Transform root = hub.transform;
        Paused paused = Object.FindFirstObjectByType<Paused>(FindObjectsInactive.Include);
        SerializedObject pausedData = new SerializedObject(paused);
        Button resume = (Button)pausedData.FindProperty("_resumed").objectReferenceValue;
        Button mainMenu = (Button)pausedData.FindProperty("_mainmenu").objectReferenceValue;

        SetDim(Child(root, "UI_BG"));
        SetPanel(Child(root, "UI_BG (2)"), 600, 220, 720, 640);
        SetTitle(Child(root, "Paused_text"), "PAUSED", 680, 270, 560, 80);

        Button settings = pausedData.FindProperty("_settings").objectReferenceValue as Button;
        if (settings == null)
        {
            GameObject copy = Object.Instantiate(mainMenu.gameObject, root);
            copy.name = "Settings";
            Undo.RegisterCreatedObjectUndo(copy, "Create Pause Settings button");
            settings = copy.GetComponent<Button>();
            // Inspector listeners copied from Main Menu would also run on Settings; Paused wires the click in code
            for (int i = settings.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEditor.Events.UnityEventTools.RemovePersistentListener(settings.onClick, i);
            }
            Undo.RecordObject(paused, "Link Pause Settings button");
            pausedData.FindProperty("_settings").objectReferenceValue = settings;
            pausedData.ApplyModifiedProperties();
        }
        SetButton(resume, "button_primary", "RESUME", 720, 390, 480, 96);
        SetButton(settings, "button_secondary", "SETTINGS", 720, 510, 480, 96);
        SetButton(mainMenu, "button_secondary", "MAIN MENU", 720, 630, 480, 96);
    }

    // UI-06: Panel 480,180,960,720, Title, three slider rows 600,350+132*i,720,104, Back (secondary)
    static void BuildSettings(GameObject hub)
    {
        Transform root = hub.transform;
        Settings01 settings = Object.FindFirstObjectByType<Settings01>(FindObjectsInactive.Include);
        SerializedObject data = new SerializedObject(settings);

        SetDim(Child(root, "UI_BG"));
        Transform panel = Child(root, "UI_BG (1)");
        SetPanel(panel, 480, 180, 960, 720);
        Transform oldInner = Child(panel, "UI_BG (2)");
        if (oldInner != null)
        {
            Undo.RecordObject(oldInner.gameObject, "Hide old settings frame");
            oldInner.gameObject.SetActive(false);
        }
        SetTitle(Child(root, "Settings"), "SETTINGS", 600, 224, 720, 80);

        string[] fields = { "_masterSD", "_musicSD", "_sfxSD" };
        string[] labels = { "MASTER", "MUSIC", "SFX" };
        for (int i = 0; i < fields.Length; i++)
        {
            Slider slider = (Slider)data.FindProperty(fields[i]).objectReferenceValue;
            SetSliderRow(slider, labels[i], 600, 350 + 132 * i);
        }

        Button back = (Button)data.FindProperty("_back").objectReferenceValue;
        SetButton(back, "button_secondary", "BACK", 720, 770, 480, 80);
    }
    #endregion

    // UI-07: InkFrame, Panel 96,64,1728,952, Title, wave line in the Stats area, Retry / Scores / Home. HeroStage stays
    // empty until the defeat Hero exists; the full stats, build row and submit status need new bindings.
    static void BuildGameOver(GameObject hub, GameOver gameOver)
    {
        Transform root = hub.transform;
        SerializedObject data = new SerializedObject(gameOver);
        Button retry = (Button)data.FindProperty("_retry").objectReferenceValue;
        Button home = (Button)data.FindProperty("_mainMenu").objectReferenceValue;

        Transform frame = Child(root, "UI_BG");
        if (frame != null)
        {
            Image image = frame.GetComponent<Image>();
            Undo.RecordObject(image, "Ink frame");
            image.sprite = LoadSprite("GameOver/ink_edge");
            image.type = Image.Type.Simple;
            image.color = Color.white;
            image.raycastTarget = true;
            Stretch((RectTransform)frame);
            Undo.RecordObject(frame, "Ink frame order");
            frame.SetSiblingIndex(0);
        }
        Image panel = EnsureImage(root, "Panel", 1, "panel_paper", Image.Type.Sliced);
        Place(panel.rectTransform, 96, 64, 1728, 952);
        SetTitle(Child(root, "GameOver_text"), "TOO MUCH INK!", 400, 96, 1120, 96);

        SetButton(retry, "button_primary", "RETRY", 240, 880, 448, 96);
        SetButton(home, "button_secondary", "HOME", 1232, 880, 448, 96);
        EnsureComingSoonButton(root, home, "Scores", "SCORES", 736, 880, 448, 96);

        // GameOver already writes "Wave {0}" into _waveText; the field was never assigned in the scene
        TMP_Text wave = data.FindProperty("_waveText").objectReferenceValue as TMP_Text;
        if (wave == null && retry != null)
        {
            wave = EnsureText(root, "WaveStat", retry);
            Undo.RecordObject(gameOver, "Link wave text");
            data.FindProperty("_waveText").objectReferenceValue = wave;
            data.ApplyModifiedProperties();
        }
        if (wave != null)
        {
            // Empty until GameOver can read the wave: _spawnerStats lives in the runtime map prefab, so the scene
            // cannot assign it and GameOver returns before writing (needs a code binding)
            StyleText(wave, "", 48);
            wave.alignment = TextAlignmentOptions.Left;
            Place((RectTransform)wave.transform, 840, 224, 880, 70);
        }
    }

    // UI-04: Dim, Panel 120,100,1680,880, Title, three cards 192+520*i,300,496,580 (C04). The cards still show the
    // text written by UpgradeOption; the level line, category tag and icon need new bindings and come later.
    static void BuildLevelUp(GameObject hub, LevelPopUp popUp)
    {
        Transform root = hub.transform;
        SerializedObject data = new SerializedObject(popUp);
        string[] fields = { "_Button1", "_Button2", "_Button3" };

        Image dim = EnsureImage(root, "Dim", 0, "panel_paper");
        Undo.RecordObject(dim, "Dim");
        dim.sprite = null;
        dim.color = k_Dim;
        dim.raycastTarget = true;
        Stretch(dim.rectTransform);
        Image panel = EnsureImage(root, "Panel", 1, "panel_paper", Image.Type.Sliced);
        Place(panel.rectTransform, 120, 100, 1680, 880);

        for (int i = 0; i < fields.Length; i++)
        {
            UpgradeOption option = (UpgradeOption)data.FindProperty(fields[i]).objectReferenceValue;
            if (option == null)
            {
                continue;
            }
            if (i == 0 && option.transform.parent != root)
            {
                // The card container must cover the screen so the UI-Design rects map 1:1
                Stretch((RectTransform)option.transform.parent);
            }
            SetCard(option, 192 + 520 * i, 300, 496, 580);
        }

        UpgradeOption first = (UpgradeOption)data.FindProperty(fields[0]).objectReferenceValue;
        TMP_Text title = first != null ? EnsureText(root, "Title", first.GetComponent<Button>()) : null;
        if (title != null)
        {
            StyleText(title, "LEVEL UP!", 72);
            Place((RectTransform)title.transform, 480, 132, 960, 88);
        }
    }

    static void SetCard(UpgradeOption option, float x, float y, float w, float h)
    {
        Image image = option.GetComponent<Image>();
        Undo.RecordObject(image, "Card skin");
        image.sprite = LoadSprite("card_upgrade");
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        image.pixelsPerUnitMultiplier = 1f;
        Place((RectTransform)option.transform, x, y, w, h);

        Image tape = EnsureImage(option.transform, "Tape", option.transform.childCount, "card_tape");
        RectTransform tapeRect = tape.rectTransform;
        Undo.RecordObject(tapeRect, "Tape rect");
        tapeRect.anchorMin = tapeRect.anchorMax = new Vector2(0.5f, 1f);
        tapeRect.pivot = new Vector2(0.5f, 0.5f);
        tapeRect.anchoredPosition = Vector2.zero;
        tapeRect.sizeDelta = new Vector2(200f, 75f);

        TMP_Text label = option.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            StyleText(label, label.text, 34);
            RectTransform labelRect = (RectTransform)label.transform;
            Stretch(labelRect);
            // C04 content area: 24 px side padding, below the tape
            labelRect.offsetMin = new Vector2(24f, 24f);
            labelRect.offsetMax = new Vector2(-24f, -64f);
            label.enableWordWrapping = true;
        }
    }

    // UI-03, only the elements that exist today: EXP, HP, wave number, star count. Weapon / Sticker rows, timer,
    // Star Power progress, dash and boss list need new bindings and come later. The HUD is not a minimap (UI-03).
    static void BuildHud(UIManager manager)
    {
        SerializedObject data = new SerializedObject(manager);
        Image hpFill = (Image)data.FindProperty("_hpBarImage").objectReferenceValue;
        Image expFill = (Image)data.FindProperty("_expBarImage").objectReferenceValue;
        TMP_Text hpText = (TMP_Text)data.FindProperty("_hpBarText").objectReferenceValue;
        TMP_Text waveText = (TMP_Text)data.FindProperty("_waveCoutingText").objectReferenceValue;

        SetBar(expFill, "bar_fill_exp", 48, 24, 1824, 28);
        SetBar(hpFill, "bar_fill_hp", 48, 76, 400, 52);
        if (hpText != null)
        {
            StyleText(hpText, hpText.text, 28);
            Stretch((RectTransform)hpText.transform);
            Undo.RecordObject(hpText.transform, "HP text order");
            hpText.transform.SetAsLastSibling();
        }
        if (waveText != null)
        {
            // UIManager writes only the wave number here (a "WAVE" prefix needs a code change)
            StyleText(waveText, waveText.text, 48);
            Place((RectTransform)waveText.transform, 760, 76, 400, 64);
        }

        StarText star = Object.FindFirstObjectByType<StarText>(FindObjectsInactive.Include);
        if (star != null)
        {
            TMP_Text count = star.GetComponent<TMP_Text>();
            StyleText(count, count.text, 56);
            count.alignment = TextAlignmentOptions.Left;
            // C09 star panel 1496,76,376,144: icon 96x96 on the left, count beside it
            Place((RectTransform)star.transform, 1604, 100, 252, 96);
            Image icon = star.GetComponentInChildren<Image>(true);
            if (icon != null)
            {
                Undo.RecordObject(icon, "Star icon");
                icon.sprite = LoadSprite("star_master");
                icon.type = Image.Type.Simple;
                icon.preserveAspect = true;
                icon.color = Color.white;
                RectTransform iconRect = icon.rectTransform;
                Undo.RecordObject(iconRect, "Star icon rect");
                iconRect.anchorMin = iconRect.anchorMax = new Vector2(0f, 0.5f);
                iconRect.pivot = new Vector2(1f, 0.5f);
                iconRect.anchoredPosition = new Vector2(-12f, 0f);
                iconRect.sizeDelta = new Vector2(96f, 96f);
            }
        }

        Transform hud = hpFill != null ? hpFill.transform.parent : null;
        foreach (string old in new[] { "MinimapBorder", "MinimapBG" })
        {
            Transform target = hud != null ? Child(hud, old) : null;
            if (target != null)
            {
                Undo.RecordObject(target.gameObject, "Hide minimap");
                target.gameObject.SetActive(false);
            }
        }
    }

    // Bar = back (bar_empty, sibling behind) + fill (horizontal Filled, driven by UIManager) + frame on top
    static void SetBar(Image fill, string fillSprite, float x, float y, float w, float h)
    {
        if (fill == null)
        {
            return;
        }
        Transform parent = fill.transform.parent;
        Image back = EnsureImage(parent, fill.name + "Back", fill.transform.GetSiblingIndex(), "bar_empty", Image.Type.Sliced);
        Place(back.rectTransform, x, y, w, h);
        // Keep the fill right after its back, also when the tool runs again
        Undo.RecordObject(fill.transform, "Bar order");
        fill.transform.SetSiblingIndex(back.transform.GetSiblingIndex() + 1);

        Undo.RecordObject(fill, "Bar fill");
        fill.sprite = LoadSprite(fillSprite);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.color = Color.white;
        Place((RectTransform)fill.transform, x, y, w, h);

        foreach (Transform child in fill.transform)
        {
            if (child.GetComponent<TMP_Text>() == null && child.name != "Frame")
            {
                Undo.RecordObject(child.gameObject, "Hide old bar part");
                child.gameObject.SetActive(false);
            }
        }
        Image frame = EnsureImage(fill.transform, "Frame", fill.transform.childCount - 1, "bar_frame", Image.Type.Sliced);
        Stretch(frame.rectTransform);
    }

    #region Elements
    // Disabled button with a taped "COMING SOON" tag: no click handler at all, so it can never open a missing screen
    static Button EnsureComingSoonButton(Transform root, Button template, string name, string text,
        float x, float y, float w, float h)
    {
        Transform existing = root.Find(name);
        Button button;
        if (existing != null)
        {
            button = existing.GetComponent<Button>();
        }
        else
        {
            GameObject copy = Object.Instantiate(template.gameObject, root);
            copy.name = name;
            Undo.RegisterCreatedObjectUndo(copy, "Create " + name);
            button = copy.GetComponent<Button>();
            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEditor.Events.UnityEventTools.RemovePersistentListener(button.onClick, i);
            }
            foreach (Transform child in copy.transform)
            {
                if (child.name == "ComingSoon")
                {
                    Object.DestroyImmediate(child.gameObject);
                }
            }
        }
        SetButton(button, "button_secondary", text, x, y, w, h);
        Undo.RecordObject(button, "Coming soon");
        button.interactable = false;

        Image tape = EnsureImage(button.transform, "ComingSoon", button.transform.childCount, "card_tape");
        RectTransform tapeRect = tape.rectTransform;
        Undo.RecordObject(tapeRect, "Coming soon tag");
        tapeRect.anchorMin = tapeRect.anchorMax = new Vector2(1f, 1f);
        tapeRect.pivot = new Vector2(1f, 0.5f);
        tapeRect.anchoredPosition = new Vector2(12f, 0f);
        tapeRect.sizeDelta = new Vector2(240f, 72f);
        tapeRect.localEulerAngles = new Vector3(0f, 0f, -6f);
        TMP_Text label = EnsureText(tape.transform, "Label", button);
        if (label != null)
        {
            StyleText(label, "COMING SOON", 24);
            Stretch((RectTransform)label.transform);
        }
        return button;
    }

    // Reuses the child if it exists so the tool can run again without duplicating objects
    static Image EnsureImage(Transform parent, string name, int siblingIndex, string sprite,
        Image.Type type = Image.Type.Simple)
    {
        Transform existing = parent.Find(name);
        GameObject target;
        if (existing != null)
        {
            target = existing.gameObject;
        }
        else
        {
            target = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(target, "Create " + name);
            target.transform.SetParent(parent, false);
            target.layer = parent.gameObject.layer;
        }
        Undo.RecordObject(target.transform, "Order " + name);
        target.transform.SetSiblingIndex(siblingIndex);
        Image image = target.GetComponent<Image>();
        Undo.RecordObject(image, "Image " + name);
        image.sprite = LoadSprite(sprite);
        image.type = type;
        image.color = Color.white;
        image.raycastTarget = false;
        return image;
    }

    // New text objects copy an existing label so they use the scene's TMP font asset
    static TMP_Text EnsureText(Transform parent, string name, Button labelSource)
    {
        Transform existing = parent.Find(name);
        if (existing != null)
        {
            return existing.GetComponent<TMP_Text>();
        }
        TMP_Text source = labelSource.GetComponentInChildren<TMP_Text>(true);
        if (source == null)
        {
            return null;
        }
        GameObject copy = Object.Instantiate(source.gameObject, parent);
        copy.name = name;
        Undo.RegisterCreatedObjectUndo(copy, "Create " + name);
        copy.transform.SetAsLastSibling();
        return copy.GetComponent<TMP_Text>();
    }

    static void SetDim(Transform target)
    {
        if (target == null)
        {
            return;
        }
        Image image = target.GetComponent<Image>();
        Undo.RecordObject(image, "Dim");
        image.sprite = null;
        image.color = k_Dim;
        image.raycastTarget = true;
        Stretch((RectTransform)target);
    }

    static void SetPanel(Transform target, float x, float y, float w, float h)
    {
        if (target == null)
        {
            return;
        }
        Image image = target.GetComponent<Image>();
        Undo.RecordObject(image, "Panel");
        image.sprite = LoadSprite("panel_paper");
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        image.pixelsPerUnitMultiplier = 1f;
        Place((RectTransform)target, x, y, w, h);
    }

    static void SetTitle(Transform target, string text, float x, float y, float w, float h)
    {
        if (target == null)
        {
            return;
        }
        TMP_Text label = target.GetComponent<TMP_Text>();
        StyleText(label, text, 64);
        Place((RectTransform)target, x, y, w, h);
    }

    static void SetButton(Button button, string sprite, string text, float x, float y, float w, float h)
    {
        if (button == null)
        {
            return;
        }
        Image image = button.GetComponent<Image>();
        Undo.RecordObject(image, "Button skin");
        image.sprite = LoadSprite(sprite);
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        image.pixelsPerUnitMultiplier = 1f;
        Undo.RecordObject(button, "Button tint");
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.96f, 0.86f);
        colors.pressedColor = new Color(0.86f, 0.82f, 0.74f);
        colors.disabledColor = new Color(1f, 1f, 1f, 0.5f);
        button.colors = colors;
        Place((RectTransform)button.transform, x, y, w, h);

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
        {
            label = CreateLabelFrom(button.transform);
        }
        if (label != null)
        {
            StyleText(label, text, 40);
            Stretch((RectTransform)label.transform);
        }
    }

    // Row = label (top 40 px) with the slider as its child (track 52 px below the row top)
    static void SetSliderRow(Slider slider, string text, float x, float y)
    {
        if (slider == null)
        {
            return;
        }
        Transform labelTransform = slider.transform.parent;
        TMP_Text label = labelTransform.GetComponent<TMP_Text>();
        if (label != null)
        {
            StyleText(label, text, 36);
            label.alignment = TextAlignmentOptions.Left;
        }
        Place((RectTransform)labelTransform, x, y, 480, 40);

        RectTransform sliderRect = (RectTransform)slider.transform;
        Undo.RecordObject(sliderRect, "Slider rect");
        sliderRect.anchorMin = sliderRect.anchorMax = new Vector2(0f, 1f);
        sliderRect.pivot = new Vector2(0f, 1f);
        sliderRect.anchoredPosition = new Vector2(0f, -52f);
        sliderRect.sizeDelta = new Vector2(720f, 24f);

        SetSliderImage(slider.transform.Find("Background"), "slider_track", Image.Type.Sliced);
        SetSliderImage(slider.fillRect, "slider_fill", Image.Type.Sliced);
        if (slider.handleRect != null)
        {
            Image handle = SetSliderImage(slider.handleRect, "slider_thumb", Image.Type.Simple);
            handle.preserveAspect = true;
            Undo.RecordObject(slider.handleRect, "Thumb size");
            slider.handleRect.sizeDelta = new Vector2(48f, 24f);
        }
    }

    static Image SetSliderImage(Transform target, string sprite, Image.Type type)
    {
        if (target == null)
        {
            return null;
        }
        Image image = target.GetComponent<Image>();
        Undo.RecordObject(image, "Slider skin");
        image.sprite = LoadSprite(sprite);
        image.type = type;
        image.color = Color.white;
        return image;
    }

    // Back_settings has no text child: copy the panel title so the label uses the same font asset
    static TMP_Text CreateLabelFrom(Transform button)
    {
        TMP_Text source = button.root.GetComponentInChildren<TMP_Text>(true);
        if (source == null)
        {
            return null;
        }
        GameObject copy = Object.Instantiate(source.gameObject, button);
        copy.name = "Label";
        Undo.RegisterCreatedObjectUndo(copy, "Create button label");
        foreach (Transform child in copy.transform)
        {
            Object.DestroyImmediate(child.gameObject);
        }
        return copy.GetComponent<TMP_Text>();
    }

    static void StyleText(TMP_Text label, string text, float size)
    {
        if (label == null)
        {
            return;
        }
        Undo.RecordObject(label, "Text style");
        label.text = text;
        label.fontSize = size;
        label.enableAutoSizing = false;
        label.color = k_Ink;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }
    #endregion

    #region Layout
    // UI-Design rects are top-left based in a 1920x1080 reference; children of the full-screen hub canvas
    static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        Undo.RecordObject(rect, "Place");
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x + w * 0.5f - k_RefWidth * 0.5f, k_RefHeight * 0.5f - (y + h * 0.5f));
        rect.sizeDelta = new Vector2(w, h);
    }

    static void Stretch(RectTransform rect)
    {
        Undo.RecordObject(rect, "Stretch");
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    static Transform Child(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (child == null)
        {
            Debug.LogWarning($"UiSkinBuilder: '{name}' not found under {parent.name}");
        }
        return child;
    }

    static GameObject FindHub(UIStateMain stateMain, UIState state)
    {
        SerializedProperty entries = new SerializedObject(stateMain).FindProperty("_entries");
        for (int i = 0; i < entries.arraySize; i++)
        {
            SerializedProperty entry = entries.GetArrayElementAtIndex(i);
            if (entry.FindPropertyRelative("state").intValue == (int)state)
            {
                return entry.FindPropertyRelative("Hub").objectReferenceValue as GameObject;
            }
        }
        return null;
    }
    #endregion
}
