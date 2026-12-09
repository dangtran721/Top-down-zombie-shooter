using System;
using UnityEngine;

// Item ID → icon for weapons and Stickers (Asset A15 / A16), shared by the Level Up cards and the Game Over build
// row. Filled by UiSkinBuilder; the Main Weapon id "main" uses W00
[CreateAssetMenu(menuName = "INK PANIC/UI/Build Icon Catalog")]
public class BuildIconCatalog : ScriptableObject
{
    [Serializable]
    struct Entry
    {
        public string Id;
        public Sprite Icon;
    }

    [SerializeField] Entry[] _entries;

    public Sprite Find(string id)
    {
        if (_entries == null || string.IsNullOrEmpty(id)) return null;
        for (int i = 0; i < _entries.Length; i++)
        {
            if (_entries[i].Id == id) return _entries[i].Icon;
        }
        return null;
    }
}
