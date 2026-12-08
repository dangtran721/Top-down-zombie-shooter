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

    [MenuItem("INK PANIC/Combat/Build Combat Prefabs")]
    public static void Build()
    {
        Directory.CreateDirectory(k_PrefabDir);
        Directory.CreateDirectory(Path.GetDirectoryName(k_LibraryPath));
        ErasingHand erasingHand = BuildErasingHand();

        CombatPrefabLibrary library = AssetDatabase.LoadAssetAtPath<CombatPrefabLibrary>(k_LibraryPath);
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<CombatPrefabLibrary>();
            AssetDatabase.CreateAsset(library, k_LibraryPath);
        }
        SerializedObject serialized = new(library);
        serialized.FindProperty("_erasingHand").objectReferenceValue = erasingHand;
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

    static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        if (sprite == null) Debug.LogError("[CombatPrefabBuilder] No sprite at " + path);
        return sprite;
    }
}
