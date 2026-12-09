using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.U2D;
using UnityEngine.UI;

// Editor-only tool: applies the Scribble Splash skin to existing screens of NewScene
// (docs/UI-Design.md UI-01 Main Menu, UI-02 Map Selection, UI-03 HUD, UI-04 Level Up, UI-05 Pause,
// UI-06 Settings, UI-07 Game Over). Runs only from the menu or batch mode; every change is undoable and the
// old objects it no longer needs are deactivated, not deleted (except the old Main Menu decor, see BuildMainMenu).
// Runtime scripts keep their references.
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildPauseAndSettingsBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildMainMenuBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildHudBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildLevelUpBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildGameOverBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildAllBatch -quit -logFile <log>
//   Unity -batchmode -projectPath <project> -executeMethod UiSkinBuilder.BuildEnemyHpBarsBatch -quit -logFile <log>
public static class UiSkinBuilder
{
    const string k_ScenePath = "Assets/Scenes/NewScene.unity";
    const string k_SpriteDir = "Assets/06Art/UI/";
    const string k_AtlasPath = "Assets/06Art/UI/UI_Common.spriteatlasv2";
    // U03 Mali (SIL OFL, docs/Asset-Manifest.md A17): one dynamic SDF font asset per weight, made from the TTF
    const string k_FontDir = "Assets/06Art/UI/Fonts/Mali/";
    // Sliced art is drawn smaller than its source pixels so the torn paper edge and the scribble outline stay thin
    // and leave room for the content (the edge ate ~70 px of every panel at 1x). Above ~1.3 the stretched edge
    // strip loses its torn look, so the panels were enlarged instead of shrinking the edge further
    const float k_PanelEdgeScale = 1.25f;
    const float k_CardEdgeScale = 1.25f;
    const float k_RefWidth = 1920f;
    const float k_RefHeight = 1080f;

    static readonly Color k_Ink = new Color32(0x30, 0x26, 0x30, 0xFF);
    static readonly Color k_Dim = new Color32(0x30, 0x26, 0x30, 0x8C);
    static readonly Color k_Danger = new Color32(0xE5, 0x6D, 0x65, 0xFF);

    // Sprite border (left, bottom, right, top) in source pixels for sliced sprites (docs/Asset-Manifest.md §0).
    // Every other texture under k_SpriteDir is imported as a plain sprite with no border.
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
        { "bar_fill_star", new Vector4(28, 0, 28, 0) },
        { "star_master", Vector4.zero },
        { "card_upgrade", new Vector4(48, 48, 48, 48) },
        { "card_tape", Vector4.zero },
        { "input_frame", new Vector4(24, 20, 24, 20) },
        { "tab", new Vector4(48, 40, 48, 40) },
        { "row_bg", new Vector4(24, 0, 24, 0) },
        { "row_highlight", new Vector4(24, 0, 24, 0) },
        { "separator", new Vector4(24, 0, 24, 0) },
        { "card_map", new Vector4(48, 48, 48, 48) },
        { "tooltip_paper", new Vector4(48, 48, 48, 48) },
        { "panel_shadow", new Vector4(160, 160, 160, 160) },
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

    [MenuItem("INK PANIC/UI/Apply Skin to Map Selection")]
    static void BuildMapSelectionFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Apply UI skin",
                "Restyle the Map Selection screen in NewScene? You can undo it with Ctrl+Z.", "Apply", "Cancel"))
        {
            return;
        }
        BuildMapSelectionScreen();
    }

    // Runs every screen in order; each step reuses what earlier runs created
    public static void BuildAllBatch()
    {
        EditorSceneManager.OpenScene(k_ScenePath);
        Build();
        ConfigureScalers();
        BuildMainMenuScreen();
        BuildMapSelectionScreen();
        BuildHudScreen();
        BuildLevelUpScreen();
        BuildGameOverScreen();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    // U11 (user 2026-12-09): every UI canvas scales with the screen in Expand mode, so the 1920x1080 layout always
    // fits; wider or taller screens only add empty margin instead of cropping (21:9 was cut at match = 0)
    static void ConfigureScalers()
    {
        List<GameObject> roots = new List<GameObject>();
        UIStateMain stateMain = Object.FindFirstObjectByType<UIStateMain>(FindObjectsInactive.Include);
        if (stateMain != null)
        {
            SerializedProperty entries = new SerializedObject(stateMain).FindProperty("_entries");
            for (int i = 0; i < entries.arraySize; i++)
            {
                GameObject hub = entries.GetArrayElementAtIndex(i).FindPropertyRelative("Hub").objectReferenceValue as GameObject;
                if (hub != null && !roots.Contains(hub))
                {
                    roots.Add(hub);
                }
            }
        }
        UIManager manager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
        GameObject hud = manager != null
            ? new SerializedObject(manager).FindProperty("_canVasHUB").objectReferenceValue as GameObject
            : null;
        if (hud != null && !roots.Contains(hud))
        {
            roots.Add(hud);
        }
        foreach (GameObject root in roots)
        {
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                continue;
            }
            Undo.RecordObject(scaler, "Canvas scaler");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(k_RefWidth, k_RefHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }
        Debug.Log($"UiSkinBuilder: {roots.Count} canvases set to Expand");
    }

    [MenuItem("INK PANIC/UI/Apply Skin to Enemy HP Bars")]
    static void BuildEnemyHpBarsFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Apply UI skin",
                "Restyle the HpBar and MiniBossHPBar prefabs? The prefab files are saved; revert them with Git if needed.",
                "Apply", "Cancel"))
        {
            return;
        }
        BuildEnemyHpBars();
    }

    public static void BuildEnemyHpBarsBatch()
    {
        BuildEnemyHpBars();
        AssetDatabase.SaveAssets();
    }

    // C07 compact over enemies and bosses: back (bar_empty) + red fill driven by HpBar as before + frame on top.
    // The old children were 100x100 rects squashed by a non-uniform scale, which breaks 9-slicing; they become
    // 650x100 rects with a uniform 0.001 scale, the same 0.65 x 0.1 world size.
    static void BuildEnemyHpBars()
    {
        ConfigureSprites();
        foreach (string path in new[] { "Assets/01Prefaps/HpBar.prefab", "Assets/01Prefaps/MiniBossHPBar.prefab" })
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            Transform backTransform = root.transform.Find("BG");
            Image back = backTransform != null ? backTransform.GetComponent<Image>() : null;
            HpBar bar = root.GetComponentInChildren<HpBar>(true);
            Image fill = bar != null ? bar.GetComponent<Image>() : null;
            if (back == null || fill == null)
            {
                Debug.LogError($"UiSkinBuilder: BG or HpBar fill missing in {path}");
                PrefabUtility.UnloadPrefabContents(root);
                continue;
            }
            SetWorldBarPart(back, "bar_empty", Image.Type.Sliced);
            SetWorldBarPart(fill, "bar_fill_boss", Image.Type.Filled);
            if (back.sprite == null || fill.sprite == null)
            {
                Debug.LogError($"UiSkinBuilder: missing HP bar sprite for {path}; prefab not saved");
                PrefabUtility.UnloadPrefabContents(root);
                continue;
            }
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;

            Transform frameTransform = fill.transform.Find("Frame");
            GameObject frame = frameTransform != null
                ? frameTransform.gameObject
                : new GameObject("Frame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            frame.transform.SetParent(fill.transform, false);
            frame.layer = fill.gameObject.layer;
            Image frameImage = frame.GetComponent<Image>();
            frameImage.sprite = LoadSprite("bar_frame");
            frameImage.type = Image.Type.Sliced;
            frameImage.color = Color.white;
            frameImage.raycastTarget = false;
            RectTransform frameRect = frameImage.rectTransform;
            frameRect.anchorMin = Vector2.zero;
            frameRect.anchorMax = Vector2.one;
            frameRect.offsetMin = frameRect.offsetMax = Vector2.zero;
            frameRect.localScale = Vector3.one;

            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
        Debug.Log("UiSkinBuilder: enemy HP bars restyled");
    }

    static void SetWorldBarPart(Image image, string sprite, Image.Type type)
    {
        image.sprite = LoadSprite(sprite);
        image.type = type;
        image.color = Color.white;
        image.pixelsPerUnitMultiplier = 1f;
        image.raycastTarget = false;
        RectTransform rect = image.rectTransform;
        rect.sizeDelta = new Vector2(650f, 100f);
        rect.localScale = new Vector3(0.001f, 0.001f, 1f);
    }

    static void BuildMapSelectionScreen()
    {
        ConfigureSprites();
        UIStateMain stateMain = Object.FindFirstObjectByType<UIStateMain>(FindObjectsInactive.Include);
        GameObject hub = stateMain != null ? FindHub(stateMain, UIState.Start01) : null;
        Start01 start01 = Object.FindFirstObjectByType<Start01>(FindObjectsInactive.Include);
        if (hub == null || start01 == null)
        {
            Debug.LogError("UiSkinBuilder: Map Selection hub or Start01 not found");
            return;
        }
        BuildMapSelection(hub, start01);
        EditorSceneManager.MarkSceneDirty(hub.scene);
        Debug.Log("UiSkinBuilder: Map Selection restyled");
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
        BuildCrosshair();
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
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { k_SpriteDir.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                continue;
            }
            string key = path.Substring(k_SpriteDir.Length, path.Length - k_SpriteDir.Length - 4);
            if (key.StartsWith("Transition/") && key.EndsWith("_mask"))
            {
                ConfigureMask(importer);
                continue;
            }
            if (key.StartsWith("Common/"))
            {
                key = key.Substring("Common/".Length);
            }
            Vector4 border = k_Borders.TryGetValue(key, out Vector4 value) ? value : Vector4.zero;
            // Sprites packed into the atlas stay uncompressed; the atlas applies its own compression
            bool isPacked = path.StartsWith(k_SpriteDir + "Common/") || path.StartsWith(k_SpriteDir + "Icons/");
            TextureImporterCompression compression = isPacked
                ? TextureImporterCompression.Uncompressed
                : TextureImporterCompression.Compressed;
            bool isConfigured = importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == SpriteImportMode.Single
                && Mathf.Approximately(importer.spritePixelsPerUnit, 100f)
                && !importer.mipmapEnabled
                && importer.alphaIsTransparency
                && importer.spriteBorder == border
                && importer.textureCompression == compression;
            if (isConfigured)
            {
                continue;
            }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spriteBorder = border;
            importer.textureCompression = compression;
            importer.SaveAndReimport();
        }
        EnsureAtlas();
    }

    // A13 threshold masks (docs/Asset-Manifest.md §4.1): data, not color, so one linear channel, no compression
    // (block artifacts would show as steps in the wipe), no mipmaps, clamped so the screen edges stay exact
    static void ConfigureMask(TextureImporter importer)
    {
        bool isConfigured = importer.textureType == TextureImporterType.SingleChannel
            && !importer.sRGBTexture
            && !importer.mipmapEnabled
            && importer.wrapMode == TextureWrapMode.Clamp
            && importer.filterMode == FilterMode.Bilinear
            && importer.textureCompression == TextureImporterCompression.Uncompressed;
        if (isConfigured)
        {
            return;
        }
        importer.textureType = TextureImporterType.SingleChannel;
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.singleChannelComponent = TextureImporterSingleChannelComponent.Red;
        importer.SetTextureSettings(settings);
        importer.sRGBTexture = false;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    // One atlas for the small shared UI sprites and icons (PERF-ATLAS). Full-screen art (MainMenu, GameOver
    // folders) stays out so the atlas does not grow to fit 1920x1080 images. No rotation or tight packing, so
    // 9-slice borders keep working.
    static void EnsureAtlas()
    {
        if (AssetDatabase.LoadAssetAtPath<Object>(k_AtlasPath) != null)
        {
            return;
        }
        SpriteAtlasAsset atlas = new SpriteAtlasAsset();
        atlas.Add(new[]
        {
            AssetDatabase.LoadAssetAtPath<Object>(k_SpriteDir + "Common"),
            AssetDatabase.LoadAssetAtPath<Object>(k_SpriteDir + "Icons"),
        });
        SpriteAtlasAsset.Save(atlas, k_AtlasPath);
        AssetDatabase.ImportAsset(k_AtlasPath);
        if (AssetImporter.GetAtPath(k_AtlasPath) is SpriteAtlasImporter importer)
        {
            importer.packingSettings = new SpriteAtlasPackingSettings
            {
                enableRotation = false,
                enableTightPacking = false,
                padding = 4,
            };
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
        // Old 2D Gore UI decor and the Quit button (D15): deleted with user approval (2026-12-09) so the pack can go;
        // no script field points at them
        foreach (string old in new[] { "LEFT", "TOP_LEFT", "BOTTOM_RIGHT", "TOP", "Quit" })
        {
            Transform target = Child(root, old);
            if (target != null)
            {
                Undo.DestroyObjectImmediate(target.gameObject);
            }
        }

        // Square jungle art centered in the HeroStage rect 920,120,900,810
        Image stage = EnsureImage(root, "JungleStage", 1, "MainMenu/menu_jungle_stage");
        Place(stage.rectTransform, 965, 120, 810, 810, "TR");
        Image border = EnsureImage(root, "InkBorder", 2, "MainMenu/ink_border");
        Stretch(border.rectTransform);
        border.raycastTarget = false;
        Image logo = EnsureImage(root, "Logo", 3, "MainMenu/logo_ink_panic");
        logo.preserveAspect = true;
        Place(logo.rectTransform, 96, 100, 780, 260, "TL");

        SetButton(start, "button_primary", "PLAY", 160, 420, 640, 112, "TL");
        SetButton(settings, "button_secondary", "SETTINGS", 160, 680, 640, 96, "TL");
        EnsureComingSoonButton(root, settings, "Scores", "SCORES", 160, 560, 640, 96, "TL");

        TMP_Text controls = EnsureText(root, "Controls", start);
        if (controls != null)
        {
            StyleText(controls, "WASD move  ·  Mouse aim, hold left click to shoot  ·  E dash  ·  Esc pause", 22, "Medium");
            controls.alignment = TextAlignmentOptions.Left;
            controls.enableWordWrapping = false;
            Place((RectTransform)controls.transform, 96, 950, 800, 64, "BL");
        }
    }


    // UI-05: Dim, Panel 560,176,800,664, Title, Resume (primary), Settings and Main Menu (secondary)
    static void BuildPause(GameObject hub)
    {
        Transform root = hub.transform;
        Paused paused = Object.FindFirstObjectByType<Paused>(FindObjectsInactive.Include);
        SerializedObject pausedData = new SerializedObject(paused);
        Button resume = (Button)pausedData.FindProperty("_resumed").objectReferenceValue;
        Button mainMenu = (Button)pausedData.FindProperty("_mainmenu").objectReferenceValue;

        SetDim(Child(root, "UI_BG"));
        // Larger than UI-05 (600,220,720,640) so the title and buttons keep a margin inside the torn edge
        SetPanel(Child(root, "UI_BG (2)"), 560, 176, 800, 664);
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

    // UI-06 with the Quality row of GDD D17 (code planned, Batch 12) shown as Coming soon: Panel 440,96,1040,888,
    // Title 600,180, three slider rows 600,290+125*i,720,104, Quality 720,680,480,80, Back 720,800,480,80
    static void BuildSettings(GameObject hub)
    {
        Transform root = hub.transform;
        Settings01 settings = Object.FindFirstObjectByType<Settings01>(FindObjectsInactive.Include);
        SerializedObject data = new SerializedObject(settings);

        SetDim(Child(root, "UI_BG"));
        Transform panel = Child(root, "UI_BG (1)");
        // Larger than UI-06 (480,150,960,780) for the same reason
        SetPanel(panel, 440, 96, 1040, 888);
        Transform oldInner = Child(panel, "UI_BG (2)");
        if (oldInner != null)
        {
            Undo.RecordObject(oldInner.gameObject, "Hide old settings frame");
            oldInner.gameObject.SetActive(false);
        }
        SetTitle(Child(root, "Settings"), "SETTINGS", 600, 180, 720, 80);

        string[] fields = { "_masterSD", "_musicSD", "_sfxSD" };
        string[] valueFields = { "_masterValue", "_musicValue", "_sfxValue" };
        string[] labels = { "MASTER", "MUSIC", "SFX" };
        for (int i = 0; i < fields.Length; i++)
        {
            Slider slider = (Slider)data.FindProperty(fields[i]).objectReferenceValue;
            SetSliderRow(slider, labels[i], 600, 290 + 125 * i);
            if (slider == null)
            {
                continue;
            }
            // C11 value 560,0,160,40 of the row, as a sibling so it is not stretched with the 480 px label
            TMP_Text rowLabel = slider.transform.parent.GetComponent<TMP_Text>();
            TMP_Text value = EnsureText(root, labels[i] + "Value", rowLabel);
            StyleText(value, "100%", 32, "SemiBold");
            value.alignment = TextAlignmentOptions.Right;
            Place((RectTransform)value.transform, 1160, 290 + 125 * i, 160, 40);
            data.FindProperty(valueFields[i]).objectReferenceValue = value;
        }
        data.ApplyModifiedProperties();

        Button back = (Button)data.FindProperty("_back").objectReferenceValue;
        SetButton(back, "button_secondary", "BACK", 720, 800, 480, 80);
        EnsureComingSoonButton(root, back, "Quality", "QUALITY", 720, 680, 480, 80);
    }
    #endregion

    // UI-02: paper background, Book, title, name label / input / error, three C05 map cards, Start, Back. Start01
    // drives the cards and the name; the old map dropdown is deactivated. book_open (A04) is not made yet, so the
    // Book rect uses panel_paper for now
    static void BuildMapSelection(GameObject hub, Start01 start01)
    {
        Transform root = hub.transform;
        SerializedObject data = new SerializedObject(start01);
        Button start = (Button)data.FindProperty("_start").objectReferenceValue;
        Button back = (Button)data.FindProperty("_back").objectReferenceValue;
        TMP_Dropdown dropdown = root.GetComponentInChildren<TMP_Dropdown>(true);

        Transform background = Child(root, "UI_BG");
        if (background != null)
        {
            Image image = background.GetComponent<Image>();
            Undo.RecordObject(image, "Map background");
            image.sprite = LoadSprite("MainMenu/paper_bg");
            image.type = Image.Type.Simple;
            image.color = Color.white;
            Stretch((RectTransform)background);
        }
        Transform oldFrame = Child(root, "UI_BG (1)");
        if (oldFrame != null)
        {
            Undo.RecordObject(oldFrame.gameObject, "Hide old map frame");
            oldFrame.gameObject.SetActive(false);
        }

        // "MAPS:" is a button-shaped label; keep the object, drop its frame and use it as the screen title
        Transform maps = Child(root, "MAPS");
        if (maps != null)
        {
            Image frame = maps.GetComponent<Image>();
            Undo.RecordObject(frame, "Title frame");
            frame.enabled = false;
            // Drop the 2D Gore UI sprite so the old pack loses its last reference here
            frame.sprite = null;
            Button mapsButton = maps.GetComponent<Button>();
            if (mapsButton != null)
            {
                Undo.RecordObject(mapsButton, "Title button");
                mapsButton.interactable = false;
                mapsButton.transition = Selectable.Transition.None;
                mapsButton.spriteState = default;
            }
            // Everything on the Book anchors C with it; TC / BC / TL split it from the Book on 4:3
            Place((RectTransform)maps, 480, 80, 960, 88);
            TMP_Text title = maps.GetComponentInChildren<TMP_Text>(true);
            if (title != null)
            {
                StyleText(title, "CHOOSE A MAP", 64);
                Stretch((RectTransform)title.transform);
            }
        }

        if (dropdown != null)
        {
            Undo.RecordObject(dropdown.gameObject, "Hide old map dropdown");
            dropdown.gameObject.SetActive(false);
        }
        SetButton(start, "button_primary", "START", 720, 868, 480, 104);
        SetButton(back, "button_secondary", "BACK", 80, 80, 180, 72);

        int bookIndex = background != null ? background.GetSiblingIndex() + 1 : 0;
        Image book = EnsureImage(root, "Book", bookIndex, "panel_paper", Image.Type.Sliced);
        book.pixelsPerUnitMultiplier = k_PanelEdgeScale;
        Place(book.rectTransform, 48, 48, 1824, 984);

        TMP_Text nameLabel = EnsureText(root, "NameLabel", start);
        StyleText(nameLabel, "NAME", 36);
        Place((RectTransform)nameLabel.transform, 560, 184, 240, 56);
        TMP_InputField nameInput = EnsureNameInput(root, start);
        Place((RectTransform)nameInput.transform, 800, 176, 560, 72);
        TMP_Text nameError = EnsureText(root, "NameError", start);
        StyleText(nameError, "", 24, "SemiBold");
        nameError.color = k_Danger;
        nameError.alignment = TextAlignmentOptions.Left;
        Place((RectTransform)nameError.transform, 800, 252, 560, 40);

        SpawnMap spawnMap = (SpawnMap)data.FindProperty("_spawnMap").objectReferenceValue;
        if (spawnMap == null)
        {
            spawnMap = Object.FindFirstObjectByType<SpawnMap>(FindObjectsInactive.Include);
        }
        SerializedProperty names = data.FindProperty("_mapNames");
        string[] art = { "MapSelection/map_jungle", "MapSelection/map_desert", "MapSelection/map_dungeon" };
        SerializedProperty cards = data.FindProperty("_cards");
        cards.arraySize = names.arraySize;
        for (int i = 0; i < cards.arraySize; i++)
        {
            // Editor preview only: Start01 sets names, lock and selection again at runtime
            bool isReady = spawnMap == null || spawnMap.IsMapReady(i);
            string sprite = i < art.Length ? art[i] : art[art.Length - 1];
            EnsureMapCard(root, cards.GetArrayElementAtIndex(i), "MapCard" + i, 120 + 568 * i, 320, sprite,
                names.GetArrayElementAtIndex(i).stringValue, isReady, i == 0, start);
        }
        data.FindProperty("_nameInput").objectReferenceValue = nameInput;
        data.FindProperty("_nameError").objectReferenceValue = nameError;
        data.ApplyModifiedProperties();
    }

    // C05 map card 544x480: card_map (drawn at exactly half its 1088x960 source), art 24,24,496,310, lock overlay on
    // the art, name 24,350,496,64 with the selection circle around it, status 24,420,496,40
    static void EnsureMapCard(Transform root, SerializedProperty card, string name, float x, float y, string artSprite,
        string mapName, bool isReady, bool isSelected, Button labelSource)
    {
        Transform existing = root.Find(name);
        Image frame = EnsureImage(root, name, existing != null ? existing.GetSiblingIndex() : root.childCount,
            "card_map");
        frame.raycastTarget = true;
        Place(frame.rectTransform, x, y, 544, 480);
        Button button = frame.GetComponent<Button>();
        if (button == null)
        {
            button = Undo.AddComponent<Button>(frame.gameObject);
        }
        Undo.RecordObject(button, "Map card states");
        button.targetGraphic = frame;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.96f, 0.86f);
        colors.pressedColor = new Color(0.86f, 0.82f, 0.74f);
        colors.selectedColor = Color.white;
        colors.disabledColor = Color.white;
        button.colors = colors;
        button.interactable = isReady;

        Image art = EnsureImage(frame.transform, "Art", 0, artSprite);
        PlaceIn(art.rectTransform, 24, 24, 496, 310);
        Image lockOverlay = EnsureImage(frame.transform, "Lock", 1, "lock_overlay");
        PlaceIn(lockOverlay.rectTransform, 24, 24, 496, 310);
        Image lockIcon = EnsureImage(lockOverlay.transform, "Icon", 0, "lock");
        lockIcon.preserveAspect = true;
        PlaceIn(lockIcon.rectTransform, 200, 107, 96, 96);
        Undo.RecordObject(lockOverlay.gameObject, "Card lock");
        lockOverlay.gameObject.SetActive(!isReady);
        // The circle sprite is a wide ellipse inside a square; this rect rings the name line
        Image selected = EnsureImage(frame.transform, "Selected", 2, "selected_circle");
        PlaceIn(selected.rectTransform, 80, 291, 385, 182);
        Undo.RecordObject(selected.gameObject, "Card selected");
        selected.gameObject.SetActive(isSelected);
        TMP_Text title = EnsureText(frame.transform, "Name", labelSource);
        StyleText(title, mapName, 40);
        PlaceIn((RectTransform)title.transform, 24, 350, 496, 64);
        TMP_Text status = EnsureText(frame.transform, "Status", labelSource);
        StyleText(status, isReady ? "" : "COMING SOON", 26);
        PlaceIn((RectTransform)status.transform, 24, 420, 496, 40);

        card.FindPropertyRelative("Button").objectReferenceValue = button;
        card.FindPropertyRelative("Name").objectReferenceValue = title;
        card.FindPropertyRelative("Status").objectReferenceValue = status;
        card.FindPropertyRelative("Selected").objectReferenceValue = selected.gameObject;
        card.FindPropertyRelative("Lock").objectReferenceValue = lockOverlay.gameObject;
    }

    // C08 input: input_frame 9-slice, text padding 16, Mali SemiBold, placeholder in faded ink
    static TMP_InputField EnsureNameInput(Transform root, Button labelSource)
    {
        Transform existing = root.Find("NameInput");
        GameObject target;
        if (existing != null)
        {
            target = existing.gameObject;
        }
        else
        {
            target = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            target.name = "NameInput";
            Undo.RegisterCreatedObjectUndo(target, "Create NameInput");
            target.transform.SetParent(root, false);
            target.layer = root.gameObject.layer;
            foreach (Transform child in target.GetComponentsInChildren<Transform>(true))
            {
                child.gameObject.layer = root.gameObject.layer;
            }
        }
        TMP_InputField input = target.GetComponent<TMP_InputField>();
        Image frame = target.GetComponent<Image>();
        Undo.RecordObject(frame, "Name input frame");
        frame.sprite = LoadSprite("input_frame");
        frame.type = Image.Type.Sliced;
        frame.color = Color.white;
        Undo.RecordObject(input, "Name input");
        input.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = input.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.96f, 0.86f);
        colors.selectedColor = Color.white;
        input.colors = colors;
        input.characterLimit = PlayerProfile.k_MaxNameLength;
        input.caretColor = k_Ink;
        input.customCaretColor = true;

        RectTransform area = (RectTransform)input.textViewport;
        Undo.RecordObject(area, "Name input padding");
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = new Vector2(16f, 6f);
        area.offsetMax = new Vector2(-16f, -6f);
        TMP_Text text = input.textComponent;
        StyleText(text, "", 32, "SemiBold");
        text.alignment = TextAlignmentOptions.Left;
        TMP_Text placeholder = input.placeholder as TMP_Text;
        if (placeholder != null)
        {
            StyleText(placeholder, "Your name", 32, "Medium");
            placeholder.alignment = TextAlignmentOptions.Left;
            placeholder.color = new Color(k_Ink.r, k_Ink.g, k_Ink.b, 0.45f);
        }
        input.SetTextWithoutNotify("Player");
        return input;
    }

    // UI-07: InkFrame, Panel 96,64,1728,952, Title, Stats, Rank, BuildLabel, BuildRow, SubmitStatus, Resubmit,
    // Retry / Scores / Home at y 840. HeroStage stays empty until the defeat Hero exists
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
        panel.pixelsPerUnitMultiplier = k_PanelEdgeScale;
        Place(panel.rectTransform, 96, 64, 1728, 952);
        // 40 px lower than UI-07 so the title clears the torn paper edge of the panel sprite
        // Title and buttons sit inside the centered panel, so they anchor to the center with it (a TC / BC anchor
        // separates them from the panel on 4:3)
        SetTitle(Child(root, "GameOver_text"), "TOO MUCH INK!", 400, 136, 1120, 96);

        // 40 px above UI-07 so the row clears the torn bottom edge of the panel
        SetButton(retry, "button_primary", "RETRY", 240, 840, 448, 96);
        SetButton(home, "button_secondary", "HOME", 1232, 840, 448, 96);
        // Tag on the bottom corner: on top it would cover the SubmitStatus line just above the buttons
        EnsureComingSoonButton(root, home, "Scores", "SCORES", 736, 840, 448, 96, isTagAtBottom: true);

        if (retry == null)
        {
            return;
        }
        // Stats 840,224,880,280: four lines 70 high (Wave larger), then Rank, BuildLabel, BuildRow, SubmitStatus
        TMP_Text wave = EnsureText(root, "WaveStat", retry);
        StyleText(wave, "", 56);
        TMP_Text time = EnsureText(root, "TimeStat", wave);
        StyleText(time, "", 40, "SemiBold");
        TMP_Text kills = EnsureText(root, "KillsStat", wave);
        StyleText(kills, "", 40, "SemiBold");
        TMP_Text level = EnsureText(root, "LevelStat", wave);
        StyleText(level, "", 40, "SemiBold");
        TMP_Text[] stats = { wave, time, kills, level };
        for (int i = 0; i < stats.Length; i++)
        {
            stats[i].alignment = TextAlignmentOptions.Left;
            Place((RectTransform)stats[i].transform, 840, 224 + 70 * i, 880, 70);
        }
        TMP_Text rank = EnsureText(root, "Rank", wave);
        StyleText(rank, "", 40);
        rank.alignment = TextAlignmentOptions.Left;
        Place((RectTransform)rank.transform, 840, 520, 880, 64);
        TMP_Text buildLabel = EnsureText(root, "BuildLabel", wave);
        StyleText(buildLabel, "FINAL BUILD", 30);
        buildLabel.alignment = TextAlignmentOptions.Left;
        Place((RectTransform)buildLabel.transform, 840, 600, 880, 40);

        data.FindProperty("_waveText").objectReferenceValue = wave;
        data.FindProperty("_timeText").objectReferenceValue = time;
        data.FindProperty("_killsText").objectReferenceValue = kills;
        data.FindProperty("_levelText").objectReferenceValue = level;
        data.FindProperty("_rankText").objectReferenceValue = rank;

        // BuildRow: 7 C06 slots 88 wide, gap 16, 16 more between the weapons and the Stickers
        SerializedProperty slots = data.FindProperty("_buildSlots");
        slots.arraySize = 7;
        for (int i = 0; i < slots.arraySize; i++)
        {
            float x = 840 + 104 * i + (i >= 4 ? 16 : 0);
            Image[] parts = EnsureSlot(root, "BuildSlot" + i, x, 656, buildLabel, "C");
            SerializedProperty slot = slots.GetArrayElementAtIndex(i);
            slot.FindPropertyRelative("Frame").objectReferenceValue = parts[0];
            slot.FindPropertyRelative("Icon").objectReferenceValue = parts[1];
            slot.FindPropertyRelative("Badge").objectReferenceValue = parts[3].gameObject;
            slot.FindPropertyRelative("Level").objectReferenceValue =
                parts[3].transform.Find("Level").GetComponent<TMP_Text>();
        }
        data.FindProperty("_weaponFrame").objectReferenceValue = LoadSprite("slot_weapon");
        data.FindProperty("_stickerFrame").objectReferenceValue = LoadSprite("slot_sticker");
        data.FindProperty("_emptyFrame").objectReferenceValue = LoadSprite("slot_empty");
        data.FindProperty("_icons").objectReferenceValue = EnsureIconCatalog();

        // C12 status 840,764,560,72: icon 48x48 on the left, text in the rest; hidden while Idle
        Image status = EnsureImage(root, "SubmitStatus", SiblingFor(root, "SubmitStatus"), "status_loading");
        status.enabled = false;
        Place(status.rectTransform, 840, 764, 560, 72);
        Image statusIcon = EnsureImage(status.transform, "Icon", 0, "status_success");
        statusIcon.preserveAspect = true;
        PlaceIn(statusIcon.rectTransform, 0, 12, 48, 48);
        TMP_Text statusText = EnsureText(status.transform, "Label", wave);
        StyleText(statusText, "Score submitted", 28, "SemiBold");
        statusText.alignment = TextAlignmentOptions.Left;
        PlaceIn((RectTransform)statusText.transform, 64, 0, 496, 72);
        Undo.RecordObject(status.gameObject, "Submit status hidden");
        status.gameObject.SetActive(false);
        data.FindProperty("_submitStatus").objectReferenceValue = status.gameObject;
        data.FindProperty("_submitIcon").objectReferenceValue = statusIcon;
        data.FindProperty("_submitText").objectReferenceValue = statusText;
        data.FindProperty("_loadingIcon").objectReferenceValue = LoadSprite("status_loading");
        data.FindProperty("_successIcon").objectReferenceValue = LoadSprite("status_success");
        data.FindProperty("_errorIcon").objectReferenceValue = LoadSprite("status_error");
        data.FindProperty("_rejectedIcon").objectReferenceValue = LoadSprite("status_rejected");

        // Resubmit 1424,764,296,72 (C02), shown by GameOver only after a network error
        Button resubmit = EnsureButtonCopy(root, home, "Resubmit");
        SetButton(resubmit, "button_secondary", "SEND AGAIN", 1424, 764, 296, 72);
        Undo.RecordObject(resubmit.gameObject, "Resubmit hidden");
        resubmit.gameObject.SetActive(false);
        data.FindProperty("_resubmit").objectReferenceValue = resubmit;
        data.ApplyModifiedProperties();
    }

    // UI-04: Dim, Panel 72,56,1776,968, Title, Level line, three C04 cards 192+520*i,300,496,580 filled by
    // UpgradeOption (tag, icon, name, level, stat, description, PICK)
    static void BuildLevelUp(GameObject hub, LevelPopUp popUp)
    {
        BuildIconCatalog icons = EnsureIconCatalog();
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
        panel.pixelsPerUnitMultiplier = k_PanelEdgeScale;
        // Wider than UI-04 (120,100,1680,880) so the cards and title keep a margin inside the torn edge
        Place(panel.rectTransform, 72, 56, 1776, 968);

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
            SetCard(option, icons, 192 + 520 * i, 300, 496, 580);
        }

        UpgradeOption first = (UpgradeOption)data.FindProperty(fields[0]).objectReferenceValue;
        TMP_Text title = first != null ? EnsureText(root, "Title", first.GetComponent<Button>()) : null;
        if (title != null)
        {
            StyleText(title, "LEVEL UP!", 72);
            // 18 px lower than UI-04 so the title clears the torn paper edge of the panel sprite
            // Inside the centered panel: center anchor keeps it on the panel on every aspect ratio
            Place((RectTransform)title.transform, 480, 150, 960, 88);

            // UI-04 says TC; C like the title so it stays on the panel on 4:3
            TMP_Text level = EnsureText(root, "Level", title);
            StyleText(level, "LEVEL 5 → 6", 36, "SemiBold");
            Place((RectTransform)level.transform, 720, 224, 480, 48);
            data.FindProperty("_levelText").objectReferenceValue = level;
            data.ApplyModifiedProperties();
        }
    }

    // C04 card 496x580: tag 24,20,448,44; icon 148,80,200,200; name 24,292,448,48; level 24,344,448,40; stat
    // 24,392,448,64 (the card's old label); description 24,460,448,48; PICK 24,516,448,48. The whole card is the
    // button, so PICK is only a label on a button sprite
    static void SetCard(UpgradeOption option, BuildIconCatalog icons, float x, float y, float w, float h)
    {
        Image image = option.GetComponent<Image>();
        Undo.RecordObject(image, "Card skin");
        image.sprite = LoadSprite("card_upgrade");
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        image.pixelsPerUnitMultiplier = k_CardEdgeScale;
        Place((RectTransform)option.transform, x, y, w, h);

        Image tape = EnsureImage(option.transform, "Tape", option.transform.childCount, "card_tape");
        RectTransform tapeRect = tape.rectTransform;
        Undo.RecordObject(tapeRect, "Tape rect");
        tapeRect.anchorMin = tapeRect.anchorMax = new Vector2(0.5f, 1f);
        tapeRect.pivot = new Vector2(0.5f, 0.5f);
        tapeRect.anchoredPosition = Vector2.zero;
        tapeRect.sizeDelta = new Vector2(200f, 75f);

        SerializedObject data = new SerializedObject(option);
        TMP_Text stat = (TMP_Text)data.FindProperty("_text").objectReferenceValue;
        if (stat == null)
        {
            return;
        }
        StyleText(stat, "10 → 12", 52);
        stat.enableWordWrapping = false;
        PlaceIn((RectTransform)stat.transform, 24, 392, 448, 64);

        TMP_Text tag = EnsureText(option.transform, "Tag", stat);
        StyleText(tag, "UPGRADE", 24);
        PlaceIn((RectTransform)tag.transform, 24, 20, 448, 44);
        Image icon = EnsureImage(option.transform, "Icon", SiblingFor(option.transform, "Icon"),
            "Icons/Weapon/weapon_icon_W00");
        icon.preserveAspect = true;
        PlaceIn(icon.rectTransform, 148, 80, 200, 200);
        TMP_Text itemName = EnsureText(option.transform, "Name", stat);
        StyleText(itemName, "Water Gun", 36);
        PlaceIn((RectTransform)itemName.transform, 24, 292, 448, 48);
        TMP_Text level = EnsureText(option.transform, "Level", stat);
        StyleText(level, "Lv. 2 → 3", 30, "SemiBold");
        PlaceIn((RectTransform)level.transform, 24, 344, 448, 40);
        TMP_Text description = EnsureText(option.transform, "Description", stat);
        StyleText(description, "Damage", 28, "Medium");
        PlaceIn((RectTransform)description.transform, 24, 460, 448, 48);
        // A new weapon's description replaces the attribute name and may be longer than one line
        description.textWrappingMode = TextWrappingModes.Normal;
        description.enableAutoSizing = true;
        description.fontSizeMin = 18f;
        description.fontSizeMax = 28f;

        Image pick = EnsureImage(option.transform, "Pick", SiblingFor(option.transform, "Pick"), "button_primary",
            Image.Type.Sliced);
        pick.pixelsPerUnitMultiplier = pick.sprite != null ? pick.sprite.rect.height / 48f : 1f;
        PlaceIn(pick.rectTransform, 24, 516, 448, 48);
        TMP_Text pickLabel = EnsureText(pick.transform, "Label", stat);
        StyleText(pickLabel, "PICK", 24);
        Stretch((RectTransform)pickLabel.transform);

        // The tape stays on top of the card content
        Undo.RecordObject(tape.transform, "Tape order");
        tape.transform.SetAsLastSibling();

        data.FindProperty("_tag").objectReferenceValue = tag;
        data.FindProperty("_name").objectReferenceValue = itemName;
        data.FindProperty("_level").objectReferenceValue = level;
        data.FindProperty("_description").objectReferenceValue = description;
        data.FindProperty("_icon").objectReferenceValue = icon;
        data.FindProperty("_icons").objectReferenceValue = icons;
        data.ApplyModifiedProperties();
    }

    // Item ID → icon table shared by the Level Up cards and the Game Over build row
    static BuildIconCatalog EnsureIconCatalog()
    {
        const string path = "Assets/06Art/UI/Icons/BuildIconCatalog.asset";
        BuildIconCatalog catalog = AssetDatabase.LoadAssetAtPath<BuildIconCatalog>(path);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<BuildIconCatalog>();
            AssetDatabase.CreateAsset(catalog, path);
        }
        string[] ids =
        {
            "main", "W01", "W02", "W03", "W04", "W05", "W06",
            "T01", "T02", "T03", "T04", "T05", "T06", "T07", "T08", "T09", "T10", "T11", "T12",
        };
        SerializedObject data = new SerializedObject(catalog);
        SerializedProperty entries = data.FindProperty("_entries");
        entries.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; i++)
        {
            SerializedProperty entry = entries.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("Id").stringValue = ids[i];
            string sprite = i < 7 ? $"Icons/Weapon/weapon_icon_W{i:00}" : $"Icons/Sticker/sticker_icon_{ids[i]}";
            entry.FindPropertyRelative("Icon").objectReferenceValue = LoadSprite(sprite);
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        return catalog;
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

        SetBar(expFill, "bar_fill_exp", 48, 24, 1824, 28, "TC");
        SetBar(hpFill, "bar_fill_hp", 48, 76, 400, 52, "TL");
        if (hpText != null)
        {
            StyleText(hpText, hpText.text, 28);
            Stretch((RectTransform)hpText.transform);
            Undo.RecordObject(hpText.transform, "HP text order");
            hpText.transform.SetAsLastSibling();
        }
        if (waveText != null)
        {
            StyleText(waveText, "WAVE 1", 48);
            Place((RectTransform)waveText.transform, 760, 76, 400, 64, "TC");
        }

        StarText star = FindStarText();
        if (star != null)
        {
            BuildStarPanel(star);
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
        if (hud == null || waveText == null)
        {
            return;
        }

        TMP_Text level = EnsureText(hud, "Level", waveText);
        StyleText(level, "LEVEL 1", 32);
        level.alignment = TextAlignmentOptions.Left;
        Place((RectTransform)level.transform, 48, 140, 400, 48, "TL");
        TMP_Text timer = EnsureText(hud, "Timer", waveText);
        StyleText(timer, "00:00", 32, "SemiBold");
        Place((RectTransform)timer.transform, 760, 144, 400, 48, "TC");
        data.FindProperty("_levelText").objectReferenceValue = level;
        data.FindProperty("_timerText").objectReferenceValue = timer;
        data.ApplyModifiedProperties();

        BuildBuildRows(hud, waveText);
        BuildDash(hud, waveText);
    }

    // C09 star panel 1496,76,376,144 (TR): icon 0,8,96,96; progress bar 108,16,252,48 with "n / threshold" on it;
    // Powered time 108,80,252,48 (StarText shows it only while Star Power is active)
    static void BuildStarPanel(StarText star)
    {
        // Earlier runs copied the count, StarText included, into StarPowered labels; drop every copy and rebuild one
        StarText[] stars = Object.FindObjectsByType<StarText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (StarText extra in stars)
        {
            if (extra != star)
            {
                Undo.DestroyObjectImmediate(extra.gameObject);
            }
        }
        TMP_Text count = star.GetComponent<TMP_Text>();
        // After the first run the count is a child of StarProgress; the bar itself sits in the HUD canvas
        Transform parent = star.transform.parent.name == "StarProgress" ? star.transform.parent.parent
            : star.transform.parent;
        Transform existing = parent.Find("StarProgress");
        Image fill = EnsureImage(parent, "StarProgress",
            existing != null ? existing.GetSiblingIndex() : star.transform.GetSiblingIndex(), "bar_fill_star",
            Image.Type.Filled);
        SetBar(fill, "bar_fill_star", 1604, 92, 252, 48, "TR");
        fill.fillAmount = 0.6f;
        // C07 fill inset 6: on a bar this short the squashed fill caps poke out of the frame otherwise. The frame
        // (child of the fill) and the count keep the full bar rect
        Place(fill.rectTransform, 1610, 98, 240, 36, "TR");
        RectTransform frameRect = (RectTransform)fill.transform.Find("Frame");
        Undo.RecordObject(frameRect, "Star frame rect");
        frameRect.offsetMin = new Vector2(-6f, -6f);
        frameRect.offsetMax = new Vector2(6f, 6f);
        // The count lives under the fill so it always draws on top, whatever order later runs leave the HUD in
        if (star.transform.parent != fill.transform)
        {
            Undo.SetTransformParent(star.transform, fill.transform, "Star text parent");
        }
        Undo.RecordObject(star.transform, "Star text order");
        star.transform.SetAsLastSibling();
        // Reparenting keeps the world transform, and the inactive HUD canvas has a zero world scale
        star.transform.localScale = Vector3.one;
        star.transform.localRotation = Quaternion.identity;
        StyleText(count, "12 / 20", 28);
        RectTransform countRect = (RectTransform)star.transform;
        Stretch(countRect);
        countRect.offsetMin = new Vector2(-6f, -6f);
        countRect.offsetMax = new Vector2(6f, 6f);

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
            // Left of the bar: x 1496 (12 px gap), centered on the panel row y 84..180
            iconRect.anchorMin = iconRect.anchorMax = new Vector2(0f, 0.5f);
            iconRect.pivot = new Vector2(1f, 0.5f);
            iconRect.anchoredPosition = new Vector2(-12f, -16f);
            iconRect.sizeDelta = new Vector2(96f, 96f);
        }

        TMP_Text powered = EnsureText(parent, "StarPowered", count);
        StyleText(powered, "POWERED 3s", 28);
        Place((RectTransform)powered.transform, 1604, 156, 252, 48, "TR");
        Undo.RecordObject(powered.gameObject, "Star powered text");
        powered.gameObject.SetActive(false);

        SerializedObject data = new SerializedObject(star);
        data.FindProperty("_progressFill").objectReferenceValue = fill;
        data.FindProperty("_poweredText").objectReferenceValue = powered;
        data.ApplyModifiedProperties();
    }

    // UI-03 Crosshair: A10 crosshair on the world-space cursor object, about 40 px tall at rest (the controller
    // pulses 0.8x at rest, 1.2x while firing) for the scene camera's orthographic size
    static void BuildCrosshair()
    {
        CrossHairController crosshair = Object.FindFirstObjectByType<CrossHairController>(FindObjectsInactive.Include);
        Camera camera = Camera.main;
        Sprite sprite = LoadSprite("crosshair");
        if (crosshair == null || camera == null || sprite == null)
        {
            Debug.LogError("UiSkinBuilder: crosshair, main camera or crosshair sprite not found");
            return;
        }
        SpriteRenderer renderer = crosshair.GetComponent<SpriteRenderer>();
        Undo.RecordObject(renderer, "Crosshair sprite");
        renderer.sprite = sprite;
        renderer.color = Color.white;
        float targetHeight = 40f / k_RefHeight * camera.orthographicSize * 2f;
        float scale = targetHeight / (sprite.bounds.size.y * 0.8f);
        Undo.RecordObject(crosshair.transform, "Crosshair scale");
        crosshair.transform.localScale = new Vector3(scale, scale, 1f);
    }

    // The scene's original star count object; copies made by older runs of this tool are named StarPowered
    static StarText FindStarText()
    {
        StarText[] stars = Object.FindObjectsByType<StarText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (StarText star in stars)
        {
            if (star.name == "StarText")
            {
                return star;
            }
        }
        return null;
    }

    // UI-03 WeaponRow 48,208 (Main + 3 Sub) and StickerRow 48,312 (3 Sticker = Tome): C06 slots 88x88, gap 16.
    // HudBuildView fills them; icons are matched by Definition.Id (Main Weapon id "main" uses W00)
    static void BuildBuildRows(Transform hud, TMP_Text labelSource)
    {
        HudBuildView view = hud.GetComponent<HudBuildView>();
        if (view == null)
        {
            view = Undo.AddComponent<HudBuildView>(hud.gameObject);
        }
        SerializedObject data = new SerializedObject(view);
        SerializedProperty weapons = data.FindProperty("_weaponSlots");
        weapons.arraySize = 1 + 3;
        for (int i = 0; i < weapons.arraySize; i++)
        {
            Image[] parts = EnsureSlot(hud, "WeaponSlot" + i, 48 + 104 * i, 208, labelSource);
            SetSlot(weapons.GetArrayElementAtIndex(i), parts);
        }
        SerializedProperty stickers = data.FindProperty("_stickerSlots");
        stickers.arraySize = 3;
        for (int i = 0; i < stickers.arraySize; i++)
        {
            Image[] parts = EnsureSlot(hud, "StickerSlot" + i, 48 + 104 * i, 312, labelSource);
            SetSlot(stickers.GetArrayElementAtIndex(i), parts);
        }
        data.FindProperty("_weaponFrame").objectReferenceValue = LoadSprite("slot_weapon");
        data.FindProperty("_stickerFrame").objectReferenceValue = LoadSprite("slot_sticker");
        data.FindProperty("_emptyFrame").objectReferenceValue = LoadSprite("slot_empty");

        string[] weaponIds = { "main", "W01", "W02", "W03", "W04", "W05", "W06" };
        SerializedProperty weaponIcons = data.FindProperty("_weaponIcons");
        weaponIcons.arraySize = weaponIds.Length;
        for (int i = 0; i < weaponIds.Length; i++)
        {
            SerializedProperty entry = weaponIcons.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("Id").stringValue = weaponIds[i];
            entry.FindPropertyRelative("Icon").objectReferenceValue = LoadSprite($"Icons/Weapon/weapon_icon_W{i:00}");
        }
        SerializedProperty stickerIcons = data.FindProperty("_stickerIcons");
        stickerIcons.arraySize = 12;
        for (int i = 0; i < 12; i++)
        {
            SerializedProperty entry = stickerIcons.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("Id").stringValue = $"T{i + 1:00}";
            entry.FindPropertyRelative("Icon").objectReferenceValue =
                LoadSprite($"Icons/Sticker/sticker_icon_T{i + 1:00}");
        }
        data.ApplyModifiedProperties();
    }

    // C06 build slot 88x88: frame full, icon 10,10,68,68, Powered outline as its own layer, level badge 30x28
    // bottom right. Shown empty until HudBuildView binds a build
    static Image[] EnsureSlot(Transform hud, string name, float x, float y, TMP_Text labelSource,
        string anchor = "TL")
    {
        Transform existing = hud.Find(name);
        Image frame = EnsureImage(hud, name, existing != null ? existing.GetSiblingIndex() : hud.childCount,
            "slot_empty");
        Place(frame.rectTransform, x, y, 88, 88, anchor);
        Image icon = EnsureImage(frame.transform, "Icon", 0, "Icons/Weapon/weapon_icon_W00");
        icon.preserveAspect = true;
        icon.enabled = false;
        PlaceIn(icon.rectTransform, 10, 10, 68, 68);
        Image powered = EnsureImage(frame.transform, "Powered", 1, "powered_outline");
        PlaceIn(powered.rectTransform, -12, -12, 112, 112);
        Undo.RecordObject(powered.gameObject, "Slot powered");
        powered.gameObject.SetActive(false);
        Image badge = EnsureImage(frame.transform, "Badge", 2, "badge_level");
        PlaceIn(badge.rectTransform, 62, 64, 30, 28);
        Undo.RecordObject(badge.gameObject, "Slot badge");
        badge.gameObject.SetActive(false);
        TMP_Text level = EnsureText(badge.transform, "Level", labelSource);
        StyleText(level, "1", 20);
        Stretch((RectTransform)level.transform);
        return new[] { frame, icon, powered, badge };
    }

    static void SetSlot(SerializedProperty slot, Image[] parts)
    {
        slot.FindPropertyRelative("Frame").objectReferenceValue = parts[0];
        slot.FindPropertyRelative("Icon").objectReferenceValue = parts[1];
        slot.FindPropertyRelative("Powered").objectReferenceValue = parts[2].gameObject;
        slot.FindPropertyRelative("Badge").objectReferenceValue = parts[3].gameObject;
        TMP_Text level = parts[3].transform.Find("Level").GetComponent<TMP_Text>();
        slot.FindPropertyRelative("Level").objectReferenceValue = level;
    }

    // C10 Dash 1696,792,176,200 (BR): cream ring with the blue ring filling over it, empty tanks 32,32,112,112 with
    // the full tanks filling up over them, label 0,176,176,24. HudDashView drives both fills from the cooldown
    static void BuildDash(Transform hud, TMP_Text labelSource)
    {
        Transform existing = hud.Find("Dash");
        Image root = EnsureImage(hud, "Dash", existing != null ? existing.GetSiblingIndex() : hud.childCount,
            "radial_frame");
        Place(root.rectTransform, 1696, 792, 176, 176, "BR");
        Image ring = EnsureImage(root.transform, "RingFill", 0, "radial_fill", Image.Type.Filled);
        ring.fillMethod = Image.FillMethod.Radial360;
        ring.fillOrigin = (int)Image.Origin360.Top;
        ring.fillClockwise = true;
        PlaceIn(ring.rectTransform, 0, 0, 176, 176);
        Image tank = EnsureImage(root.transform, "Tank", 1, "jetpack_empty");
        PlaceIn(tank.rectTransform, 32, 32, 112, 112);
        Image tankFill = EnsureImage(root.transform, "TankFill", 2, "jetpack_fill", Image.Type.Filled);
        tankFill.fillMethod = Image.FillMethod.Vertical;
        tankFill.fillOrigin = (int)Image.OriginVertical.Bottom;
        PlaceIn(tankFill.rectTransform, 32, 32, 112, 112);
        TMP_Text label = EnsureText(root.transform, "Label", labelSource);
        StyleText(label, "DASH  E", 22);
        PlaceIn((RectTransform)label.transform, 0, 176, 176, 24);

        HudDashView view = root.GetComponent<HudDashView>();
        if (view == null)
        {
            view = Undo.AddComponent<HudDashView>(root.gameObject);
        }
        SerializedObject data = new SerializedObject(view);
        data.FindProperty("_ring").objectReferenceValue = ring;
        data.FindProperty("_tankFill").objectReferenceValue = tankFill;
        data.FindProperty("_label").objectReferenceValue = label;
        data.ApplyModifiedProperties();
    }

    // Bar = back (bar_empty, sibling behind) + fill (horizontal Filled, driven by UIManager) + frame on top
    static void SetBar(Image fill, string fillSprite, float x, float y, float w, float h, string anchor)
    {
        if (fill == null)
        {
            return;
        }
        Transform parent = fill.transform.parent;
        Image back = EnsureImage(parent, fill.name + "Back", fill.transform.GetSiblingIndex(), "bar_empty", Image.Type.Sliced);
        Place(back.rectTransform, x, y, w, h, anchor);
        // Keep the fill right after its back, also when the tool runs again
        Undo.RecordObject(fill.transform, "Bar order");
        fill.transform.SetSiblingIndex(back.transform.GetSiblingIndex() + 1);

        Undo.RecordObject(fill, "Bar fill");
        fill.sprite = LoadSprite(fillSprite);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.color = Color.white;
        Place((RectTransform)fill.transform, x, y, w, h, anchor);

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
        float x, float y, float w, float h, string anchor = "C", bool isTagAtBottom = false)
    {
        Button button = EnsureButtonCopy(root, template, name);
        SetButton(button, "button_secondary", text, x, y, w, h, anchor);
        Undo.RecordObject(button, "Coming soon");
        button.interactable = false;

        Image tape = EnsureImage(button.transform, "ComingSoon", button.transform.childCount, "card_tape");
        RectTransform tapeRect = tape.rectTransform;
        Undo.RecordObject(tapeRect, "Coming soon tag");
        tapeRect.anchorMin = tapeRect.anchorMax = new Vector2(1f, isTagAtBottom ? 0f : 1f);
        tapeRect.pivot = new Vector2(1f, 0.5f);
        // A bottom tag sits lower so it does not cover the label
        tapeRect.anchoredPosition = new Vector2(12f, isTagAtBottom ? -14f : 0f);
        tapeRect.sizeDelta = new Vector2(240f, 72f);
        tapeRect.localEulerAngles = new Vector3(0f, 0f, -6f);
        TMP_Text label = EnsureText(tape.transform, "Label", button);
        if (label != null)
        {
            StyleText(label, "COMING SOON", 18);
            Stretch((RectTransform)label.transform);
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Overflow;
        }
        return button;
    }

    // Copy of a scene button without its persistent listeners or Coming soon tag; reused when it already exists
    static Button EnsureButtonCopy(Transform root, Button template, string name)
    {
        Transform existing = root.Find(name);
        if (existing != null)
        {
            return existing.GetComponent<Button>();
        }
        GameObject copy = Object.Instantiate(template.gameObject, root);
        copy.name = name;
        Undo.RegisterCreatedObjectUndo(copy, "Create " + name);
        Button button = copy.GetComponent<Button>();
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
        return button;
    }

    // Keeps an existing child where it is so reruns do not reorder the hierarchy; new children go last
    static int SiblingFor(Transform parent, string name)
    {
        Transform existing = parent.Find(name);
        return existing != null ? existing.GetSiblingIndex() : parent.childCount;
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
        return source != null ? EnsureText(parent, name, source) : null;
    }

    static TMP_Text EnsureText(Transform parent, string name, TMP_Text source)
    {
        Transform existing = parent.Find(name);
        if (existing != null)
        {
            return existing.GetComponent<TMP_Text>();
        }
        GameObject copy = Object.Instantiate(source.gameObject, parent);
        copy.name = name;
        Undo.RegisterCreatedObjectUndo(copy, "Create " + name);
        copy.transform.SetAsLastSibling();
        // A label copied from a decorated text (the star count has its icon as a child and a StarText) must not bring
        // them along: an extra StarText would also listen to the star event and rewrite this label
        for (int i = copy.transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(copy.transform.GetChild(i).gameObject);
        }
        foreach (MonoBehaviour behaviour in copy.GetComponents<MonoBehaviour>())
        {
            if (behaviour is not TMP_Text)
            {
                Object.DestroyImmediate(behaviour);
            }
        }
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
        image.pixelsPerUnitMultiplier = k_PanelEdgeScale;
        Place((RectTransform)target, x, y, w, h);
    }

    static void SetTitle(Transform target, string text, float x, float y, float w, float h, string anchor = "C")
    {
        if (target == null)
        {
            return;
        }
        TMP_Text label = target.GetComponent<TMP_Text>();
        StyleText(label, text, 64);
        Place((RectTransform)target, x, y, w, h, anchor);
    }

    static void SetButton(Button button, string sprite, string text, float x, float y, float w, float h,
        string anchor = "C")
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
        // Scale the outline with the button height (source art is 128 px tall) so short buttons keep the same
        // stroke instead of Unity squashing the borders
        image.pixelsPerUnitMultiplier = image.sprite != null ? image.sprite.rect.height / h : 1f;
        Undo.RecordObject(button, "Button tint");
        // Old buttons used Sprite Swap with the old pack's hover / pressed sprites; the new skin has one sprite and
        // tints it per state until hover art and tweens exist (UI-Design C01, U08)
        button.transition = Selectable.Transition.ColorTint;
        button.spriteState = default;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.96f, 0.86f);
        colors.pressedColor = new Color(0.86f, 0.82f, 0.74f);
        colors.disabledColor = new Color(1f, 1f, 1f, 0.5f);
        button.colors = colors;
        Place((RectTransform)button.transform, x, y, w, h, anchor);

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
        {
            label = CreateLabelFrom(button.transform);
        }
        if (label != null)
        {
            StyleText(label, text, Mathf.Min(40f, h * 0.42f));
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
            StyleText(label, text, 36, "SemiBold");
            label.alignment = TextAlignmentOptions.Left;
        }
        Place((RectTransform)labelTransform, x, y, 480, 40);

        RectTransform sliderRect = (RectTransform)slider.transform;
        Undo.RecordObject(sliderRect, "Slider rect");
        sliderRect.anchorMin = sliderRect.anchorMax = new Vector2(0f, 1f);
        sliderRect.pivot = new Vector2(0f, 1f);
        sliderRect.anchoredPosition = new Vector2(0f, -52f);
        sliderRect.sizeDelta = new Vector2(720f, 32f);

        SetSliderImage(slider.transform.Find("Background"), "slider_track", Image.Type.Sliced);
        SetSliderImage(slider.fillRect, "slider_fill", Image.Type.Sliced);
        if (slider.handleRect != null)
        {
            Image handle = SetSliderImage(slider.handleRect, "slider_thumb", Image.Type.Simple);
            handle.preserveAspect = true;
            Undo.RecordObject(slider.handleRect, "Thumb size");
            slider.handleRect.sizeDelta = new Vector2(56f, 24f);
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

    static readonly Dictionary<string, TMP_FontAsset> s_Fonts = new();

    // Creates Mali-<weight> SDF.asset next to the TTF on first use; dynamic atlas, so any later glyph is added on demand
    static TMP_FontAsset MaliFont(string weight)
    {
        if (s_Fonts.TryGetValue(weight, out TMP_FontAsset cached) && cached != null)
        {
            return cached;
        }
        string assetPath = $"{k_FontDir}Mali-{weight} SDF.asset";
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (fontAsset == null)
        {
            Font font = AssetDatabase.LoadAssetAtPath<Font>($"{k_FontDir}Mali-{weight}.ttf");
            if (font == null)
            {
                Debug.LogError($"UiSkinBuilder: Mali-{weight}.ttf missing in {k_FontDir}");
                return null;
            }
            fontAsset = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024);
            fontAsset.name = $"Mali-{weight} SDF";
            AssetDatabase.CreateAsset(fontAsset, assetPath);
            fontAsset.atlasTextures[0].name = fontAsset.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
            fontAsset.material.name = fontAsset.name + " Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }
        // A -nographics run left the glyph table empty; fill it whenever it is (needs a run with graphics)
        if (fontAsset.glyphTable.Count == 0)
        {
            fontAsset.TryAddCharacters(" !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~·→", out _);
            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
        }
        s_Fonts[weight] = fontAsset;
        return fontAsset;
    }

    // weight: Bold for titles and buttons, SemiBold for labels and values, Medium for hints (UI-Design §2.2)
    static void StyleText(TMP_Text label, string text, float size, string weight = "Bold")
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
        // Old texts carry large negative margins and colored styles from the default style sheet, which push the
        // text off its rect (the Pause title ended up behind the buttons) and recolor it
        label.margin = Vector4.zero;
        label.textStyle = TMP_Style.NormalStyle;
        TMP_FontAsset font = MaliFont(weight);
        if (font != null)
        {
            label.font = font;
            label.fontSharedMaterial = font.material;
        }
    }
    #endregion

    #region Layout
    // UI-Design rects are top-left based in a 1920x1080 reference; children of the full-screen hub canvas
    // anchor is the UI-Design anchor column (TL, TC, TR, BL, BC, BR, C): the element keeps its distance to that
    // screen point on other aspect ratios instead of drifting with the center
    static void Place(RectTransform rect, float x, float y, float w, float h, string anchor = "C")
    {
        Vector2 point = AnchorPoint(anchor);
        Undo.RecordObject(rect, "Place");
        rect.anchorMin = rect.anchorMax = point;
        rect.pivot = point;
        float pivotX = x + point.x * w;
        float pivotY = k_RefHeight - y - h + point.y * h;
        rect.anchoredPosition = new Vector2(pivotX - point.x * k_RefWidth, pivotY - point.y * k_RefHeight);
        rect.sizeDelta = new Vector2(w, h);
    }

    // Top-left based rect inside a fixed-size parent (slot, dash), anchored to the parent's top-left corner
    static void PlaceIn(RectTransform rect, float x, float y, float w, float h)
    {
        Undo.RecordObject(rect, "Place in parent");
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);
    }

    static Vector2 AnchorPoint(string anchor)
    {
        switch (anchor)
        {
            case "TL": return new Vector2(0f, 1f);
            case "TC": return new Vector2(0.5f, 1f);
            case "TR": return new Vector2(1f, 1f);
            case "BL": return new Vector2(0f, 0f);
            case "BC": return new Vector2(0.5f, 0f);
            case "BR": return new Vector2(1f, 0f);
            case "C": return new Vector2(0.5f, 0.5f);
            default:
                Debug.LogWarning($"UiSkinBuilder: unknown anchor '{anchor}', using center");
                return new Vector2(0.5f, 0.5f);
        }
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
