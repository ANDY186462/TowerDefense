/// <summary>A wrapped sweet. The fastest one in the egg.</summary>
class Candy(Map map, int wave, float travelled) : Enemy(map, health: 4 + wave * 0.9f, speed: 130 + wave * 3.5f, travelled)
{
    public override float Radius => 11;
    public override Color JuiceColor => new(90, 200, 130, 255);
    public override int Reward => 8;
    public override int LivesLost => 2;

    protected override void DrawBody()
    {
        // Twisted paper on both sides
        foreach (int s in (int[])[-1, 1])
        {
            Vector2 inner = Pos + new Vector2(s * 8, 0), top = Pos + new Vector2(s * 21, -8), bottom = Pos + new Vector2(s * 21, 8);
            foreach (var (a, b) in ((Vector2, Vector2)[])[(inner, top), (top, bottom), (bottom, inner)]) DrawLineEx(a, b, 4, Paint.Outline);
            if (s > 0) DrawTriangle(inner, bottom, top, JuiceColor);
            else DrawTriangle(inner, top, bottom, JuiceColor);
            DrawLineEx(inner, Pos + new Vector2(s * 19, 0), 1.6f, Color.White);
        }

        Paint.Ball(Pos, Radius, JuiceColor);
        foreach (float x in (float[])[-5.5f, 0, 5.5f])
            DrawLineEx(Pos + new Vector2(x - 2, 8 - MathF.Abs(x) * 0.5f), Pos + new Vector2(x + 2, -8 + MathF.Abs(x) * 0.5f), 2.2f, Color.White);
    }
}
