/// <summary>Fast, but dies quickly.</summary>
class Chili(Map map, int wave) : Enemy(map, health: 1 + wave * 0.5f, speed: 125 + wave * 5)
{
    public override float Radius => 11;
    public override Color JuiceColor => new(240, 88, 36, 255);
    public override int Reward => 12;
    public override int LivesLost => 2;

    protected override void DrawBody()
    {
        var side = new Vector2(-Direction.Y, Direction.X);

        // Flames behind it that flicker while it runs
        for (int i = 0; i < 4; i++)
        {
            float flicker = MathF.Sin(Travelled * 0.2f + i * 2) * 3;
            var flame = i % 2 == 0 ? new Color(255, 200, 70, 255) : new Color(255, 140, 40, 255);
            Paint.Circle(Pos - Direction * (24 + i * 4) + side * flicker, 5 - i, Fade(flame, 0.8f));
        }

        // The body is a curved row of circles that ends in a point
        Vector2 Part(int i) => Pos - Direction * i * 2.6f + side * i * i * 0.07f;
        for (int i = 9; i >= 0; i--) Paint.Circle(Part(i), 11.5f - i * 0.95f, Paint.Outline);
        for (int i = 9; i >= 0; i--) Paint.Circle(Part(i), 9.5f - i * 0.95f, JuiceColor);

        var top = Pos + new Vector2(0, -9);
        Paint.Bar(top, top + new Vector2(2, -6), 3, new Color(92, 176, 72, 255));
        Paint.Circle(Pos + new Vector2(-4, -6), 1.8f, Fade(Color.White, 0.5f));
    }
}
