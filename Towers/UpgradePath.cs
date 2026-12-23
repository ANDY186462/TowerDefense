/// <summary>One upgrade: what it is called, what it does and what it costs.</summary>
record Upgrade(string Name, string Description, int Cost, Action Apply);

/// <summary>Four upgrades that must be bought in order.</summary>
class UpgradePath(string name, params Upgrade[] upgrades)
{
    public string Name => name;
    public int Level { get; private set; }
    public int MaxLevel => upgrades.Length;

    /// <summary>The next upgrade, or null when the path is finished.</summary>
    public Upgrade? Next => Level < upgrades.Length ? upgrades[Level] : null;

    public void BuyNext()
    {
        Next?.Apply();
        Level++;
    }
}
