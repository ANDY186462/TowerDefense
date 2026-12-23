/// <summary>The sniper: spits far and hard, but slowly. Aims at the enemy with the most health.</summary>
class Llama : Tower
{
    float damage = 12, splash = 0;

    public override string Name => "Llama";
    public override int Cost => 425;
    public override Color Color => new(205, 235, 150, 255);

    public Llama(Vector2 pos) : base(pos)
    {
        Range = 380;
        Cooldown = 2.6f;
        Paths =
        [
            new UpgradePath("Spit",
                new("Big Spit", "+8 damage", 300, () => damage += 8),
                new("Splatter", "Hits everything close by", 450, () => splash = 70),
                new("Super Spit", "+25 damage, 40% faster", 1000, () => (damage, Cooldown) = (damage + 25, Cooldown / 1.4f)),
                new("Mega Spit", "+70 damage", 2400, () => damage += 70)),
            new UpgradePath("Focus",
                new("Binoculars", "Reaches the whole map", 250, () => Range = 2000),
                new("Fast Chewing", "25% faster", 350, () => Cooldown /= 1.25f),
                new("Double Spit", "Hits 2 enemies at once", 850, () => Targets = 2),
                new("Rapid Spit", "Twice as fast", 2000, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, splash)) Damage(e, damage);
    }

    protected override float Priority(Enemy enemy) => enemy.Health * 10_000 + enemy.Travelled;

    protected override void Fire(Enemy target, Vector2 aim, List<Projectile> shots) =>
        shots.Add(new Shot(Pos + aim * 20, target, speed: 1100, DrawShot, OnHit));

    protected override void DrawShot(Vector2 pos, Vector2 direction)
    {
        DrawLineEx(pos - direction * 40, pos, 4, Fade(Color, 0.4f));
        Paint.Ball(pos, 6, Color);
        Paint.Circle(pos - direction * 11, 3, Color);
        Paint.Circle(pos - direction * 18, 2, Color);
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var wool = new Color(250, 238, 216, 255);
        var face = new Color(226, 190, 148, 255);

        // Curly wool: a ring of small balls around the body
        var body = pos - aim * 5;
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < 9; i++)
            {
                float angle = i * MathF.Tau / 9;
                var curl = body + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 8.5f;
                Paint.Circle(curl, pass == 0 ? 5.8f : 4, pass == 0 ? Paint.Outline : wool);
            }
        Paint.Circle(body, 9, wool);

        // Striped blanket
        Color[] stripes = [new(222, 78, 92, 255), new(255, 196, 72, 255), new(70, 160, 190, 255)];
        for (int i = 0; i < 3; i++)
            DrawLineEx(body - aim * (3.5f - i * 3) - side * 9, body - aim * (3.5f - i * 3) + side * 9, 3, stripes[i]);

        // Ears, head with a woolly fringe, and a long snout
        Paint.Bar(pos + aim * 5 + side * 5, pos + aim * 1 + side * 11, 4, face);
        Paint.Bar(pos + aim * 5 - side * 5, pos + aim * 1 - side * 11, 4, face);
        Paint.Ball(pos + aim * 8, 7.5f, face);
        Paint.Ball(pos + aim * 15, 5, face);
        Paint.Circle(pos + aim * 13, 4.6f, face);
        Paint.Circle(pos + aim * 4, 4.5f, wool);
        Paint.Circle(pos + aim * 5 + side * 3, 3, wool);
        Paint.Circle(pos + aim * 5 - side * 3, 3, wool);
        Paint.Circle(pos + aim * 10 + side * 4.8f, 1.8f, Paint.Outline);
        Paint.Circle(pos + aim * 10 - side * 4.8f, 1.8f, Paint.Outline);
        Paint.Circle(pos + aim * 17.5f, 1.8f, Paint.Outline);
    }
}
