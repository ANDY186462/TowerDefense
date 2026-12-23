/// <summary>Breaks into pieces when it dies.</summary>
class ChocolateBar(Map map, int wave, float travelled) : Enemy(map, health: 9 + wave * 2.2f, speed: 58 + wave * 2, travelled)
{
    public override float Radius => 17;
    public override Color JuiceColor => new(122, 72, 44, 255);
    public override int Reward => 15;
    public override int LivesLost => 4;

    public override IEnumerable<Enemy> SpawnOnDeath() =>
        InARow(count: 6, gap: 15, (_, travelled) => new ChocolatePiece(Map, wave, travelled));

    protected override void DrawBody()
    {
        var area = new Rectangle(Pos.X - 15, Pos.Y - 21, 30, 38);
        Paint.RoundedBox(new Rectangle(area.X - 2, area.Y - 2, area.Width + 4, area.Height + 4), 5, Paint.Outline);
        Paint.RoundedBox(area, 3, JuiceColor);

        // Squares
        for (int row = 0; row < 4; row++)
            for (int column = 0; column < 3; column++)
            {
                var square = new Rectangle(area.X + 1.5f + column * 9.3f, area.Y + 1.5f + row * 9, 8, 7.6f);
                Paint.RoundedBox(square, 1.5f, Paint.Shade(JuiceColor, 0.16f));
                Paint.RoundedBox(new Rectangle(square.X + 1.5f, square.Y + 1.5f, 5, 4.6f), 1, JuiceColor);
            }

        // Silver foil and red paper around the lower half
        Paint.RoundedBox(new Rectangle(area.X - 1, area.Y + 21, area.Width + 2, 18), 2, new Color(214, 220, 232, 255));
        Paint.RoundedBox(new Rectangle(area.X - 1, area.Y + 25, area.Width + 2, 14), 2, new Color(214, 60, 74, 255));
        DrawLineEx(new Vector2(area.X, area.Y + 32), new Vector2(area.X + area.Width, area.Y + 32), 2.4f, new Color(255, 205, 90, 255));
    }
}
