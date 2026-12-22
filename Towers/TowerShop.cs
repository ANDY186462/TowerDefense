using System.Numerics;

/// <summary>All towers the player can buy. Add new towers to this list.</summary>
static class TowerShop
{
    public static readonly TowerShopItem[] Items =
    [
        new(pos => new Archer(pos)),
        new(pos => new Cannon(pos)),
        new(pos => new FrostTower(pos)),
    ];
}

class TowerShopItem(Func<Vector2, Tower> create)
{
    public Tower Create(Vector2 pos) => create(pos);

    /// <summary>Used to show name, price and range before the tower is bought.</summary>
    public Tower Preview { get; } = create(Vector2.Zero);
}
