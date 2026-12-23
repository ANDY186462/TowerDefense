/// <summary>A big melon that falls apart into slices when it dies.</summary>
class Watermelon(Map map, int wave) : Enemy(map, health: 4 + wave * 1.2f, speed: 55 + wave * 3)
{
    const int Slices = 4;

    public override float Radius => 21;
    public override Color JuiceColor => new(240, 78, 92, 255);
    public override int Reward => 10;

    public override IEnumerable<Enemy> SpawnOnDeath()
    {
        // Spread the slices out along the path, never before the start of it
        for (int i = 0; i < Slices; i++)
            yield return new MelonSlice(Map, wave, Math.Max(0, Travelled + 24 - i * 24));
    }

    protected override void DrawBody()
    {
        var light = new Color(112, 190, 84, 255);
        Paint.Ball(Pos, Radius, light);

        // Stripes that follow the round shape, like lines on a globe
        var dark = new Color(42, 116, 62, 255);
        foreach (float x in (float[])[-0.82f, -0.42f, 0, 0.42f, 0.82f])
        {
            Vector2 Point(float t) => Pos + new Vector2(
                x * MathF.Cos(t) * (Radius - 3) + MathF.Sin(t * 9) * 1.2f,
                MathF.Sin(t) * (Radius - 3));
            for (float t = -1.3f; t < 1.3f; t += 0.1f)
                DrawLineEx(Point(t), Point(t + 0.12f), 3.4f * MathF.Cos(t) + 0.6f, dark);
        }

        Paint.Bar(Pos + new Vector2(0, -20), Pos + new Vector2(4, -26), 2.6f, new Color(120, 150, 70, 255));
        Paint.Circle(Pos + new Vector2(-9, -11), 3.5f, Fade(Color.White, 0.4f));
    }
}
