/// <summary>Light and rather quick. Comes out of a burger.</summary>
class Lettuce(Map map, int wave, float travelled) : Enemy(map, health: 4 + wave * 0.9f, speed: 86 + wave * 3.5f, travelled)
{
    public override float Radius => 14;
    public override Color JuiceColor => new(128, 204, 82, 255);
    public override int Reward => 4;
    public override int LivesLost => 2;

    protected override void DrawBody()
    {
        // A frilly edge that flutters while it runs
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < 11; i++)
            {
                float angle = i * MathF.Tau / 11;
                float distance = 12 + MathF.Sin(Travelled * 0.15f + i * 2) * 1.6f;
                var edge = Pos + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;
                Paint.Circle(edge, pass == 0 ? 6.8f : 4.8f, pass == 0 ? Paint.Outline : Paint.Shade(JuiceColor, i % 2 * -0.12f));
            }
        Paint.Circle(Pos, 12, JuiceColor);
        Paint.Circle(Pos, 8, Paint.Shade(JuiceColor, 0.3f));

        // Veins
        var vein = Paint.Shade(JuiceColor, 0.6f);
        DrawLineEx(Pos + new Vector2(0, 14), Pos + new Vector2(0, -12), 2.4f, vein);
        foreach (int s in (int[])[-1, 1])
        {
            DrawLineEx(Pos + new Vector2(0, 11), Pos + new Vector2(s * 9, 6), 1.8f, vein);
            DrawLineEx(Pos + new Vector2(0, -6), Pos + new Vector2(s * 8, -11), 1.8f, vein);
        }
    }
}
