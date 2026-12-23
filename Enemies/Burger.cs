/// <summary>Slow and very tough. Falls apart into everything it is made of. Costs many lives if it gets through.</summary>
class Burger(Map map, int wave, float travelled = 0) : Enemy(map, health: wave * 8, speed: 40 + wave * 2, travelled)
{
    public override float Radius => 23;
    public override Color JuiceColor => new(226, 154, 74, 255);
    public override int Reward => 40;
    public override int LivesLost => 10;

    public override IEnumerable<Enemy> SpawnOnDeath() =>
        InARow(count: 4, gap: 30, (i, travelled) => i switch
        {
            0 => new Lettuce(Map, wave, travelled),
            1 => new Tomato(Map, wave, travelled),
            2 => new Cheese(Map, wave, travelled),
            _ => new Patty(Map, wave, travelled),
        });

    protected override void DrawBody()
    {
        var bun = JuiceColor;
        var lettuce = new Color(126, 200, 80, 255);

        // From the bottom up
        Layer(y: 11, width: 42, height: 11, Paint.Shade(bun, -0.08f));
        Layer(y: 5, width: 47, height: 9, new Color(112, 64, 44, 255));

        // Cheese that hangs over the edge
        var cheese = new Color(255, 205, 70, 255);
        Paint.RoundedBox(new Rectangle(Pos.X - 21, Pos.Y + 3, 42, 4), 2, cheese);
        DrawTriangle(Pos + new Vector2(6, 6), Pos + new Vector2(12, 13), Pos + new Vector2(18, 6), cheese);

        // Wavy lettuce
        for (int x = -20; x <= 20; x += 8) Paint.Circle(Pos + new Vector2(x, 1), 5.5f, Paint.Outline);
        for (int x = -20; x <= 20; x += 8) Paint.Circle(Pos + new Vector2(x, 1), 3.8f, lettuce);

        // Top bun with sesame seeds
        DrawCircleSector(Pos + new Vector2(0, 1), 24, 180, 360, 48, Paint.Outline);
        DrawCircleSector(Pos + new Vector2(0, -1), 21.5f, 180, 360, 48, bun);
        foreach (var seed in (Vector2[])[new(-11, -14), new(-3, -18), new(6, -17), new(13, -12)])
            DrawLineEx(Pos + seed, Pos + seed + new Vector2(2.5f, 1), 2.2f, new Color(255, 240, 205, 255));
    }

    void Layer(float y, float width, float height, Color color)
    {
        Paint.RoundedBox(new Rectangle(Pos.X - width / 2 - 2, Pos.Y + y - 2, width + 4, height + 4), 6, Paint.Outline);
        Paint.RoundedBox(new Rectangle(Pos.X - width / 2, Pos.Y + y, width, height), 4, color);
    }
}
