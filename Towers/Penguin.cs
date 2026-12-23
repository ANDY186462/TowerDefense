/// <summary>Throws snowballs that freeze enemies so they stand completely still.</summary>
class Penguin : Tower
{
    float damage = 1, freezeSeconds = 2, area = 0;
    bool brittle;

    public override string Name => "Penguin";
    public override int Cost => 150;
    public override Color Color => new(225, 243, 255, 255);
    public override string DamageText => Number(damage);
    protected override Sfx AttackSound => Sfx.Snow;

    public Penguin(Vector2 pos) : base(pos)
    {
        Range = 120 * Settings.RangeFactor;
        Cooldown = 1.6f;
        Paths =
        [
            new UpgradePath("Ice",
                new("Cold Snow", "Freezes 0.5 s longer", 100, () => freezeSeconds += 0.5f),
                new("Colder Snow", "Freezes 0.5 s longer", 180, () => freezeSeconds += 0.5f),
                new("Snow Burst", "Freezes everything close by", 480, () => area = 45),
                new("Ice Age", "Huge area, 1 s longer", 1200, () => (area, freezeSeconds) = (85, freezeSeconds + 1))),
            new UpgradePath("Throwing",
                new("Strong Flippers", "16% longer range", 80, () => Range *= 1.16f),
                new("Fast Flippers", "25% faster", 140, () => Cooldown /= 1.25f),
                new("Hard Snow", "+5 damage", 350, () => damage += 5),
                new("Brittle Ice", "Frozen food takes +50% damage", 700, () => brittle = true)),
        ];
    }

    protected override void OnHit(Enemy enemy)
    {
        foreach (var e in HitArea(enemy, area))
        {
            Damage(e, damage);
            e.Freeze(freezeSeconds, brittle);
        }
    }

    // Choose enemies that can be frozen before the others
    protected override float Priority(Enemy enemy) => enemy.Progress + (enemy.CanBeFrozen ? 100_000 : 0);

    protected override void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        var side = new Vector2(-aim.Y, aim.X);
        int first = Paths[0].Level, second = Paths[1].Level; // decides which equipment it wears
        var dark = new Color(58, 66, 98, 255);
        var orange = new Color(250, 160, 50, 255);
        var ice = new Color(130, 215, 255, 255);

        if (first == 4) Outfit.Glow(pos, 36, ice);

        // Jetpack
        if (second >= 3)
            foreach (int s in (int[])[-1, 1])
            {
                if (second == 4) Outfit.Flames(pos - aim * 20 + side * s * 5, -aim, 5);
                Paint.Bar(pos - aim * 8 + side * s * 5, pos - aim * 17 + side * s * 5, 7, second == 4 ? Outfit.Red : Outfit.Steel);
            }

        // Tail and flippers. The flippers grow with the second path
        Paint.Ball(pos - aim * 11, 4, dark);
        float reach = second >= 1 ? 16 : 13;
        foreach (int s in (int[])[-1, 1])
            Paint.Bar(pos + side * s * 9, pos + side * s * reach + aim * 8, second >= 1 ? 6.5f : 5, dark);

        // Snowballs: bigger, icy and at last one in each flipper
        var ball = first >= 2 || second >= 3 ? ice : Color;
        Paint.Ball(pos - side * reach + aim * 12, 5 + first * 0.8f, ball);
        if (first >= 3) Paint.Ball(pos + side * reach + aim * 12, 5 + first * 0.8f, ball);

        // Head, white face and beak
        Paint.Ball(pos, 11.5f, dark);
        Paint.Circle(pos + aim * 3.5f + side * 3.6f, 5, Color.White);
        Paint.Circle(pos + aim * 3.5f - side * 3.6f, 5, Color.White);
        Paint.Bar(pos + aim * 8, pos + aim * 13, 4, orange);
        Paint.Circle(pos + aim * 4.5f + side * 4, 1.9f, Paint.Outline);
        Paint.Circle(pos + aim * 4.5f - side * 4, 1.9f, Paint.Outline);

        if (second >= 2) Outfit.Glasses(pos + aim * 4.5f, aim, 4, 3.2f, orange, second == 4 ? new Color(255, 120, 90, 255) : ice);

        // Woolly hat, or the crown of the ice king
        if (first is 1 or 2 or 3)
        {
            Paint.Ball(pos - aim * 6, 7.5f, first == 1 ? new Color(70, 140, 225, 255) : new Color(60, 180, 215, 255));
            Paint.Ball(pos - aim * 7, 3.5f, Color.White);
        }
        if (first == 4) Outfit.Crown(pos - aim * 7, 5.5f, ice, Color.White);
    }
}
