/// <summary>Spits slime that makes enemies slow for a long time.</summary>
class Snail : Tower
{
    float slowSeconds = 5, slowFactor = 0.5f, area = 0, poison = 0;

    public override string Name => "Snail";
    public override int Cost => 100;
    public override Color Color => new(170, 225, 80, 255);
    public override string DamageText => poison > 0 ? $"0.5 + {Number(poison)}/s" : "0.5";
    protected override Sfx AttackSound => Sfx.Slime;

    public Snail(Vector2 pos) : base(pos)
    {
        Range = 120 * Settings.RangeFactor;
        Cooldown = 1.0f;
        Paths =
        [
            new UpgradePath("Slime",
                new("Sticky Slime", "Lasts 3 s longer", 70, () => slowSeconds += 3),
                new("Slime Puddle", "Hits everything close by", 150, () => area = 40),
                new("Thick Slime", "Food gets even slower", 340, () => slowFactor = 0.33f),
                new("Swamp", "Huge area, 5 s longer", 850, () => (area, slowSeconds) = (85, slowSeconds + 5))),
            new UpgradePath("Poison",
                new("Long Spit", "16% longer range", 60, () => Range *= 1.16f),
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
    protected override float Priority(Enemy enemy) => enemy.Progress + (enemy.IsSlowed ? 0 : 100_000);

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears
        var body = new Color(236, 200, 130, 255);
        var toxic = new Color(150, 255, 70, 255);
        var shell = second switch
        {
            4 => new Color(140, 70, 200, 255),
            3 => new Color(90, 150, 80, 255),
            2 => new Color(190, 160, 70, 255),
            _ => first >= 3 ? new Color(70, 130, 95, 255) : new Color(206, 104, 128, 255),
        };

        // A puddle of slime that grows
        if (second == 4) Outfit.Glow(pos, 36, toxic);
        if (first >= 1)
            for (int i = 0; i < 7; i++)
            {
                float angle = i * MathF.Tau / 7;
                var edge = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                Paint.Circle(pos + edge * (8 + first * 2.5f), 5 + first * 1.3f, Fade(Color, 0.75f));
            }

        // Soft body from tail to head
        for (int i = -7; i <= 6; i++) Paint.Circle(pos + aim * i * 2, 7.5f - Math.Max(0, -i) * 0.7f, Paint.Outline);
        for (int i = -7; i <= 6; i++) Paint.Circle(pos + aim * i * 2, 5.7f - Math.Max(0, -i) * 0.7f, body);

        // Eyes on stalks. They are longer after the first upgrade on the second path
        float stalk = second >= 1 ? 27 : 21;
        foreach (int s in (int[])[-1, 1])
        {
            var eye = pos + aim * stalk + side * s * 6;
            Paint.Bar(pos + aim * 14 + side * s * 3, eye, 2.2f, body);
            Paint.Ball(eye, 4, second >= 3 ? toxic : Color.White);
            Paint.Circle(eye + aim * 1.2f, 1.7f, Paint.Outline);
        }

        // Spikes around the shell
        var center = pos - aim * 3;
        if (second >= 3)
            for (int i = 0; i < 8; i++)
            {
                float angle = i * MathF.Tau / 8;
                Paint.Bar(center, center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 15, 3, second == 4 ? toxic : body);
            }

        // Shell with a spiral
        Paint.Ball(center, 11, shell);
        for (float t = 0; t < 13; t += 0.35f)
        {
            Vector2 Point(float a) => center + new Vector2(MathF.Cos(a), MathF.Sin(a)) * a * 0.62f;
            DrawLineEx(Point(t), Point(t + 0.4f), 1.8f, second == 4 ? toxic : Paint.Shade(shell, -0.4f));
        }

        // Poison bubbles that rise from it
        if (second >= 2)
            for (int i = 0; i < second; i++)
            {
                float t = ((float)GetTime() * 0.7f + i * 0.37f) % 1;
                Paint.Circle(center + new Vector2(MathF.Sin(i * 2.4f) * 9, 4 - t * 24), 3.2f * (1 - t * 0.6f), Fade(toxic, 1 - t));
            }

        // The swamp grows mushrooms on its shell
        if (first == 4)
            foreach (var (x, y, r) in ((float, float, float)[])[(-6, -5, 5), (5, -3, 6), (-1, 6, 4.5f)])
            {
                Paint.Ball(center + new Vector2(x, y), r, Outfit.Red);
                Paint.Circle(center + new Vector2(x - 1.5f, y + 1), r * 0.22f, Color.White);
                Paint.Circle(center + new Vector2(x + 1.8f, y - 0.5f), r * 0.26f, Color.White);
            }
    }
}
