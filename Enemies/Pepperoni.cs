/// <summary>Small and extremely fast. Falls off pizza slices.</summary>
class Pepperoni(Map map, int wave, float travelled) : Enemy(map, health: 2 + wave * 0.5f, speed: 155 + wave * 5, travelled)
{
    public override float Radius => 9.5f;
    public override Color JuiceColor => new(214, 66, 54, 255);
    public override int Reward => 3;
    public override int LivesLost => 1;

    protected override void DrawBody()
    {
        // Speed lines behind it
        var side = new Vector2(-Direction.Y, Direction.X);
        for (int i = -1; i <= 1; i++)
        {
            var start = Pos - Direction * 13 + side * i * 6;
            DrawLineEx(start, start - Direction * (i == 0 ? 15 : 9), 2.4f, Fade(JuiceColor, 0.6f));
        }

        // It rolls like a wheel
        Paint.Circle(Pos, 12, Paint.Outline);
        Paint.Circle(Pos, 10, Paint.Shade(JuiceColor, -0.3f));
        Paint.Circle(Pos, 8.4f, JuiceColor);
        for (int i = 0; i < 5; i++)
        {
            float angle = i * MathF.Tau / 5 + Travelled * 0.08f;
            Paint.Circle(Pos + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 5.8f, 1.5f, Paint.Shade(JuiceColor, i % 2 == 0 ? 0.45f : -0.35f));
        }
    }
}
