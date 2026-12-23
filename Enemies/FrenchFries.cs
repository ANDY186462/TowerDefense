/// <summary>A cup of fries. Comes out of a combo box.</summary>
class FrenchFries(Map map, int wave, float travelled) : Enemy(map, health: 10 + wave * 2.5f, speed: 78 + wave * 2.5f, travelled)
{
    public override float Radius => 16;
    public override Color JuiceColor => new(255, 212, 96, 255);
    public override int Reward => 12;
    public override int LivesLost => 4;

    protected override void DrawBody()
    {
        // Fries that wobble while it runs
        (float X, float Height)[] fries = [(-10, 17), (-6, 24), (-2, 19), (2, 26), (6, 20), (10, 16)];
        for (int i = 0; i < fries.Length; i++)
        {
            float wobble = MathF.Sin(Travelled * 0.12f + i) * 1.4f;
            Paint.Bar(Pos + new Vector2(fries[i].X * 0.8f, 0), Pos + new Vector2(fries[i].X * 1.15f + wobble, -fries[i].Height), 4,
                Paint.Shade(JuiceColor, i % 2 * -0.12f));
        }

        // The cup gets narrower towards the bottom, with stripes
        var navy = new Color(54, 84, 164, 255);
        for (int pass = 0; pass < 2; pass++)
            for (float y = -6; y <= 16; y += 1)
            {
                float half = 15 - (y + 6) * 0.2f + (pass == 0 ? 2.4f : 0);
                float line = Pos.Y + 5 + (y - 5) * (pass == 0 ? 1.17f : 1);
                if (pass == 0)
                {
                    DrawLineEx(new Vector2(Pos.X - half, line), new Vector2(Pos.X + half, line), 2.4f, Paint.Outline);
                    continue;
                }
                for (int stripe = 0; stripe < 5; stripe++)
                    DrawLineEx(new Vector2(Pos.X - half + stripe * half * 0.4f, line), new Vector2(Pos.X - half + (stripe + 1) * half * 0.4f, line), 1.6f,
                        stripe % 2 == 0 ? navy : Color.White);
            }
    }
}
