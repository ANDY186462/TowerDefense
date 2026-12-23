/// <summary>Shoots quills. The cheap all-rounder.</summary>
class Porcupine : Tower
{
    float damage = 1;

    public override string Name => "Porcupine";
    public override int Cost => 100;
    public override Color Color => new(245, 232, 205, 255);
    public override string DamageText => Number(damage);
    protected override Sfx AttackSound => Sfx.Quill;

    public Porcupine(Vector2 pos) : base(pos)
    {
        Range = 130 * Settings.RangeFactor;
        Cooldown = 0.6f;
        Paths =
        [
            new UpgradePath("Quills",
                new("Sharp Quills", "+0.5 damage", 70, () => damage += 0.5f),
                new("Double Quills", "Hits 2 enemies at once", 170, () => Targets = 2),
                new("Steel Quills", "+1.5 damage", 380, () => damage += 1.5f),
                new("Quill Storm", "Hits 6 enemies at once", 950, () => Targets = 6)),
            new UpgradePath("Reflexes",
                new("Good Eyes", "25% longer range", 60, () => Range *= 1.25f),
                new("Quick Paws", "25% faster", 130, () => Cooldown /= 1.25f),
                new("Quicker Paws", "40% faster", 320, () => Cooldown /= 1.4f),
                new("Frenzy", "Twice as fast", 650, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy) => Damage(enemy, damage);

    protected override void DrawShot(Vector2 pos, Vector2 direction) =>
        Paint.Bar(pos - direction * 9, pos + direction * 5, 2,
            Paths[0].Level switch { 4 => Outfit.Gold, 3 => Outfit.Steel, _ => Color });

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears
        var fur = new Color(140, 96, 72, 255);
        var cream = new Color(245, 222, 190, 255);

        if (first == 4) Outfit.Glow(pos, 34, Outfit.Gold);
        if (second == 4) Outfit.Flames(pos - aim * 14, -aim, 10);

        // A fan of quills. They get longer, more and shinier with the first path
        var quill = first switch { 4 => Outfit.Gold, 3 => Outfit.Steel, _ => Color };
        int half = first >= 2 ? 6 : 4;
        float back = MathF.Atan2(-aim.Y, -aim.X);
        for (int layer = 0; layer < 2; layer++)
            for (int i = -half; i <= half; i++)
            {
                float angle = back + (i + layer * 0.5f) * 1.7f / half;
                var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                float length = (layer == 0 ? 20 : 15) + (first >= 1 ? 3 : 0) + (first == 4 ? 5 : 0);
                Paint.Bar(pos, pos + direction * length, 1.6f, layer == 0 ? quill : Paint.Shade(fur, -0.35f));
            }

        // Paws, ears and face
        Paint.Ball(pos + aim * 8 + side * 8, 3.6f, fur);
        Paint.Ball(pos + aim * 8 - side * 8, 3.6f, fur);
        Paint.Ball(pos, 10.5f, fur);
        Paint.Ball(pos - aim * 1 + side * 8, 3, fur);
        Paint.Ball(pos - aim * 1 - side * 8, 3, fur);
        Paint.Circle(pos + aim * 4.5f, 6, cream);

        // Ninja mask on top, and the eyes on top of that
        if (second >= 3) Paint.Bar(pos + aim * 3.5f - side * 7, pos + aim * 3.5f + side * 7, 5, new Color(50, 52, 70, 255));
        Paint.Circle(pos + aim * 9.5f, 2.3f, Paint.Outline);
        foreach (int s in (int[])[-1, 1])
        {
            if (second >= 3) Paint.Circle(pos + aim * 3.5f + side * s * 4, 2.6f, second == 4 ? Outfit.Gold : Color.White);
            Paint.Circle(pos + aim * 3.5f + side * s * 4, second >= 3 ? 1.3f : 1.8f, Paint.Outline);
        }
        if (second == 1) Outfit.Glasses(pos + aim * 3.5f, aim, 4, 2.8f, Paint.Outline, new Color(190, 230, 255, 255));
        if (second >= 2) Outfit.Headband(pos - aim * 2, aim, 9.5f, Outfit.Red);
    }
}
