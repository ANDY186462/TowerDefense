/// <summary>Shoots quills. The cheap all-rounder.</summary>
class Porcupine : Tower
{
    float damage = 1;

    public override string Name => "Porcupine";
    public override int Cost => 100;
    public override Color Color => new(245, 232, 205, 255);

    public Porcupine(Vector2 pos) : base(pos)
    {
        Range = 130;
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
        Paint.Bar(pos - direction * 9, pos + direction * 5, 2, Color);

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var fur = new Color(140, 96, 72, 255);
        var cream = new Color(245, 222, 190, 255);
        var quill = new Color(245, 232, 205, 255);

        // A fan of quills in two layers, pointing away from the enemy
        float back = MathF.Atan2(-aim.Y, -aim.X);
        for (int layer = 0; layer < 2; layer++)
            for (int i = -4; i <= 4; i++)
            {
                float angle = back + (i + layer * 0.5f) * 0.42f;
                var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                float length = layer == 0 ? 20 : 15;
                Paint.Bar(pos, pos + direction * length, 1.6f, layer == 0 ? quill : Paint.Shade(fur, -0.35f));
            }

        // Paws, ears and face
        Paint.Ball(pos + aim * 8 + side * 8, 3.6f, fur);
        Paint.Ball(pos + aim * 8 - side * 8, 3.6f, fur);
        Paint.Ball(pos, 10.5f, fur);
        Paint.Ball(pos - aim * 1 + side * 8, 3, fur);
        Paint.Ball(pos - aim * 1 - side * 8, 3, fur);
        Paint.Circle(pos + aim * 4.5f, 6, cream);
        Paint.Circle(pos + aim * 9.5f, 2.3f, Paint.Outline);
        Paint.Circle(pos + aim * 3.5f + side * 4, 1.8f, Paint.Outline);
        Paint.Circle(pos + aim * 3.5f - side * 4, 1.8f, Paint.Outline);
    }
}
