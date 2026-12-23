/// <summary>A soft wedge of cheese. Comes out of burgers and pizza slices.</summary>
class Cheese(Map map, int wave, float travelled) : Enemy(map, health: 6 + wave * 1.3f, speed: 68 + wave * 2.5f, travelled)
{
    public override float Radius => 13;
    public override Color JuiceColor => new(255, 206, 74, 255);
    public override int Reward => 4;
    public override int LivesLost => 2;

    protected override void DrawBody()
    {
        // The wedge seen from the side: a light top and a front with holes
        Vector2 tip = Pos + new Vector2(-17, -4), backTop = Pos + new Vector2(8, -15), corner = Pos + new Vector2(17, -5);
        Vector2 down = new(0, 16);
        foreach (var (a, b) in ((Vector2, Vector2)[])[(tip, backTop), (backTop, corner), (corner, corner + down), (corner + down, tip + down), (tip + down, tip)])
        {
            DrawLineEx(a, b, 5, Paint.Outline);
            Paint.Circle(a, 2.5f, Paint.Outline);
        }
        DrawTriangle(backTop, tip, corner, Paint.Shade(JuiceColor, 0.45f));
        DrawTriangle(tip, tip + down, corner, JuiceColor);
        DrawTriangle(corner, tip + down, corner + down, JuiceColor);
        DrawLineEx(tip, corner, 1.6f, Paint.Shade(JuiceColor, -0.2f));

        foreach (var (x, y, r) in ((float, float, float)[])[(-10, 7, 2.6f), (1, 9, 2), (11, 6.5f, 2.8f), (4, -10, 1.8f)])
            Paint.Circle(Pos + new Vector2(x, y), r, Paint.Shade(JuiceColor, -0.25f));
    }
}
