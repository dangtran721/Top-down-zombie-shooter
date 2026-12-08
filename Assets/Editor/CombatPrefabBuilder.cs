using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Editor-only tool: builds the static combat prefabs and the CombatPrefabLibrary asset that runtime code loads,
// reusing sprites already in the project or built into Unity (no new art). Safe to run again: it overwrites its own
// outputs only.
//   Unity -batchmode -projectPath <project> -executeMethod CombatPrefabBuilder.BuildBatch -quit -logFile <log>
public static class CombatPrefabBuilder
{
    const string k_PrefabDir = "Assets/01Prefaps/Combat";
    const string k_LibraryPath = "Assets/Resources/CombatPrefabLibrary.asset";
    // Placeholder look for W05 until its own art exists (docs/Asset-Manifest.md)
    const string k_ErasingHandSprite = "Assets/kenney_simpleSpace/PNG/Default/icon_crossLarge.png";
    // Unity's built-in round and box sprites, tinted, for placeholders until real art exists (docs/Asset-Manifest.md)
    const string k_RoundSprite = "UI/Skin/Knob.psd";
    const string k_BoxSprite = "UI/Skin/Background.psd";
    // Above ground and enemies, below world-space UI
    const int k_SortingOrder = 5;
    const int k_HandSortingOrder = 6;
    const float k_ErasingHandScale = 0.6f;
    static readonly Color s_WaterBalloonTint = new(0.3f, 0.6f, 1f);
    // World diameter of the balloon (same as the old Bomb placeholder)
    const float k_WaterBalloonDiameter = 0.45f;
    const float k_BoomerangDiameter = 0.5f;
    const float k_FireballDiameter = 0.4f;
    const float k_AuraAlpha = 0.25f;

    [MenuItem("INK PANIC/Combat/Build Combat Prefabs")]
    public static void Build()
    {
        Directory.CreateDirectory(k_PrefabDir);
        Directory.CreateDirectory(Path.GetDirectoryName(k_LibraryPath));
        Sprite round = LoadBuiltinSprite(k_RoundSprite);
        Sprite box = LoadBuiltinSprite(k_BoxSprite);

        CombatPrefabLibrary library = AssetDatabase.LoadAssetAtPath<CombatPrefabLibrary>(k_LibraryPath);
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<CombatPrefabLibrary>();
            AssetDatabase.CreateAsset(library, k_LibraryPath);
        }
        SerializedObject serialized = new(library);
        serialized.FindProperty("_erasingHand").objectReferenceValue = BuildErasingHand();
        serialized.FindProperty("_waterBalloon").objectReferenceValue = SavePrefab<WaterBalloon>("WaterBalloon",
            true, root => AddSprite(root, round, s_WaterBalloonTint, k_SortingOrder + 1, k_WaterBalloonDiameter));
        serialized.FindProperty("_boomerang").objectReferenceValue = SavePrefab<BoomerangProjectile>("Boomerang",
            false, root => BuildProjectile(root, round, SubColor(WeaponKind.Boomerang), k_BoomerangDiameter));
        serialized.FindProperty("_fireball").objectReferenceValue = SavePrefab<FireballProjectile>("Fireball",
            false, root => BuildProjectile(root, round, SubColor(WeaponKind.Fireball), k_FireballDiameter));
        serialized.FindProperty("_auraVisual").objectReferenceValue = SavePrefab<Transform>("AuraVisual",
            true, root => AddSprite(root, round, AuraColor(), k_SortingOrder - 2, 1f));
        serialized.FindProperty("_explosion").objectReferenceValue = SavePrefab<ExplosionVisual>("Explosion",
            false, root => AddSprite(root, round, Color.white, k_SortingOrder - 1, 1f));
        serialized.FindProperty("_bolt").objectReferenceValue = SavePrefab<ExplosionVisual>("Bolt",
            false, root => AddSprite(root, box, Color.white, k_SortingOrder + 1, 1f));
        serialized.FindProperty("_placeholderObstacle").objectReferenceValue = SavePrefab<Obstacle>(
            "PlaceholderObstacle", true, root =>
            {
                AddSprite(root, box, Color.white, k_SortingOrder, 1f);
                root.AddComponent<BoxCollider2D>().size = Vector2.one;
            });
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
        return SavePrefab<ErasingHand>("ErasingHand", true, root =>
        {
            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = k_HandSortingOrder;
            root.transform.localScale = Vector3.one * k_ErasingHandScale;
        });
    }

    // Same physics as the old runtime template: trigger circle of unit diameter, kinematic body that also reports
    // contacts with static colliders (the Eraser bursts on obstacles)
    static void BuildProjectile(GameObject root, Sprite sprite, Color color, float diameter)
    {
        AddSprite(root, sprite, color, k_SortingOrder, diameter);
        CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.5f;
        Rigidbody2D body = root.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.useFullKinematicContacts = true;
    }

    // Sprite on a child scaled to one unit square whatever its pixel size, so the root scale is the world size.
    // A child instead of Sliced draw mode: the built-in sprites are not Full Rect meshes
    static void AddSprite(GameObject root, Sprite sprite, Color color, int sortingOrder, float scale)
    {
        GameObject child = new("Sprite");
        child.transform.SetParent(root.transform, false);
        SpriteRenderer renderer = child.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        Vector2 size = sprite != null ? (Vector2)sprite.bounds.size : Vector2.one;
        child.transform.localScale = new Vector3(1f / Mathf.Max(0.0001f, size.x), 1f / Mathf.Max(0.0001f, size.y), 1f);
        root.transform.localScale = Vector3.one * scale;
    }

    // Inactive prefabs match the old runtime templates: pooled copies stay off until their weapon sets them up
    static T SavePrefab<T>(string name, bool isActive, Action<GameObject> build) where T : Component
    {
        GameObject root = new(name);
        try
        {
            build(root);
            if (root.GetComponent<T>() == null) root.AddComponent<T>();
            root.SetActive(isActive);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, k_PrefabDir + "/" + name + ".prefab");
            return prefab.GetComponent<T>();
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }

    static Color SubColor(WeaponKind kind)
    {
        return WeaponCatalog.FindSub(kind).PlaceholderColor;
    }

    static Color AuraColor()
    {
        Color color = SubColor(WeaponKind.MagicAura);
        color.a = k_AuraAlpha;
        return color;
    }

    static Sprite LoadBuiltinSprite(string path)
    {
        Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(path);
        if (sprite == null) Debug.LogError("[CombatPrefabBuilder] No built-in sprite " + path);
        return sprite;
    }

    static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        if (sprite == null) Debug.LogError("[CombatPrefabBuilder] No sprite at " + path);
        return sprite;
    }
}
