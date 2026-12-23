/// <summary>One slice of a pizza.</summary>
class PizzaSlice(Map map, int wave, float travelled) : Enemy(map, health: 2 + wave * 0.5f, speed: 78 + wave * 3, travelled)
{
    public override float Radius => 12;
    public override Color JuiceColor => new(250, 196, 84, 255);
    public override int Reward => 4;
    public override int LivesLost => 2;

    protected override void DrawBody()
    {
        // Outline, cheese and crust. The tip points down
        Vector2 left = Pos + new Vector2(-14, -9), right = Pos + new Vector2(14, -9), tip = Pos + new Vector2(0, 17);
        DrawTriangle(left + new Vector2(-4, -2), tip + new Vector2(0, 5), right + new Vector2(4, -2), Paint.Outline);
        DrawTriangle(left, tip, right, JuiceColor);
        Paint.Bar(left + new Vector2(1, -2), right + new Vector2(-1, -2), 6, new Color(208, 138, 66, 255));

        foreach (var (x, y) in ((float, float)[])[(-7.5f, -3), (8, -2.5f), (0, 8.5f)])
            Paint.Circle(Pos + new Vector2(x, y), 3, new Color(214, 66, 54, 255));
    }
}
