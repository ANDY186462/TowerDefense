/// <summary>The ordinary enemy. Also falls out of burgers and pizza slices.</summary>
class Tomato(Map map, int wave, float travelled = 0) : Enemy(map, health: 2 + wave, speed: 70 + wave * 4, travelled)
{
    // Tomatoes that fall out of other food are worth less
    readonly int reward = travelled > 0 ? 4 : 10;

    public override float Radius => 15;
    public override Color JuiceColor => new(228, 66, 56, 255);
    public override int Reward => reward;
    public override int LivesLost => 2;

    protected override void DrawBody()
    {
        Paint.Ball(Pos, Radius, JuiceColor);

        // Green leaves and stem on top
        var green = new Color(92, 176, 72, 255);
        var top = Pos + new Vector2(0, -12);
        foreach (float x in (float[])[-9, -4.5f, 4.5f, 9])
            Paint.Bar(top, top + new Vector2(x, 4 - Math.Abs(x) * 0.25f), 2.6f, green);
        Paint.Bar(top, top + new Vector2(1.5f, -5), 2.6f, green);
    }
}
