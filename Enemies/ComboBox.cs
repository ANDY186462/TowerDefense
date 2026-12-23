/// <summary>A boss: a take-away box with two burgers and french fries inside.</summary>
class ComboBox(Map map, int wave) : Enemy(map, health: 150 + wave * 30, speed: 30 + wave * 0.7f)
{
    public override float Radius => 33;
    public override Color JuiceColor => new(52, 170, 172, 255);
    public override int Reward => 120;
    public override int LivesLost => 25;

    public override IEnumerable<Enemy> SpawnOnDeath() =>
        InARow(count: 3, gap: 46, (i, travelled) => i == 1
            ? new FrenchFries(Map, wave, travelled)
            : new Burger(Map, wave, travelled));

    protected override void DrawBody()
    {
        var teal = JuiceColor;
        var cream = new Color(255, 240, 210, 255);
        var plum = new Color(112, 62, 122, 255);
        Vector2 At(float x, float y) => Pos + new Vector2(x, y);

        // A rope handle on top
        DrawRing(At(0, -37), 9, 15, 180, 360, 32, Paint.Outline);
        DrawRing(At(0, -37), 10.5f, 13.5f, 180, 360, 32, new Color(226, 178, 112, 255));

        // The folded lid
        DrawTriangle(At(-24, -39), At(-37, -17), At(37, -17), Paint.Outline);
        DrawTriangle(At(-24, -39), At(37, -17), At(24, -39), Paint.Outline);
        DrawTriangle(At(-22, -36), At(-33, -18), At(33, -18), Paint.Shade(teal, 0.25f));
        DrawTriangle(At(-22, -36), At(33, -18), At(22, -36), Paint.Shade(teal, 0.25f));
        Paint.RoundedBox(new Rectangle(Pos.X - 9, Pos.Y - 29, 18, 5), 2.5f, Paint.Shade(teal, -0.4f));

        // The box itself, with a wavy cream band
        Paint.RoundedBox(new Rectangle(Pos.X - 37, Pos.Y - 20, 74, 54), 7, Paint.Outline);
        Paint.RoundedBox(new Rectangle(Pos.X - 34.5f, Pos.Y - 17.5f, 69, 49), 5, teal);
        DrawRectangleRec(new Rectangle(Pos.X - 34.5f, Pos.Y + 14, 69, 11), cream);
        for (int i = 0; i < 7; i++) Paint.Circle(At(-29.5f + i * 9.85f, 14), 4.9f, cream);

        // A paw print, because the animals want their food back
        Paint.Circle(At(0, 20), 4.4f, plum);
        foreach (var (x, y) in ((float, float)[])[(-6, 15), (-2.2f, 12.4f), (2.2f, 12.4f), (6, 15)])
            Paint.Circle(At(x, y), 2, plum);
        DrawLineEx(At(-30, -12), At(-30, 6), 3, Fade(Color.White, 0.35f));
    }
}
