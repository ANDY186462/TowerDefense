/// <summary>The boss: a huge egg full of sweets.</summary>
class EasterEgg(Map map, int wave) : Enemy(map, health: 150 + wave * 30, speed: 26 + wave * 0.6f)
{
    public override float Radius => 36;
    public override Color JuiceColor => new(255, 150, 190, 255);
    public override int Reward => 150;
    public override int LivesLost => 30;
    public override Sfx DeathSound => Sfx.EggCrack;

    // One of each kind of sweets
    public override IEnumerable<Enemy> SpawnOnDeath() =>
        InARow(count: 4, gap: 34, (i, travelled) => i switch
        {
            0 => new Candy(Map, wave, travelled),
            1 => new Lollipop(Map, wave, travelled),
            2 => new GummyBear(Map, wave, travelled),
            _ => new ChocolateBar(Map, wave, travelled),
        });

    protected override void DrawBody()
    {
        // The egg is drawn as thin lines from top to bottom, so every band can have its own colour
        for (int pass = 0; pass < 2; pass++)
            for (float t = -1; t <= 1; t += 0.012f)
                DrawLineEx(Edge(t, -1, pass == 0 ? 2.5f : 0), Edge(t, 1, pass == 0 ? 2.5f : 0), pass == 0 ? 2.4f : 1.4f,
                    pass == 0 ? Paint.Outline : BandColor(t));

        // Zigzag, dots and a shiny spot
        for (int i = 0; i < 10; i++)
        {
            float x1 = -0.95f + i * 0.19f, x2 = x1 + 0.19f;
            DrawLineEx(Inside(0.42f + i % 2 * 0.14f, x1), Inside(0.42f + (i + 1) % 2 * 0.14f, x2), 3, Color.White);
        }
        for (int i = -3; i <= 3; i++) Paint.Circle(Inside(-0.62f, i * 0.27f), 2.8f, new Color(255, 236, 120, 255));
        for (int i = -4; i <= 4; i++) Paint.Circle(Inside(0.8f, i * 0.22f), 2.2f, Color.White);
        Paint.Circle(Pos + new Vector2(-13, -26), 5, Fade(Color.White, 0.55f));

        // Bow on top
        var top = Pos + new Vector2(0, -44);
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Ball(top + new Vector2(s * 9, -2), 6.5f, new Color(255, 205, 80, 255));
            Paint.Bar(top, top + new Vector2(s * 8, 10), 3.5f, new Color(255, 205, 80, 255));
        }
        Paint.Ball(top, 4.5f, new Color(255, 170, 60, 255));
    }

    // t goes from -1 at the top to 1 at the bottom. The egg is widest a little below the middle
    static float HalfWidth(float t) => MathF.Sqrt(Math.Max(0, 1 - t * t)) * (31 + 5 * t);
    Vector2 Edge(float t, int side, float extra) => Pos + new Vector2(side * (HalfWidth(t) + extra), t * (43 + extra) - 2);
    Vector2 Inside(float t, float x) => Pos + new Vector2(x * HalfWidth(t), t * 43 - 2);

    Color BandColor(float t) => t switch
    {
        < -0.72f => new Color(255, 120, 170, 255),
        < -0.5f => new Color(120, 90, 200, 255),
        < 0.34f => new Color(110, 205, 235, 255),
        < 0.64f => new Color(255, 120, 170, 255),
        _ => new Color(250, 200, 80, 255),
    };
}
