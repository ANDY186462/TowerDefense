/// <summary>A corn cob that pops when it dies.</summary>
class Corn(Map map, int wave) : Enemy(map, health: 4 + wave * 1.1f, speed: 72 + wave * 3)
{
    public override float Radius => 17;
    public override Color JuiceColor => new(255, 214, 74, 255);
    public override int Reward => 10;
    public override int LivesLost => 4;

    public override IEnumerable<Enemy> SpawnOnDeath() =>
        InARow(count: 6, gap: 15, (_, travelled) => new Popcorn(Map, wave, travelled));

    protected override void DrawBody()
    {
        // The cob: a row of circles, thickest in the middle
        for (int pass = 0; pass < 2; pass++)
            for (int y = -20; y <= 14; y += 2)
            {
                float width = 13 - MathF.Pow(MathF.Abs(y + 1) / 21f, 2.2f) * 7;
                Paint.Circle(Pos + new Vector2(0, y), width + (pass == 0 ? 2 : 0), pass == 0 ? Paint.Outline : Paint.Shade(JuiceColor, -0.18f));
            }

        // Kernels in rows
        for (int row = 0; row < 8; row++)
            for (int i = -2; i <= 2; i++)
            {
                float y = -19 + row * 4.6f, width = 11 - MathF.Pow(MathF.Abs(y + 1) / 21f, 2.2f) * 7;
                Paint.Circle(Pos + new Vector2(i * width * 0.42f, y), 2.1f, (row + i) % 2 == 0 ? JuiceColor : Paint.Shade(JuiceColor, 0.3f));
            }

        // Green leaves on both sides
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Bar(Pos + new Vector2(s * 5, 15), Pos + new Vector2(s * 13, 6), 6, new Color(104, 178, 70, 255));
            Paint.Bar(Pos + new Vector2(s * 13, 6), Pos + new Vector2(s * 16, -5), 4, new Color(128, 200, 86, 255));
        }
    }
}
