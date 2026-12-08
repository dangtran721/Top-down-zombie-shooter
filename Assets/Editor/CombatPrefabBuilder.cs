using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Editor-only tool: builds the static combat prefabs and the CombatPrefabLibrary asset that runtime code loads,
// reusing sprites already in the project (no new art). Safe to run again: it overwrites its own outputs only.
//   Unity -batchmode -projectPath <project> -executeMethod CombatPrefabBuilder.BuildBatch -quit -logFile <log>
public static class CombatPrefabBuilder
{
    const string k_PrefabDir = "Assets/01Prefaps/Combat";
    const string k_LibraryPath = "Assets/Resources/CombatPrefabLibrary.asset";
    // Placeholder look for W05 until its own art exists (docs/Asset-Manifest.md)
    const string k_ErasingHandSprite = "Assets/kenney_simpleSpace/PNG/Default/icon_crossLarge.png";
    // Above ground and enemies, below world-space UI (same layer as other weapon placeholders)
    const int k_SortingOrder = 6;
    const float k_ErasingHandScale = 0.6f;
    // Unity's built-in round sprite, tinted, until W06 has its own art (docs/Asset-Manifest.md)
    const string k_RoundSprite = "UI/Skin/Knob.psd";
    static readonly Color s_WaterBalloonTint = new(0.3f, 0.6f, 1f);
    // World diameter of the balloon (same as the old Bomb placeholder)
    const float k_WaterBalloonDiameter = 0.45f;

    [MenuItem("INK PANIC/Combat/Build Combat Prefabs")]
    public static void Build()
    {
        Directory.CreateDirectory(k_PrefabDir);
        Directory.CreateDirectory(Path.GetDirectoryName(k_LibraryPath));
        ErasingHand erasingHand = BuildErasingHand();
        WaterBalloon waterBalloon = BuildWaterBalloon();

        CombatPrefabLibrary library = AssetDatabase.LoadAssetAtPath<CombatPrefabLibrary>(k_LibraryPath);
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<CombatPrefabLibrary>();
            AssetDatabase.CreateAsset(library, k_LibraryPath);
        }
        SerializedObject serialized = new(library);
        serialized.FindProperty("_erasingHand").objectReferenceValue = erasingHand;
        serialized.FindProperty("_waterBalloon").objectReferenceValue = waterBalloon;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        Debug.Log("[CombatPrefabBuilder] Built " + k_LibraryPath);
    }

    public static void BuildBatch()
    {
        Build();
    }

    static ErasingHand BuildErasingHand()
    {
        Sprite sprite = LoadSprite(k_ErasingHandSprite);
        GameObject root = new("ErasingHand");
        try
        {
            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = k_SortingOrder;
            root.transform.localScale = Vector3.one * k_ErasingHandScale;
            root.AddComponent<ErasingHand>();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, k_PrefabDir + "/ErasingHand.prefab");
            return prefab.GetComponent<ErasingHand>();
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }

    static WaterBalloon BuildWaterBalloon()
    {
        Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(k_RoundSprite);
        if (sprite == null) Debug.LogError("[CombatPrefabBuilder] No built-in sprite " + k_RoundSprite);
        GameObject root = new("WaterBalloon");
        try
        {
            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = s_WaterBalloonTint;
            renderer.sortingOrder = k_SortingOrder;
            float spriteSize = sprite != null ? sprite.bounds.size.x : 1f;
            root.transform.localScale = Vector3.one * (k_WaterBalloonDiameter / spriteSize);
            root.AddComponent<WaterBalloon>();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, k_PrefabDir + "/WaterBalloon.prefab");
            return prefab.GetComponent<WaterBalloon>();
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }

    static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        if (sprite == null) Debug.LogError("[CombatPrefabBuilder] No sprite at " + path);
        return sprite;
    }
}
