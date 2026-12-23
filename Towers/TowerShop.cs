/// <summary>All towers the player can buy. Add new towers to this list.</summary>
static class TowerShop
{
    public static readonly TowerShopItem[] Items =
    [
        new(pos => new Porcupine(pos)),
        new(pos => new Snail(pos)),
        new(pos => new Elephant(pos)),
        new(pos => new Penguin(pos)),
        new(pos => new Squirrel(pos)),
        new(pos => new Kangaroo(pos)),
        new(pos => new Hippo(pos)),
        new(pos => new Llama(pos)),
        new(pos => new Eagle(pos)),
    ];
}

class TowerShopItem(Func<Vector2, Tower> create)
{
    public Tower Create(Vector2 pos) => create(pos);

    /// <summary>Used to show name, price and range before the tower is bought.</summary>
    public Tower Preview { get; } = create(Vector2.Zero);
}
