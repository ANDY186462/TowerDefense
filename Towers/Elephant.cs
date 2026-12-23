/// <summary>Slow, but hits hard with big balls of water.</summary>
class Elephant : Tower
{
    float damage = 4, splash = 0, slowSeconds = 0;

    public override string Name => "Elephant";
    public override int Cost => 220;
    public override Color Color => new(90, 180, 245, 255);
    public override string DamageText => Number(damage);
    protected override Sfx AttackSound => Sfx.Water;

    public Elephant(Vector2 pos) : base(pos)
    {
        Range = 170 * Settings.RangeFactor;
        Cooldown = 1.5f;
        Paths =
        [
            new UpgradePath("Water",
                new("Splash", "Hits everything close by", 180, () => splash = 40),
                new("Big Splash", "50% bigger splash", 250, () => splash = 60),
                new("Heavy Water", "+5 damage", 550, () => damage += 5),
                new("Tsunami", "Huge splash, +8 damage", 1500, () => (splash, damage) = (100, damage + 8))),
            new UpgradePath("Trunk",
                new("Long Trunk", "16% longer range", 120, () => Range *= 1.16f),
                new("Strong Lungs", "25% faster", 220, () => Cooldown /= 1.25f),
                new("Slippery Water", "Slows food for 2 seconds", 400, () => slowSeconds = 2),
                new("Fire Hose", "Twice as fast", 1100, () => Cooldown /= 2)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, splash))
        {
            Damage(e, damage);
            if (slowSeconds > 0) e.Slow(slowSeconds);
        }
    }

    protected override void DrawShot(Vector2 pos, Vector2 direction)
    {
        for (int i = 5; i > 0; i--)
            Paint.Circle(pos - direction * i * 5, 7 - i, Fade(Color, 0.6f - i * 0.08f));
        Paint.Ball(pos, 8.5f, Color);
    }

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears
        var skin = new Color(150, 160, 184, 255);
        var pink = new Color(232, 170, 180, 255);

        if (first == 4) Outfit.Glow(pos, 36, Color);

        // Water tanks on its back
        if (first >= 2)
            foreach (int s in (int[])[-1, 1])
                Paint.Bar(pos - aim * 9 + side * s * 5, pos - aim * 17 + side * s * 5, 7, first >= 3 ? new Color(40, 110, 220, 255) : Color);

        // Big ears
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Ball(pos - aim * 2 + side * s * 12.5f, 8.5f, skin);
            Paint.Circle(pos - aim * 1.5f + side * s * 13, 5, pink);
        }

        // Tusks: long and golden after the third upgrade
        float tusk = first >= 3 ? 21 : 15;
        foreach (int s in (int[])[-1, 1])
            Paint.Bar(pos + aim * 8 + side * s * 5, pos + aim * tusk + side * s * (first >= 3 ? 9 : 6.5f), 2.6f, first >= 3 ? Outfit.Gold : Color.White);

        // Head and trunk. The trunk is a row of circles that get smaller
        Paint.Ball(pos, 11.5f, skin);
        int parts = second >= 1 ? 11 : 8;
        for (int i = 0; i <= parts; i++) Paint.Circle(pos + aim * (7 + i * 2), 6.4f - i * 0.2f, Paint.Outline);
        for (int i = 0; i <= parts; i++) Paint.Circle(pos + aim * (7 + i * 2), 4.6f - i * 0.2f, skin);
        for (int i = 2; i <= parts - 2; i += 2)
            DrawLineEx(pos + aim * (7 + i * 2) + side * 2.6f, pos + aim * (7 + i * 2) - side * 2.6f, second >= 3 ? 1.8f : 1,
                second >= 3 ? Color : Paint.Shade(skin, -0.3f));

        // Water at the end of the trunk, or a brass nozzle
        var tip = pos + aim * (7.5f + parts * 2);
        if (second == 4) Paint.Bar(tip - aim * 3, tip + aim * 3, 8, Outfit.Gold);
        if (first >= 1) Paint.Ball(tip + aim * 2, 4 + first, Color);
        else Paint.Circle(tip, 2, Color);

        Paint.Circle(pos + aim * 1.5f + side * 7.5f, 1.9f, Paint.Outline);
        Paint.Circle(pos + aim * 1.5f - side * 7.5f, 1.9f, Paint.Outline);

        // On its head: a cloth, a fire helmet or the crown of the sea
        if (second is 2 or 3 && first < 4) Outfit.Helmet(pos - aim * 3, aim, 6.5f, Outfit.Red, Outfit.Gold);
        if (second == 4)
        {
            Paint.Ball(pos - aim * 3, 10.5f, Outfit.Red);
            Outfit.Helmet(pos - aim * 3, aim, 7, Outfit.Red, Outfit.Gold);
            Paint.Ball(pos + aim * 4, 3, Outfit.Gold);
        }
        if (first == 4) Outfit.Crown(pos - aim * 4.5f, 5, Outfit.Gold, new Color(80, 230, 230, 255));
    }
}
