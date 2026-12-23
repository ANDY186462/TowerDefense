/// <summary>The sniper: spits far and hard, but slowly. Aims at the enemy with the most health.</summary>
class Llama : Tower
{
    float damage = 12, splash = 0;

    public override string Name => "Llama";
    public override int Cost => 425;
    public override Color Color => new(205, 235, 150, 255);
    public override string DamageText => Number(damage);
    protected override Sfx AttackSound => Sfx.Spit;

    public Llama(Vector2 pos) : base(pos)
    {
        Range = 380 * Settings.RangeFactor;
        Cooldown = 2.6f;
        Paths =
        [
            new UpgradePath("Spit",
                new("Big Spit", "+5 damage", 300, () => damage += 5),
                new("Splatter", "Hits everything close by", 450, () => splash = 70),
                new("Super Spit", "+13 damage, 40% faster", 1000, () => (damage, Cooldown) = (damage + 13, Cooldown / 1.4f)),
                new("Mega Spit", "+35 damage", 2400, () => damage += 35)),
            new UpgradePath("Focus",
                new("Binoculars", "50% longer range", 250, () => Range *= 1.5f),
                new("Fast Chewing", "25% faster", 350, () => Cooldown /= 1.25f),
                new("Double Spit", "Hits 2 enemies at once", 850, () => Targets = 2),
                new("Rapid Spit", "Twice as fast", 2000, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, splash)) Damage(e, damage);
    }

    protected override float Priority(Enemy enemy) => enemy.Health * 10_000 + enemy.Progress;

    protected override void Fire(Enemy target, Vector2 aim, List<Projectile> shots) =>
        shots.Add(new Shot(Pos + aim * 20, target, speed: 1100, DrawShot, OnHit));

    protected override void DrawShot(Vector2 pos, Vector2 direction)
    {
        DrawLineEx(pos - direction * 40, pos, 4, Fade(Color, 0.4f));
        Paint.Ball(pos, 6 + Paths[0].Level, Color);
        Paint.Circle(pos - direction * 11, 3, Color);
        Paint.Circle(pos - direction * 18, 2, Color);
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var wool = new Color(250, 238, 216, 255);
        var face = new Color(226, 190, 148, 255);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears

        if (first == 4) Outfit.Glow(pos, 38, Color);
        if (first == 4) Outfit.Cape(pos - aim * 6, aim, new Color(130, 60, 190, 255), 22);
        if (second == 4) wool = new Color(120, 146, 92, 255); // camouflage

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

        // Cheeks full of spit
        if (first >= 1)
            foreach (int s in (int[])[-1, 1])
                Paint.Ball(pos + aim * 13 + side * s * 5, 3 + first * 0.6f, first >= 2 ? Color : face);
        Paint.Circle(pos + aim * 4, 4.5f, wool);
        Paint.Circle(pos + aim * 5 + side * 3, 3, wool);
        Paint.Circle(pos + aim * 5 - side * 3, 3, wool);
        Paint.Circle(pos + aim * 10 + side * 4.8f, 1.8f, Paint.Outline);
        Paint.Circle(pos + aim * 10 - side * 4.8f, 1.8f, Paint.Outline);
        Paint.Circle(pos + aim * 17.5f, 1.8f, Paint.Outline);
        if (first >= 2) Paint.Circle(pos + aim * 20, 2.4f, Color);

        // Sunglasses for the first path, sniper equipment for the second
        if (second >= 1)
        {
            var lens = second == 4 ? new Color(255, 60, 60, 255) : new Color(110, 220, 255, 255);
            foreach (int s in (int[])[-1, 1])
                if (s == 1 || second >= 3) Paint.Bar(pos + aim * 9 + side * s * 5, pos + aim * 16 + side * s * 6, 5, new Color(64, 70, 84, 255));
            foreach (int s in (int[])[-1, 1])
                if (s == 1 || second >= 3) Paint.Circle(pos + aim * 17 + side * s * 6, 2.4f, lens);
            if (second == 4 && !InPortrait) DrawLineEx(pos + aim * 19 + side * 6, pos + aim * 60 + side * 6, 1.2f, Fade(lens, 0.6f)); // laser sight
        }
        else if (first >= 3) Outfit.Glasses(pos + aim * 10, aim, 4.6f, 3.4f, Paint.Outline, new Color(40, 40, 60, 255));

        if (second >= 2 && first < 4) Outfit.Helmet(pos + aim * 3, aim, 7, new Color(92, 118, 70, 255), new Color(64, 86, 52, 255));
        if (first == 4) Outfit.Crown(pos + aim * 1.5f, 4.5f, Outfit.Gold, Outfit.Red);
    }
}
