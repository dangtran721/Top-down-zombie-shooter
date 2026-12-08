using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Editor-only review tool: renders every UI screen of NewScene to PNG at several aspect ratios so layouts can be
// checked without opening the Editor. It switches the canvases to a temporary camera in memory only and never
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
            foreach (Vector2Int size in k_Sizes)
            {
                string file = Path.Combine(dir, $"{pair.Key}_{size.x}x{size.y}.png");
                Render(camera, canvas, size, file);
            }
            canvas.gameObject.SetActive(false);
        }
        Object.DestroyImmediate(cameraObject);
        Debug.Log($"UiScreenshots: {screens.Count} screens x {k_Sizes.Length} sizes written to {Path.GetFullPath(dir)}");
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
