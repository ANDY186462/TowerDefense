/// <summary>Throws acorns very quickly.</summary>
class Squirrel : Tower
{
    float damage = 0.7f, splash = 0;

    public override string Name => "Squirrel";
    public override int Cost => 150;
    public override Color Color => new(176, 112, 58, 255);

    public Squirrel(Vector2 pos) : base(pos)
    {
        Range = 130;
        Cooldown = 0.35f;
        Paths =
        [
            new UpgradePath("Acorns",
                new("Hard Acorns", "+0.3 damage", 90, () => damage += 0.3f),
                new("Two Paws", "Hits 2 enemies at once", 220, () => Targets = 2),
                new("Golden Acorns", "+1 damage", 480, () => damage += 1),
                new("Exploding Acorns", "Hits everything close by", 1200, () => (splash, damage) = (45, damage + 0.5f))),
            new UpgradePath("Energy",
                new("Light Snack", "20% faster", 100, () => Cooldown /= 1.2f),
                new("Tall Tree", "25% longer range", 150, () => Range *= 1.25f),
                new("Sugar Rush", "40% faster", 400, () => Cooldown /= 1.4f),
                new("Too Much Coffee", "Twice as fast", 800, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, splash)) Damage(e, damage);
    }

    protected override void DrawShot(Vector2 pos, Vector2 direction)
    {
        Paint.Ball(pos, 5, Color);
        Paint.Circle(pos - direction * 2.5f, 3.2f, Paint.Shade(Color, -0.45f)); // the acorn's cap
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var fur = new Color(214, 116, 52, 255);
        var cream = new Color(250, 222, 180, 255);

        // Bushy tail
        Paint.Ball(pos - aim * 13 + side * 5, 9, fur);
        Paint.Circle(pos - aim * 16 + side * 7, 4, cream);

        // Paws, with an acorn in one of them
        Paint.Ball(pos + aim * 9 + side * 9, 4, fur);
        Paint.Ball(pos + aim * 9 - side * 9, 4, fur);
        Paint.Ball(pos + aim * 14 - side * 9, 4.5f, Color);

        // Ears, head, nose and eyes
        Paint.Ball(pos - aim * 3 + side * 9, 4.5f, fur);
        Paint.Ball(pos - aim * 3 - side * 9, 4.5f, fur);
        Paint.Ball(pos, 10.5f, fur);
        Paint.Circle(pos + aim * 5, 4.5f, cream);
        Paint.Circle(pos + aim * 8, 1.8f, Paint.Outline);
        Paint.Circle(pos + aim * 2 + side * 5, 2, Paint.Outline);
        Paint.Circle(pos + aim * 2 - side * 5, 2, Paint.Outline);
    }
}
