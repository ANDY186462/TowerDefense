/// <summary>Throws acorns very quickly.</summary>
class Squirrel : Tower
{
    float damage = 0.7f, splash = 0;

    public override string Name => "Squirrel";
    public override int Cost => 150;
    public override Color Color => new(176, 112, 58, 255);
    public override string DamageText => Number(damage);

    public Squirrel(Vector2 pos) : base(pos)
    {
        Range = 130 * Settings.RangeFactor;
        Cooldown = 0.35f;
        Paths =
        [
            new UpgradePath("Acorns",
                new("Hard Acorns", "+0.3 damage", 90, () => damage += 0.3f),
                new("Two Paws", "Hits 2 enemies at once", 220, () => Targets = 2),
                new("Golden Acorns", "+1 damage", 480, () => damage += 1),
                new("Exploding Acorns", "Hits everything close by", 1200, () => (splash, damage) = (45, damage + 0.5f))),
            new UpgradePath("Energy",
                new("Light Snack", "20% faster", 100, () => Cooldown /= 1.2f),
                new("Tall Tree", "25% longer range", 150, () => Range *= 1.25f),
                new("Sugar Rush", "40% faster", 400, () => Cooldown /= 1.4f),
                new("Too Much Coffee", "Twice as fast", 800, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, splash)) Damage(e, damage);
    }

    protected override void DrawShot(Vector2 pos, Vector2 direction)
    {
        int level = Paths[0].Level;
        DrawAcorn(pos, direction, 5 + level * 0.4f, level >= 3 ? Outfit.Gold : Color, hasFuse: level == 4);
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears
        var fur = new Color(214, 116, 52, 255);
        var cream = new Color(250, 222, 180, 255);
        var acorn = first >= 3 ? Outfit.Gold : Color;

        if (second == 4)
        {
            // So much coffee that it shakes
            float time = (float)GetTime();
            pos += new Vector2(MathF.Sin(time * 50), MathF.Cos(time * 43)) * 0.8f;
            Outfit.Glow(pos, 32, new Color(255, 230, 80, 255));
        }

        // Bushy tail that gets bigger with more energy
        float tail = 9 + second * 1.2f;
        Paint.Ball(pos - aim * (13 + second) + side * 5, tail, fur);
        Paint.Circle(pos - aim * (16 + second) + side * 7, tail * 0.45f, cream);

        // Paws with acorns
        Paint.Ball(pos + aim * 9 + side * 9, 4, fur);
        Paint.Ball(pos + aim * 9 - side * 9, 4, fur);
        DrawAcorn(pos + aim * 14 - side * 9, aim, 4.5f + first * 0.5f, acorn, hasFuse: first == 4);
        if (first >= 2) DrawAcorn(pos + aim * 14 + side * 9, aim, 4.5f + first * 0.5f, acorn, hasFuse: first == 4);

        // Ears and head
        Paint.Ball(pos - aim * 3 + side * 9, 4.5f, fur);
        Paint.Ball(pos - aim * 3 - side * 9, 4.5f, fur);
        Paint.Ball(pos, 10.5f, fur);

        // Cheeks full of snacks
        if (second >= 1)
        {
            Paint.Ball(pos + aim * 5 + side * 5, 4, cream);
            Paint.Ball(pos + aim * 5 - side * 5, 4, cream);
        }
        Paint.Circle(pos + aim * 5, 4.5f, cream);
        Paint.Circle(pos + aim * 8, 1.8f, Paint.Outline);

        // Eyes: wide open after too much coffee
        foreach (int s in (int[])[-1, 1])
        {
            var eye = pos + aim * 2 + side * s * 5;
            if (second == 4)
            {
                Paint.Circle(eye, 4.6f, Paint.Outline);
                Paint.Circle(eye, 3.6f, Color.White);
            }
            Paint.Circle(eye, second == 4 ? 1.1f : 2, Paint.Outline);
        }

        if (second >= 3) Outfit.Headband(pos - aim * 3, aim, 9.5f, new Color(60, 170, 220, 255));

        // Pirate hat for the one with the bombs
        if (first == 4)
        {
            Paint.Bar(pos - aim * 4 - side * 11, pos - aim * 4 + side * 11, 7, new Color(44, 42, 58, 255));
            Paint.Ball(pos - aim * 5, 7, new Color(44, 42, 58, 255));
            DrawLineEx(pos - aim * 1.2f - side * 10, pos - aim * 1.2f + side * 10, 1.8f, Outfit.Gold);
            Paint.Circle(pos - aim * 5, 2.8f, Color.White);
        }
    }

    static void DrawAcorn(Vector2 pos, Vector2 aim, float size, Color color, bool hasFuse)
    {
        Paint.Ball(pos, size, color);
        Paint.Circle(pos - aim * size * 0.5f, size * 0.62f, Paint.Shade(color, -0.45f));
        if (!hasFuse) return;

        var spark = pos + new Vector2(4, -size - 3);
        DrawLineEx(pos + new Vector2(1, -size), spark, 1.6f, Paint.Outline);
        Outfit.Flames(spark, new Vector2(0, -1), 2.6f);
    }
}
