/// <summary>One upgrade: what it is called, what it does and what it costs.</summary>
record Upgrade(string Name, string Description, int Cost, Action Apply);

/// <summary>Four upgrades that must be bought in order.</summary>
class UpgradePath(string name, params Upgrade[] upgrades)
{
    // Change these to make all upgrades cheaper or more expensive
    const float PriceFactor = 1.2f;     // level 1-3
    const float LastPriceFactor = 1.5f; // level 4

    readonly Upgrade[] upgrades = upgrades
        .Select((upgrade, i) => upgrade with { Cost = Price(upgrade.Cost, isLast: i == upgrades.Length - 1) })
        .ToArray();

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

    // Rounded to the nearest 5, so the prices look tidy
    static int Price(int cost, bool isLast) =>
        (int)MathF.Round(cost * (isLast ? LastPriceFactor : PriceFactor) / 5) * 5;
}
