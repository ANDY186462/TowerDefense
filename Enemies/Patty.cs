/// <summary>The meat of the burger. Slow, but tough.</summary>
class Patty(Map map, int wave, float travelled) : Enemy(map, health: 16 + wave * 4, speed: 52 + wave * 2, travelled)
{
    public override float Radius => 18;
    public override Color JuiceColor => new(124, 72, 48, 255);
    public override int Reward => 12;
    public override int LivesLost => 4;

    protected override void DrawBody()
    {
        // An uneven, thick disc
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < 9; i++)
            {
                float angle = i * MathF.Tau / 9;
                var edge = Pos + new Vector2(MathF.Cos(angle) * 13, MathF.Sin(angle) * 10);
                Paint.Circle(edge, pass == 0 ? 9 : 7, pass == 0 ? Paint.Outline : Paint.Shade(JuiceColor, i % 3 * -0.08f));
            }
        Paint.RoundedBox(new Rectangle(Pos.X - 15, Pos.Y - 12, 30, 24), 10, JuiceColor);

        // Grill marks and a little shine
        for (int i = -1; i <= 1; i++)
            DrawLineEx(Pos + new Vector2(i * 9 - 5, 14), Pos + new Vector2(i * 9 + 5, -14), 3, Paint.Shade(JuiceColor, -0.45f));
        Paint.Circle(Pos + new Vector2(-11, -9), 2.4f, Fade(Color.White, 0.35f));
    }
}
