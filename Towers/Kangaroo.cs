/// <summary>Throws a boomerang that can hit several enemies, and hops after each throw.</summary>
class Kangaroo : Tower
{
    const float HopTime = 0.45f;

    float damage = 2, size = 1, stompRadius = 0, stompDamage = 0;
    int maxHits = 3, boomerangs = 1; // maxHits is counted in each direction
    bool hasLanded = true;

    public override string Name => "Kangaroo";
    public override int Cost => 275;
    public override Color Color => new(236, 170, 70, 255);
    public override string DamageText => stompDamage > 0 ? $"{Number(damage)} + {Number(stompDamage)} stomp" : Number(damage);
    protected override Sfx AttackSound => Sfx.Boomerang;

    public Kangaroo(Vector2 pos) : base(pos)
    {
        Range = 150 * Settings.RangeFactor;
        Cooldown = 1.5f;
        Paths =
        [
            new UpgradePath("Boomerang",
                new("Spin", "Hits 6 enemies each way", 160, () => maxHits = 6),
                new("Big Boomerang", "60% bigger, +1 damage", 260, () => (size, damage) = (1.6f, damage + 1)),
                new("Unstoppable", "Hits everything, +2 damage", 600, () => (maxHits, damage) = (1000, damage + 2)),
                new("Triple Throw", "Throws 3 boomerangs", 1600, () => boomerangs = 3)),
            new UpgradePath("Legs",
                new("Long Throw", "16% longer range", 130, () => Range *= 1.16f),
                new("Fast Hops", "25% faster", 220, () => Cooldown /= 1.25f),
                new("Stomp", "Each landing does 4 damage", 500, () => (stompRadius, stompDamage) = (75, 4)),
                new("Earthquake", "Bigger stomp, 12 damage, slows", 1400, () => (stompRadius, stompDamage) = (115, 12))),
        ];
    }

    Color BoomerangColor => Paths[0].Level switch
    {
        4 => Outfit.Gold,
        3 => Outfit.Steel,
        >= 1 => new Color(240, 100, 60, 255),
        _ => Color,
    };

    protected override void OnHit(Enemy enemy) => Damage(enemy, damage);

    protected override void Fire(Enemy target, Vector2 aim, List<Projectile> shots)
    {
        for (int i = 0; i < boomerangs; i++)
        {
            float angle = (i - (boomerangs - 1) / 2f) * 0.4f;
            var direction = Vector2.Transform(aim, Matrix3x2.CreateRotation(angle));
            shots.Add(new Boomerang(Pos, direction, Range + 10, size, maxHits, BoomerangColor, OnHit));
        }
        hasLanded = false;
    }

    protected override void Act(float dt, List<Enemy> enemies, List<Projectile> shots)
    {
        base.Act(dt, enemies, shots);

        if (hasLanded || TimeSinceShot < HopTime) return;
        hasLanded = true;
        if (stompRadius > 0) Stomp();
    }

    void Stomp()
    {
        ShowSplash(Pos, stompRadius);
        foreach (var enemy in EnemiesNear(Pos, stompRadius))
        {
            Damage(enemy, stompDamage);
            if (Paths[1].Level == 4) enemy.Slow(seconds: 2);
        }
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var fur = new Color(198, 134, 84, 255);
        var cream = new Color(246, 220, 184, 255);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears

        // The hop: up and down once, while the shadow stays on the ground
        float t = Math.Clamp(TimeSinceShot / HopTime, 0, 1);
        float height = MathF.Sin(t * MathF.PI) * 16;
        if (height > 0) Paint.Circle(pos, 11 - height * 0.2f, Fade(Color.Black, 0.3f));
        pos.Y -= height;

        if (first == 4) Outfit.Glow(pos, 34, Outfit.Gold);

        // Thick tail and big feet
        for (int i = 8; i >= 0; i--) Paint.Circle(pos - aim * (6 + i * 1.8f), 5.8f - i * 0.35f, Paint.Outline);
        for (int i = 8; i >= 0; i--) Paint.Circle(pos - aim * (6 + i * 1.8f), 4 - i * 0.35f, fur);
        var shoes = second switch { 4 => Outfit.Gold, >= 2 => Outfit.Red, _ => Paint.Shade(fur, -0.12f) };
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Bar(pos - aim * 5 + side * s * 9, pos + aim * 5 + side * s * 11, second >= 3 ? 8 : second >= 2 ? 6.5f : 5, shoes);
            if (second >= 2) DrawLineEx(pos - aim * 3 + side * s * 9.5f, pos + aim * 2 + side * s * 10.5f, 1.6f, Color.White);
        }

        // The hero cape
        if (second == 4) Outfit.Cape(pos, aim, Outfit.Red);

        // Spare boomerangs on its back
        if (first == 4)
            foreach (int s in (int[])[-1, 1])
                Boomerang.DrawAt(pos - aim * 13 + side * s * 9, MathF.Atan2(aim.Y, aim.X) + s * 0.6f, 1.2f, Outfit.Gold);

        // The boomerang is only in its paw when it is not flying
        foreach (int s in (int[])[-1, 1])
        {
            if (second >= 3) Paint.Ball(pos + aim * 11 + side * s * 8, 5.5f, Outfit.Red); // boxing gloves
            else Paint.Ball(pos + aim * 10 + side * s * 7, 3.4f, fur);
            if (second is 1 or 2) DrawLineEx(pos + aim * 7 + side * s * 9, pos + aim * 10 + side * s * 4, 2.4f, Outfit.Red);
        }
        if (TimeSinceShot > 2 * (Range + 10) / Boomerang.Speed)
            Boomerang.DrawAt(pos + aim * 14 - side * 9, MathF.Atan2(-aim.Y, -aim.X), size, BoomerangColor);

        // Long ears, head and face
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Bar(pos - aim * 1 + side * s * 5, pos - aim * 10 + side * s * 9, 5.5f, fur);
            DrawLineEx(pos - aim * 3 + side * s * 6, pos - aim * 9 + side * s * 8.6f, 2.4f, new Color(238, 170, 160, 255));
        }
        Paint.Ball(pos, 9.5f, fur);
        Paint.Circle(pos + aim * 6, 5, cream);
        Paint.Circle(pos + aim * 9.5f, 2, Paint.Outline);
        Paint.Circle(pos + aim * 2.5f + side * 4.8f, 1.8f, Paint.Outline);
        Paint.Circle(pos + aim * 2.5f - side * 4.8f, 1.8f, Paint.Outline);

        if (first >= 2 && first < 4) Outfit.Headband(pos - aim * 1.5f, aim, 8.5f, BoomerangColor);
        if (first == 4) Outfit.Crown(pos - aim * 5, 4, Outfit.Gold, Outfit.Red);
    }
}
