/// <summary>The slices that come out of a watermelon.</summary>
class MelonSlice(Map map, int wave, float travelled) : Enemy(map, health: 1 + wave * 0.3f, speed: 90 + wave * 4, travelled)
{
    public override float Radius => 11;
    public override Color JuiceColor => new(240, 78, 92, 255);
    public override int Reward => 3;
    public override int LivesLost => 1;

    protected override void DrawBody()
    {
        // Half circles on top of each other: outline, rind, white and red
        var center = Pos + new Vector2(0, -7);
        Paint.Bar(center + new Vector2(-16, 0), center + new Vector2(16, 0), 1, Paint.Outline);
        HalfCircle(center, 18, Paint.Outline);
        HalfCircle(center, 16, new Color(64, 150, 74, 255));
        HalfCircle(center, 13.2f, new Color(228, 244, 200, 255));
        HalfCircle(center, 11.8f, JuiceColor);

        // Seeds
        foreach (float x in (float[])[-3.5f, 0, 3.5f])
            Paint.Circle(center + new Vector2(x, 9.3f - Math.Abs(x) * 0.3f), 1, Paint.Outline);
    }

    static void HalfCircle(Vector2 center, float radius, Color color) =>
        DrawCircleSector(center, radius, 0, 180, 32, color);
}
