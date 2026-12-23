/// <summary>One square of a chocolate bar.</summary>
class ChocolatePiece(Map map, int wave, float travelled) : Enemy(map, health: 1 + wave * 0.35f, speed: 92 + wave * 3.5f, travelled)
{
    public override float Radius => 9.5f;
    public override Color JuiceColor => new(122, 72, 44, 255);
    public override int Reward => 3;
    public override int LivesLost => 1;

    protected override void DrawBody()
    {
        Paint.RoundedBox(new Rectangle(Pos.X - 11, Pos.Y - 11, 22, 20), 4, Paint.Outline);
        Paint.RoundedBox(new Rectangle(Pos.X - 9, Pos.Y - 9, 18, 16), 3, Paint.Shade(JuiceColor, 0.22f));
        Paint.RoundedBox(new Rectangle(Pos.X - 6.5f, Pos.Y - 6.5f, 13, 11), 2, JuiceColor);
    }
}
