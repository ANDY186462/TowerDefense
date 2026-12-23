/// <summary>Slow, but hits hard with big balls of water.</summary>
class Elephant : Tower
{
    float damage = 4, splash = 0, slowSeconds = 0;

    public override string Name => "Elephant";
    public override int Cost => 220;
    public override Color Color => new(90, 180, 245, 255);

    public Elephant(Vector2 pos) : base(pos)
    {
        Range = 170;
        Cooldown = 1.5f;
        Paths =
        [
            new UpgradePath("Water",
                new("Splash", "Hits everything close by", 180, () => splash = 40),
                new("Big Splash", "50% bigger splash", 250, () => splash = 60),
                new("Heavy Water", "+5 damage", 550, () => damage += 5),
                new("Tsunami", "Huge splash, +8 damage", 1500, () => (splash, damage) = (100, damage + 8))),
            new UpgradePath("Trunk",
                new("Long Trunk", "20% longer range", 120, () => Range *= 1.2f),
                new("Strong Lungs", "25% faster", 220, () => Cooldown /= 1.25f),
                new("Slippery Water", "Slows food for 2 seconds", 400, () => slowSeconds = 2),
                new("Fire Hose", "Twice as fast", 1100, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, splash))
        {
            Damage(e, damage);
            if (slowSeconds > 0) e.Slow(slowSeconds);
        }
    }

    protected override void DrawShot(Vector2 pos, Vector2 direction)
    {
        for (int i = 5; i > 0; i--)
            Paint.Circle(pos - direction * i * 5, 7 - i, Fade(Color, 0.6f - i * 0.08f));
        Paint.Ball(pos, 8.5f, Color);
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var skin = new Color(150, 160, 184, 255);
        var pink = new Color(232, 170, 180, 255);

        // Big ears
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Ball(pos - aim * 2 + side * s * 12.5f, 8.5f, skin);
            Paint.Circle(pos - aim * 1.5f + side * s * 13, 5, pink);
        }

        // Tusks
        Paint.Bar(pos + aim * 8 + side * 5, pos + aim * 15 + side * 6.5f, 2.4f, Color.White);
        Paint.Bar(pos + aim * 8 - side * 5, pos + aim * 15 - side * 6.5f, 2.4f, Color.White);

        // Head and trunk. The trunk is a row of circles that get smaller
        Paint.Ball(pos, 11.5f, skin);
        for (int i = 0; i <= 8; i++) Paint.Circle(pos + aim * (7 + i * 2), 6.4f - i * 0.25f, Paint.Outline);
        for (int i = 0; i <= 8; i++) Paint.Circle(pos + aim * (7 + i * 2), 4.6f - i * 0.25f, skin);
        for (int i = 2; i <= 6; i += 2)
            DrawLineEx(pos + aim * (7 + i * 2) + side * 2.6f, pos + aim * (7 + i * 2) - side * 2.6f, 1, Paint.Shade(skin, -0.3f));
        Paint.Circle(pos + aim * 23.5f, 2, Color);

        Paint.Circle(pos + aim * 1.5f + side * 7.5f, 1.9f, Paint.Outline);
        Paint.Circle(pos + aim * 1.5f - side * 7.5f, 1.9f, Paint.Outline);
    }
}
