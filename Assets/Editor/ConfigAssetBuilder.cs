using System.IO;
using UnityEditor;
using UnityEngine;

// Editor-only tool: creates the tunable config assets in Resources with the current default values, so balancing
// numbers are edited in the Inspector instead of code. Never overwrites an existing asset (tuned values stay).
//   Unity -batchmode -projectPath <project> -executeMethod ConfigAssetBuilder.BuildBatch -quit -logFile <log>
public static class ConfigAssetBuilder
{
    const string k_Folder = "Assets/Resources/Config";

    [MenuItem("INK PANIC/Config/Create Config Assets")]
    public static void Build()
    {
        Directory.CreateDirectory(k_Folder);
        Create<SpawnConfig>("SpawnConfig");
        Create<ProgressionConfig>("ProgressionConfig");
        AssetDatabase.SaveAssets();
    }

    public static void BuildBatch()
    {
        Build();
    }

    static void Create<T>(string name) where T : ScriptableObject
    {
        string path = k_Folder + "/" + name + ".asset";
        if (AssetDatabase.LoadAssetAtPath<T>(path) != null)
        {
            Debug.Log("[ConfigAssetBuilder] Kept existing " + path);
            return;
        }
        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), path);
        Debug.Log("[ConfigAssetBuilder] Created " + path);
    }
}
