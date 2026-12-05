// Star counter payload of k_StarCountUpdate (docs/UI-Contract.md section 1)
public readonly struct StarSnapshot
{
    public StarSnapshot(int collected, int threshold)
    {
        Collected = collected;
        Threshold = threshold;
    }

    // Stars picked up in this run
    public int Collected { get; }
    // Stars needed for each Star Power activation (GDD B29)
    public int Threshold { get; }
    // Stars toward the next activation
    public int Progress => Threshold > 0 ? Collected % Threshold : 0;
}
