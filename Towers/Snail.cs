/// <summary>Spits slime that makes enemies slow for a long time.</summary>
class Snail : Tower
{
    float slowSeconds = 5, slowFactor = 0.5f, area = 0, poison = 0;

    public override string Name => "Snail";
    public override int Cost => 100;
    public override Color Color => new(170, 225, 80, 255);

    public Snail(Vector2 pos) : base(pos)
    {
        Range = 120;
        Cooldown = 1.0f;
        Paths =
        [
            new UpgradePath("Slime",
                new("Sticky Slime", "Lasts 3 s longer", 70, () => slowSeconds += 3),
                new("Slime Puddle", "Hits everything close by", 150, () => area = 40),
                new("Thick Slime", "Food gets even slower", 340, () => slowFactor = 0.33f),
                new("Swamp", "Huge area, 5 s longer", 850, () => (area, slowSeconds) = (85, slowSeconds + 5))),
            new UpgradePath("Poison",
                new("Long Spit", "20% longer range", 60, () => Range *= 1.2f),
                new("Sour Slime", "1 damage per second", 200, () => poison = 1),
                new("Acid Slime", "3 damage per second", 480, () => poison = 3),
                new("Toxic Slime", "9 damage per second", 1300, () => poison = 9)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, area))
        {
            Damage(e, 0.5f);
            e.Slow(slowSeconds, slowFactor);
            if (poison > 0) e.Poison(poison, slowSeconds, CountKill);
        }
    }

    // Choose enemies without slime before the others
    protected override float Priority(Enemy enemy) => enemy.Travelled + (enemy.IsSlowed ? 0 : 100_000);

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var body = new Color(236, 200, 130, 255);
        var shell = new Color(206, 104, 128, 255);

        // Soft body from tail to head
        for (int i = -7; i <= 6; i++) Paint.Circle(pos + aim * i * 2, 7.5f - Math.Max(0, -i) * 0.7f, Paint.Outline);
        for (int i = -7; i <= 6; i++) Paint.Circle(pos + aim * i * 2, 5.7f - Math.Max(0, -i) * 0.7f, body);

        // Eyes on stalks
        foreach (int s in (int[])[-1, 1])
        {
            var eye = pos + aim * 21 + side * s * 6;
            Paint.Bar(pos + aim * 14 + side * s * 3, eye, 2.2f, body);
            Paint.Ball(eye, 4, Color.White);
            Paint.Circle(eye + aim * 1.2f, 1.7f, Paint.Outline);
        }

        // Shell with a spiral
        var center = pos - aim * 3;
        Paint.Ball(center, 11, shell);
        for (float t = 0; t < 13; t += 0.35f)
        {
            Vector2 Point(float a) => center + new Vector2(MathF.Cos(a), MathF.Sin(a)) * a * 0.62f;
            DrawLineEx(Point(t), Point(t + 0.4f), 1.8f, Paint.Shade(shell, -0.4f));
        }
    }
}
