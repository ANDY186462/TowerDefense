/// <summary>Soft and bouncy, but tough.</summary>
class GummyBear(Map map, int wave, float travelled) : Enemy(map, health: 7 + wave * 1.7f, speed: 74 + wave * 2.5f, travelled)
{
    public override float Radius => 14;
    public override Color JuiceColor => new(240, 70, 90, 255);
    public override int Reward => 12;
    public override int LivesLost => 3;

    protected override void DrawBody()
    {
        // It gets flatter and taller while it bounces
        float bounce = MathF.Sin(Travelled * 0.12f) * 1.6f;
        (float X, float Y, float R)[] parts =
            [(-7, -15, 4.5f), (7, -15, 4.5f), (-11, 3, 4.6f), (11, 3, 4.6f), (-7, 12, 5.5f), (7, 12, 5.5f), (0, 5, 11), (0, -7, 10.5f)];

        Vector2 Part(float x, float y) => Pos + new Vector2(x * (1 + bounce * 0.03f), y - bounce);
        foreach (var (x, y, r) in parts) Paint.Circle(Part(x, y), r + 2, Paint.Outline);
        foreach (var (x, y, r) in parts) Paint.Circle(Part(x, y), r, JuiceColor);
        Paint.Circle(Part(0, 6), 7, Paint.Shade(JuiceColor, 0.18f));
        Paint.Circle(Part(-4, -13), 2.2f, Fade(Color.White, 0.6f));
        Paint.Circle(Part(0, -1), 1.8f, Paint.Outline);
    }
}
