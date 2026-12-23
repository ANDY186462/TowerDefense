/// <summary>Light and quick. Comes out of a corn cob.</summary>
class Popcorn(Map map, int wave, float travelled) : Enemy(map, health: 0.6f + wave * 0.2f, speed: 110 + wave * 4, travelled)
{
    public override float Radius => 8.5f;
    public override Color JuiceColor => new(255, 244, 206, 255);
    public override int Reward => 2;
    public override int LivesLost => 1;

    protected override void DrawBody()
    {
        // It hops, because it is so light
        var center = Pos - new Vector2(0, MathF.Abs(MathF.Sin(Travelled * 0.09f)) * 6);
        (float X, float Y, float R)[] puffs = [(-5.5f, 1, 5.5f), (5.5f, 0.5f, 5.5f), (0, -5, 6), (-2.5f, 5, 5), (3.5f, 5, 4.6f)];
        foreach (var (x, y, r) in puffs) Paint.Circle(center + new Vector2(x, y), r + 1.8f, Paint.Outline);
        foreach (var (x, y, r) in puffs) Paint.Circle(center + new Vector2(x, y), r, JuiceColor);
        Paint.Circle(center + new Vector2(-1, 6), 2.4f, new Color(240, 180, 70, 255));
        Paint.Circle(center + new Vector2(6, 2), 1.8f, new Color(250, 208, 120, 255));
    }
}
