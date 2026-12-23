/// <summary>Throws snowballs that freeze enemies so they stand completely still.</summary>
class Penguin : Tower
{
    float damage = 1, freezeSeconds = 2, area = 0;
    bool brittle;

    public override string Name => "Penguin";
    public override int Cost => 150;
    public override Color Color => new(225, 243, 255, 255);

    public Penguin(Vector2 pos) : base(pos)
    {
        Range = 120;
        Cooldown = 1.6f;
        Paths =
        [
            new UpgradePath("Ice",
                new("Cold Snow", "Freezes 0.5 s longer", 100, () => freezeSeconds += 0.5f),
                new("Colder Snow", "Freezes 0.5 s longer", 180, () => freezeSeconds += 0.5f),
                new("Snow Burst", "Freezes everything close by", 480, () => area = 45),
                new("Ice Age", "Huge area, 1 s longer", 1200, () => (area, freezeSeconds) = (85, freezeSeconds + 1))),
            new UpgradePath("Throwing",
                new("Strong Flippers", "20% longer range", 80, () => Range *= 1.2f),
                new("Fast Flippers", "25% faster", 140, () => Cooldown /= 1.25f),
                new("Hard Snow", "+5 damage", 350, () => damage += 5),
                new("Brittle Ice", "Frozen food takes +50% damage", 700, () => brittle = true)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, area))
        {
            Damage(e, damage);
            e.Freeze(freezeSeconds, brittle);
        }
    }

    // Choose enemies that can be frozen before the others
    protected override float Priority(Enemy enemy) => enemy.Travelled + (enemy.CanBeFrozen ? 100_000 : 0);

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var dark = new Color(58, 66, 98, 255);
        var orange = new Color(250, 160, 50, 255);

        // Tail and flippers, with a snowball in one of them
        Paint.Ball(pos - aim * 11, 4, dark);
        Paint.Bar(pos + side * 9, pos + side * 13 + aim * 8, 5, dark);
        Paint.Bar(pos - side * 9, pos - side * 13 + aim * 8, 5, dark);
        Paint.Ball(pos - side * 13 + aim * 12, 5, Color);

        // Head, white face and beak
        Paint.Ball(pos, 11.5f, dark);
        Paint.Circle(pos + aim * 3.5f + side * 3.6f, 5, Color.White);
        Paint.Circle(pos + aim * 3.5f - side * 3.6f, 5, Color.White);
        Paint.Bar(pos + aim * 8, pos + aim * 13, 4, orange);
        Paint.Circle(pos + aim * 4.5f + side * 4, 1.9f, Paint.Outline);
        Paint.Circle(pos + aim * 4.5f - side * 4, 1.9f, Paint.Outline);
    }
}
