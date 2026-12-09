using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Editor-only review tool: renders every UI screen of NewScene to PNG at several aspect ratios, plus hover / pressed
// button states, sample gameplay values and the world HP bars, so layouts and effects can be
// checked without opening the Editor. Sample values exist only in memory for the capture. It switches the canvases to a temporary camera in memory only and never
// saves the scene. Needs graphics (no -nographics):
//   Unity -batchmode -projectPath <project> -executeMethod UiScreenshots.CaptureBatch -quit -logFile <log> [-uiShotDir <dir>]
public static class UiScreenshots
{
    const string k_ScenePath = "Assets/Scenes/NewScene.unity";
    const string k_DefaultDir = "Temp/UiShots";

    static readonly Vector2Int[] k_Sizes =
    {
        new Vector2Int(1920, 1080),
        new Vector2Int(1920, 1200),
        new Vector2Int(1600, 1200),
        new Vector2Int(2560, 1080),
    };

    public static void CaptureBatch()
    {
        string dir = ReadArgument("-uiShotDir") ?? k_DefaultDir;
        EditorSceneManager.OpenScene(k_ScenePath);
        Capture(dir);
    }

    [MenuItem("INK PANIC/UI/Capture UI Screenshots")]
    static void CaptureFromMenu()
    {
        if (EditorSceneManager.GetActiveScene().isDirty
            && !EditorUtility.DisplayDialog("Capture UI screenshots",
                "The open scene has unsaved changes; capturing reloads it from disk. Continue?", "Continue", "Cancel"))
        {
            return;
        }
        EditorSceneManager.OpenScene(k_ScenePath);
        Capture(k_DefaultDir);
        // Reload so the temporary camera settings never reach the saved scene
        EditorSceneManager.OpenScene(k_ScenePath);
        EditorUtility.RevealInFinder(k_DefaultDir);
    }

    static void Capture(string dir)
    {
        Directory.CreateDirectory(dir);
        Dictionary<string, Canvas> screens = CollectScreens();
        GameObject cameraObject = new GameObject("UiShotCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.45f, 0.5f, 0.45f, 1f);
        camera.cullingMask = 1 << 5;

        foreach (Canvas canvas in screens.Values)
        {
            canvas.gameObject.SetActive(false);
        }
        foreach (KeyValuePair<string, Canvas> pair in screens)
        {
            Canvas canvas = pair.Value;
            canvas.gameObject.SetActive(true);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            ApplySampleData(pair.Key, canvas);
            ApplyButtonState(canvas, ButtonState.Normal);
            foreach (Vector2Int size in k_Sizes)
            {
                string file = Path.Combine(dir, $"{pair.Key}_{size.x}x{size.y}.png");
                Render(camera, canvas, size, file);
            }
            Vector2Int reference = k_Sizes[0];
            ApplyButtonState(canvas, ButtonState.Hover);
            Render(camera, canvas, reference, Path.Combine(dir, $"{pair.Key}_hover.png"));
            ApplyButtonState(canvas, ButtonState.Pressed);
            Render(camera, canvas, reference, Path.Combine(dir, $"{pair.Key}_pressed.png"));
            ApplyButtonState(canvas, ButtonState.Normal);
            canvas.gameObject.SetActive(false);
        }
        CaptureWorldHpBars(camera, dir);
        Object.DestroyImmediate(cameraObject);
        Debug.Log($"UiScreenshots: {screens.Count} screens x {k_Sizes.Length} sizes written to {Path.GetFullPath(dir)}");
    }

    enum ButtonState
    {
        Normal,
        Hover,
        Pressed,
    }

    // Edit mode does not run the Selectable transitions, so tint every button the way Color Tint would at runtime:
    // non-interactable buttons always show the disabled color
    static void ApplyButtonState(Canvas canvas, ButtonState state)
    {
        foreach (Selectable selectable in canvas.GetComponentsInChildren<Selectable>(true))
        {
            if (selectable.targetGraphic == null || selectable.transition != Selectable.Transition.ColorTint)
            {
                continue;
            }
            ColorBlock colors = selectable.colors;
            Color tint = !selectable.interactable ? colors.disabledColor
                : state == ButtonState.Hover ? colors.highlightedColor
                : state == ButtonState.Pressed ? colors.pressedColor
                : colors.normalColor;
            selectable.targetGraphic.canvasRenderer.SetColor(tint * colors.colorMultiplier);
        }
    }

    // Values the screens show while playing; the scene itself is never saved
    static void ApplySampleData(string screen, Canvas canvas)
    {
        switch (screen)
        {
            case "InGameHub":
                UIManager manager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
                if (manager == null)
                {
                    return;
                }
                SerializedObject hud = new SerializedObject(manager);
                SetFill(hud, "_hpBarImage", 0.64f);
                SetFill(hud, "_expBarImage", 0.4f);
                SetText(hud, "_hpBarText", "64/100");
                SetText(hud, "_waveCoutingText", "WAVE 3");
                SetText(hud, "_levelText", "LEVEL 5");
                SetText(hud, "_timerText", "02:48");
                StarText star = Object.FindFirstObjectByType<StarText>(FindObjectsInactive.Include);
                if (star != null)
                {
                    star.GetComponent<TMP_Text>().text = "12 / 20";
                    SetFill(new SerializedObject(star), "_progressFill", 0.6f);
                }
                HudBuildView build = canvas.GetComponentInChildren<HudBuildView>(true);
                if (build != null)
                {
                    ApplySampleBuild(new SerializedObject(build));
                }
                break;
            case "LevelPopUp":
                // Through UpgradeOption.Bind so the capture shows what the view really writes
                UpgradeChoice[] choices =
                {
                    new UpgradeChoice(UpgradeCategory.NewWeapon, "W01", "Splash Boomerang", 0, false, default, 0f, 0f,
                        false, "Throws a water boomerang that comes back", null, null, default),
                    new UpgradeChoice(UpgradeCategory.WeaponUpgrade, "main", "Water Gun", 2, true, StatType.Damage,
                        10f, 12.5f, false, "", null, null, default),
                    new UpgradeChoice(UpgradeCategory.NewTome, "T02", "Attack Speed Sticker", 0, true,
                        StatType.AttackSpeed, 0f, 0.08f, true, "", null, null, default),
                };
                UpgradeOption[] options = canvas.GetComponentsInChildren<UpgradeOption>(true);
                for (int i = 0; i < options.Length && i < choices.Length; i++)
                {
                    options[i].Bind(choices[i], i, null);
                }
                LevelPopUp popUp = canvas.GetComponentInChildren<LevelPopUp>(true);
                if (popUp != null)
                {
                    SetText(new SerializedObject(popUp), "_levelText", "LEVEL 5 → 6");
                }
                break;
            case "GameOver":
                GameOver gameOver = Object.FindFirstObjectByType<GameOver>(FindObjectsInactive.Include);
                if (gameOver == null)
                {
                    return;
                }
                RunResult result = new RunResult
                {
                    Wave = 12,
                    SurvivalSeconds = 522f,
                    Kills = 248,
                    PlayerLevel = 16,
                    Build = new FinalBuild
                    {
                        Main = new BuildEntry("main", 5),
                        Subs = new[] { new BuildEntry("W01", 3), new BuildEntry("W03", 1) },
                        Tomes = new[] { new BuildEntry("T01", 2) },
                    },
                };
                Invoke(gameOver, "ShowResult", result);
                Invoke(gameOver, "ShowSubmitStatus",
                    new SubmitStatus { State = SubmitState.Submitted, Rank = 3 });
                break;
            case "Settings":
                float[] volumes = { 0.8f, 0.6f, 0.7f };
                string[] valueFields = { "_masterValue", "_musicValue", "_sfxValue" };
                Slider[] sliders = canvas.GetComponentsInChildren<Slider>(true);
                Settings01 settings = Object.FindFirstObjectByType<Settings01>(FindObjectsInactive.Include);
                for (int i = 0; i < sliders.Length && i < volumes.Length; i++)
                {
                    sliders[i].SetValueWithoutNotify(volumes[i]);
                    if (settings != null)
                    {
                        SetText(new SerializedObject(settings), valueFields[i], $"{volumes[i] * 100f:0}%");
                    }
                }
                break;
        }
    }

    // Main Water Gun Lv 3 and Splash Boomerang Lv 1 (Powered), one Damage Sticker Lv 2; the other slots stay empty
    static void ApplySampleBuild(SerializedObject data)
    {
        SampleSlot(data, "_weaponSlots", 0, "_weaponFrame", "_weaponIcons", 0, 3, false);
        SampleSlot(data, "_weaponSlots", 1, "_weaponFrame", "_weaponIcons", 1, 1, true);
        SampleSlot(data, "_stickerSlots", 0, "_stickerFrame", "_stickerIcons", 0, 2, false);
    }

    static void SampleSlot(SerializedObject data, string slots, int index, string frame, string icons, int icon,
        int level, bool isPowered)
    {
        SerializedProperty slot = data.FindProperty(slots).GetArrayElementAtIndex(index);
        Image frameImage = (Image)slot.FindPropertyRelative("Frame").objectReferenceValue;
        frameImage.sprite = (Sprite)data.FindProperty(frame).objectReferenceValue;
        Image iconImage = (Image)slot.FindPropertyRelative("Icon").objectReferenceValue;
        iconImage.sprite = (Sprite)data.FindProperty(icons).GetArrayElementAtIndex(icon)
            .FindPropertyRelative("Icon").objectReferenceValue;
        iconImage.enabled = true;
        ((GameObject)slot.FindPropertyRelative("Badge").objectReferenceValue).SetActive(true);
        ((TMP_Text)slot.FindPropertyRelative("Level").objectReferenceValue).text = level.ToString();
        ((GameObject)slot.FindPropertyRelative("Powered").objectReferenceValue).SetActive(isPowered);
    }

    // Private view methods, called the way the game calls them
    static void Invoke(object target, string method, object argument)
    {
        System.Reflection.MethodInfo info = target.GetType().GetMethod(method,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        info.Invoke(target, new[] { argument });
    }

    static void SetFill(SerializedObject data, string field, float amount)
    {
        Image image = data.FindProperty(field).objectReferenceValue as Image;
        if (image != null)
        {
            image.fillAmount = amount;
        }
    }

    static void SetText(SerializedObject data, string field, string text)
    {
        TMP_Text label = data.FindProperty(field).objectReferenceValue as TMP_Text;
        if (label != null)
        {
            label.text = text;
        }
    }

    // HpBar and MiniBossHPBar prefabs on a temporary world canvas at 64 % HP
    static void CaptureWorldHpBars(Camera camera, string dir)
    {
        GameObject canvasObject = new GameObject("HpBarShotCanvas", typeof(RectTransform), typeof(Canvas));
        canvasObject.layer = 5;
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        string[] paths = { "Assets/01Prefaps/HpBar.prefab", "Assets/01Prefaps/MiniBossHPBar.prefab" };
        for (int i = 0; i < paths.Length; i++)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]);
            if (prefab == null)
            {
                continue;
            }
            GameObject bar = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvasObject.transform);
            bar.transform.localPosition = new Vector3(0f, 0.6f - i * 0.6f, 0f);
            foreach (Transform child in bar.GetComponentsInChildren<Transform>(true))
            {
                child.gameObject.layer = 5;
            }
            HpBar fill = bar.GetComponentInChildren<HpBar>(true);
            if (fill != null)
            {
                fill.GetComponent<Image>().fillAmount = 0.64f;
            }
        }
        camera.orthographicSize = 1f;
        camera.transform.position = new Vector3(0f, 0.3f, -10f);
        Canvas.ForceUpdateCanvases();
        RenderCamera(camera, new Vector2Int(1200, 900), Path.Combine(dir, "EnemyHpBars_world.png"));
        Object.DestroyImmediate(canvasObject);
    }

    static void RenderCamera(Camera camera, Vector2Int size, string file)
    {
        RenderTexture target = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        Texture2D image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
        image.Apply();
        File.WriteAllBytes(file, image.EncodeToPNG());
        RenderTexture.active = previous;
        camera.targetTexture = null;
        Object.DestroyImmediate(image);
        Object.DestroyImmediate(target);
    }

    static void Render(Camera camera, Canvas canvas, Vector2Int size, string file)
    {
        RenderTexture target = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32);
        camera.targetTexture = target;
        // Re-run the scaler and layout for the new target size
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.enabled = false;
            scaler.enabled = true;
        }
        Canvas.ForceUpdateCanvases();
        camera.Render();

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        Texture2D image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
        image.Apply();
        File.WriteAllBytes(file, image.EncodeToPNG());
        RenderTexture.active = previous;

        camera.targetTexture = null;
        Object.DestroyImmediate(image);
        Object.DestroyImmediate(target);
    }

    // UI states from UIStateMain plus the HUD canvas owned by UIManager
    static Dictionary<string, Canvas> CollectScreens()
    {
        Dictionary<string, Canvas> screens = new Dictionary<string, Canvas>();
        UIStateMain stateMain = Object.FindFirstObjectByType<UIStateMain>(FindObjectsInactive.Include);
        if (stateMain != null)
        {
            SerializedProperty entries = new SerializedObject(stateMain).FindProperty("_entries");
            for (int i = 0; i < entries.arraySize; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                GameObject hub = entry.FindPropertyRelative("Hub").objectReferenceValue as GameObject;
                string name = ((UIState)entry.FindPropertyRelative("state").intValue).ToString();
                Canvas canvas = hub != null ? hub.GetComponent<Canvas>() : null;
                if (canvas != null && !screens.ContainsValue(canvas))
                {
                    screens[name] = canvas;
                }
            }
        }
        UIManager manager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
        if (manager != null)
        {
            GameObject hud = new SerializedObject(manager).FindProperty("_canVasHUB").objectReferenceValue as GameObject;
            Canvas canvas = hud != null ? hud.GetComponent<Canvas>() : null;
            if (canvas != null)
            {
                screens["InGameHub"] = canvas;
            }
        }
        return screens;
    }

    static string ReadArgument(string name)
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name)
            {
                return args[i + 1];
            }
        }
        return null;
    }
}
