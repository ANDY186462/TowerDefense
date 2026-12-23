/// <summary>Leaves its nest and hunts food over the whole map.</summary>
class Eagle : Tower
{
    readonly List<Bird> birds;
    float damage = 8, area = 0, speed = 330, slowSeconds = 0;

    public override string Name => "Eagle";
    public override int Cost => 900;
    public override Color Color => new(255, 196, 60, 255);
    public override string DamageText => Number(damage);
    protected override Sfx AttackSound => Sfx.Claw;

    public override bool SeesPastTrees => true;

    public Eagle(Vector2 pos) : base(pos)
    {
        birds = [new Bird(pos)];
        Range = 2000;     // the whole map
        Cooldown = 0.45f; // how long it flies on after an attack
        Paths =
        [
            new UpgradePath("Claws",
                new("Sharp Claws", "+4 damage", 400, () => damage += 4),
                new("Wide Swoop", "Hits everything close by", 650, () => area = 35),
                new("Razor Claws", "+14 damage", 1400, () => damage += 14),
                new("King of the Sky", "Huge swoop, +35 damage", 3200, () => (area, damage) = (65, damage + 35))),
            new UpgradePath("Wings",
                new("Strong Wings", "25% faster flying", 350, () => speed *= 1.25f),
                new("Tight Turns", "Attacks more often", 500, () => Cooldown = 0.25f),
                new("Gust", "Slows food for 3 seconds", 900, () => slowSeconds = 3),
                new("Family", "A second eagle joins", 3000, () => birds.Add(new Bird(Pos)))),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        Audio.Play(AttackSound);
        foreach (var e in HitArea(enemy, area))
        {
            Damage(e, damage);
            if (slowSeconds > 0) e.Slow(slowSeconds);
        }
    }

    // It does not shoot, so it replaces the normal behaviour completely
    protected override void Act(float dt, List<Enemy> enemies, List<Projectile> shots)
    {
        var targets = enemies
            .Where(e => e.IsActive && e.Pos.X > 0 && e.Pos.X < Settings.Width)
            .OrderByDescending(Priority)
            .Take(birds.Count)
            .ToList();

        // Each eagle gets its own target when there are enough of them
        for (int i = 0; i < birds.Count; i++)
        {
            var target = targets.Count == 0 ? null : targets[i % targets.Count];
            birds[i].Update(dt, target, speed, Cooldown, OnHit);
        }
    }

    public override void DrawAbove()
    {
        foreach (var bird in birds) bird.Draw(Paths[0].Level, Paths[1].Level);
    }

    // On the tree stump: a nest, and the eagle when it is at home
    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var straw = new Color(196, 154, 84, 255);
        Paint.Circle(pos, 13, Paint.Outline);
        Paint.Circle(pos, 11.5f, straw);
        Paint.Circle(pos, 8, Paint.Shade(straw, -0.35f));
        for (int i = 0; i < 9; i++)
        {
            float angle = i * MathF.Tau / 9;
            var a = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            var b = new Vector2(MathF.Cos(angle + 0.9f), MathF.Sin(angle + 0.9f));
            DrawLineEx(pos + a * 13, pos + b * 9, 1.5f, Paint.Shade(straw, 0.3f));
        }

        if (InPortrait || !birds[0].IsFlying) Bird.DrawAt(pos, aim, wingSpan: 0.45f, Paths[0].Level, Paths[1].Level);
    }
}
