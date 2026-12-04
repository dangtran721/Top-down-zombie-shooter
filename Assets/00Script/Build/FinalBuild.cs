using System;

[Serializable]
public struct BuildEntry
{
    public string Id;
    public int Level;

    public BuildEntry(string id, int level)
    {
        Id = id;
        Level = level;
    }
}

// Ảnh chụp build lúc lượt kết thúc (GDD RUN-3); ô trống không có trong mảng
[Serializable]
public struct FinalBuild
{
    public BuildEntry Main;
    public BuildEntry[] Subs;
    public BuildEntry[] Tomes;
}
