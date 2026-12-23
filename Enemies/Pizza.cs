/// <summary>Big and heavy. Falls apart into slices.</summary>
class Pizza(Map map, int wave) : Enemy(map, health: 12 + wave * 3, speed: 44 + wave * 2)
{
    public override float Radius => 26;
    public override Color JuiceColor => new(250, 196, 84, 255);
    public override int Reward => 30;
    public override int LivesLost => 8;

    public override IEnumerable<Enemy> SpawnOnDeath() =>
        InARow(count: 6, gap: 20, (_, travelled) => new PizzaSlice(Map, wave, travelled));

    protected override void DrawBody()
    {
        // It rolls slowly while it walks
        float turn = Travelled * 0.015f;
        Vector2 Around(float angle, float distance) => Pos + new Vector2(MathF.Cos(angle + turn), MathF.Sin(angle + turn)) * distance;

        Paint.Ball(Pos, Radius, new Color(208, 138, 66, 255));
        Paint.Circle(Pos, Radius - 5, new Color(206, 62, 44, 255));
        Paint.Circle(Pos, Radius - 6.5f, JuiceColor);

        // Lines between the slices, pepperoni and basil
        for (int i = 0; i < 6; i++)
        {
            float angle = i * MathF.Tau / 6;
            DrawLineEx(Pos, Around(angle, Radius - 6), 1.6f, Paint.Shade(JuiceColor, -0.28f));
            Paint.Circle(Around(angle + 0.52f, 13), 4.4f, new Color(150, 36, 34, 255));
            Paint.Circle(Around(angle + 0.52f, 13), 3.4f, new Color(214, 66, 54, 255));
            Paint.Circle(Around(angle + 0.2f, 16.5f), 1.7f, new Color(84, 150, 62, 255));
        }
    }
}
