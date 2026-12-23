/// <summary>Lives in water. Makes waves that hit everything around it.</summary>
class Hippo : Tower
{
    float damage = 3, push = 0, slowSeconds = 0;

    public override string Name => "Hippo";
    public override int Cost => 350;
    public override Color Color => new(90, 200, 235, 255);
    public override string DamageText => Number(damage);
    protected override Sfx AttackSound => Sfx.Wave;
    public override bool LivesInWater => true;
    public override bool SeesPastTrees => true; // waves go around the trunks

    public Hippo(Vector2 pos) : base(pos)
    {
        Range = 165 * Settings.RangeFactor;
        Cooldown = 1.8f;
        Paths =
        [
            new UpgradePath("Waves",
                new("Belly Flop", "+2 damage", 220, () => damage += 2),
                new("Strong Current", "Pushes food backwards", 400, () => push = 25),
                new("Heavy Waves", "+7 damage", 950, () => damage += 7),
                new("Monsoon", "+18 damage, pushes further", 2400, () => (damage, push) = (damage + 18, 60))),
            new UpgradePath("Swimming",
                new("Snorkel", "40% longer range", 180, () => Range *= 1.4f),
                new("Swim Training", "25% faster, 16% longer range", 280, () => (Cooldown, Range) = (Cooldown / 1.25f, Range * 1.16f)),
                new("Cold Water", "Slows food for 2 seconds", 550, () => slowSeconds = 2),
                new("Captain", "Twice as fast", 1600, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        Damage(enemy, damage);
        if (push > 0) enemy.PushBack(push);
        if (slowSeconds > 0) enemy.Slow(slowSeconds);
    }

    protected override void Fire(Enemy target, Vector2 aim, List<Projectile> shots) =>
        shots.Add(new Wave(Pos, Range, Color, OnHit));

    // It floats, so it has rings in the water instead of a tree stump
    protected override void DrawBase(Vector2 pos)
    {
        float t = (float)GetTime() * 0.5f % 1;
        for (int i = 0; i < 2; i++)
        {
            float phase = (t + i * 0.5f) % 1, r = 15 + phase * 11;
            DrawRing(pos, r - 1.8f, r, 0, 360, 48, Fade(Color.White, 0.55f * (1 - phase)));
        }
        Paint.Circle(pos, 16, Fade(new Color(20, 70, 100, 255), 0.55f));
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears
        var skin = new Color(150, 120, 150, 255);
        var snout = new Color(190, 152, 176, 255);

        if (first == 4) Outfit.Glow(pos, 38, Color);

        // It bounces a little when it makes a wave
        pos += aim * 4 * MathF.Max(0, 1 - TimeSinceShot * 4);

        // Back, and a swim ring
        Paint.Ball(pos - aim * 8, 11, skin);
        if (first >= 2)
            for (int pass = 0; pass < 2; pass++)
                for (int i = 0; i < 12; i++)
                {
                    float angle = i * MathF.Tau / 12;
                    Paint.Circle(pos - aim * 8 + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 12, pass == 0 ? 5 : 3.4f,
                        pass == 0 ? Paint.Outline : i % 2 == 0 ? Color.White : first >= 3 ? Outfit.Gold : Outfit.Red);
                }

        // Ears, head and the big snout
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Ball(pos - aim * 3 + side * s * 8.5f, 3.8f, skin);
            Paint.Circle(pos - aim * 3 + side * s * 8.8f, 1.8f, new Color(235, 165, 180, 255));
        }
        Paint.Ball(pos, 9.5f, skin);
        for (int pass = 0; pass < 2; pass++)
            for (int i = -2; i <= 2; i++)
                Paint.Circle(pos + aim * 11 + side * i * 2.6f, pass == 0 ? 8.6f : 6.8f, pass == 0 ? Paint.Outline : snout);

        // Nostrils, teeth and eyes
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Circle(pos + aim * 13.5f + side * s * 4, 1.6f, Paint.Outline);
            Paint.Bar(pos + aim * 17 + side * s * 5, pos + aim * 20 + side * s * 5, 2.6f, first >= 3 ? Outfit.Gold : Color.White);
            Paint.Circle(pos + aim * 2 + side * s * 5, 3.4f, Paint.Outline);
            Paint.Circle(pos + aim * 2 + side * s * 5, 2.5f, Color.White);
            Paint.Circle(pos + aim * 2.8f + side * s * 5, 1.4f, Paint.Outline);
        }
        if (first >= 1) Paint.Ball(pos + aim * 23, 2.5f + first * 0.6f, Color);

        // Snorkel, goggles and at last a captain's hat
        if (second >= 1)
        {
            Paint.Bar(pos + aim * 8 + side * 10, pos - aim * 7 + side * 13, 3, Outfit.Gold);
            Paint.Ball(pos - aim * 8 + side * 13, 3, Outfit.Red);
        }
        if (second >= 2) Outfit.Glasses(pos + aim * 2, aim, 5, 3.6f, second >= 3 ? new Color(60, 120, 230, 255) : Outfit.Red, new Color(170, 235, 255, 255));
        if (second == 4)
        {
            Paint.Ball(pos - aim * 5, 8.5f, Color.White);
            Paint.Bar(pos + aim * 0.5f - side * 6, pos + aim * 0.5f + side * 6, 3.5f, new Color(36, 50, 96, 255));
            Paint.Circle(pos + aim * 0.5f, 2.2f, Outfit.Gold);
        }
        if (first == 4) Outfit.Crown(pos - aim * 5, 5, Outfit.Gold, new Color(80, 230, 230, 255));
    }
}
