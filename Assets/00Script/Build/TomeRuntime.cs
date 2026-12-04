// Một Tome trong ô build của lượt
public class TomeRuntime
{
    public TomeDefinition Definition { get; }
    public int Level { get; private set; }

    public TomeRuntime(TomeDefinition definition)
    {
        Definition = definition;
    }

    // Mỗi cấp cộng đúng một lượng AmountPerLevel vào modifier của player (cộng tuyến tính, GDD TOM-2)
    public void LevelUp(PlayerStats stats)
    {
        Level++;
        if (Definition.IsPercent)
        {
            stats.AddPercent(Definition.Stat, Definition.AmountPerLevel);
        }
        else
        {
            stats.AddFlat(Definition.Stat, Definition.AmountPerLevel);
        }
    }
}
