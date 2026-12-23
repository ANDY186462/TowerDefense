/// <summary>A fast sweet on a stick.</summary>
class Lollipop(Map map, int wave, float travelled) : Enemy(map, health: 5 + wave * 1.2f, speed: 104 + wave * 3, travelled)
{
    public override float Radius => 14;
    public override Color JuiceColor => new(255, 130, 190, 255);
    public override int Reward => 10;
    public override int LivesLost => 2;

    protected override void DrawBody()
    {
        Paint.Bar(Pos + new Vector2(0, 10), Pos + new Vector2(0, 24), 3, Color.White);
        Paint.Ball(Pos, Radius, JuiceColor);

        // A spiral that turns while it runs
        for (float t = 0.6f; t < 11.5f; t += 0.35f)
        {
            Vector2 Point(float a) => Pos + new Vector2(MathF.Cos(a + Travelled * 0.05f), MathF.Sin(a + Travelled * 0.05f)) * a * 1.02f;
            DrawLineEx(Point(t), Point(t + 0.4f), 3, Color.White);
        }
    }
}
