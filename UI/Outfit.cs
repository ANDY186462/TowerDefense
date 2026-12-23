/// <summary>Clothes and equipment that animals get when they are upgraded.</summary>
static class Outfit
{
    public static readonly Color Red = new(222, 54, 60, 255);
    public static readonly Color Gold = new(255, 200, 60, 255);
    public static readonly Color Steel = new(170, 184, 208, 255);

    static Vector2 Side(Vector2 aim) => new(-aim.Y, aim.X);

    /// <summary>Soft light around something. It pulses a little.</summary>
    public static void Glow(Vector2 pos, float radius, Color color)
    {
        radius *= 1 + 0.07f * MathF.Sin((float)GetTime() * 5);
        for (int i = 5; i > 0; i--) Paint.Circle(pos, radius * i / 5, Fade(color, 0.11f));
    }

    /// <summary>A cape that waves behind the animal. Draw it before the body.</summary>
    public static void Cape(Vector2 pos, Vector2 aim, Color color, float length = 27)
    {
        var side = Side(aim);
        for (int pass = 0; pass < 2; pass++)
            for (float t = 0; t <= 1; t += 0.06f)
            {
                float wave = MathF.Sin((float)GetTime() * 6 - t * 4) * 3 * t;
                var middle = pos - aim * t * length + side * wave;
                float width = 7 + 8 * t, extra = pass == 0 ? 2 : 0;
                DrawLineEx(middle - side * (width + extra), middle + side * (width + extra), 3 + extra * 2,
                    pass == 0 ? Paint.Outline : Paint.Shade(color, -0.25f * t));
            }
    }

    /// <summary>A band around the head with two loose ends.</summary>
    public static void Headband(Vector2 head, Vector2 aim, float radius, Color color)
    {
        var side = Side(aim);
        var knot = head - aim * radius;
        float wave = MathF.Sin((float)GetTime() * 7) * 2;
        Paint.Bar(knot, knot - aim * 9 + side * (5 + wave), 2.6f, color);
        Paint.Bar(knot, knot - aim * 9 - side * (3 - wave), 2.6f, color);
        Paint.Bar(head - side * (radius - 1), head + side * (radius - 1), 3.6f, color);
    }

    public static void Glasses(Vector2 eyes, Vector2 aim, float distance, float size, Color frame, Color lens)
    {
        var side = Side(aim);
        DrawLineEx(eyes - side * distance, eyes + side * distance, 2, frame);
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Circle(eyes + side * s * distance, size + 1.6f, Paint.Outline);
            Paint.Circle(eyes + side * s * distance, size + 0.6f, frame);
            Paint.Circle(eyes + side * s * distance, size - 0.7f, lens);
            Paint.Circle(eyes + side * s * distance + new Vector2(-1, -1) * size * 0.3f, size * 0.25f, Fade(Color.White, 0.9f));
        }
    }

    /// <summary>A round crown seen from above, with points and jewels.</summary>
    public static void Crown(Vector2 pos, float radius, Color metal, Color jewel)
    {
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < 6; i++)
            {
                float angle = i * MathF.Tau / 6;
                var tip = pos + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * (radius + 2);
                Paint.Circle(tip, pass == 0 ? 2.8f : 1.5f, pass == 0 ? Paint.Outline : jewel);
            }
        Paint.Circle(pos, radius + 1.8f, Paint.Outline);
        Paint.Circle(pos, radius, metal);
        Paint.Circle(pos, radius * 0.6f, Paint.Shade(metal, -0.35f));
    }

    /// <summary>A helmet or cap with a stripe from front to back.</summary>
    public static void Helmet(Vector2 pos, Vector2 aim, float radius, Color color, Color stripe)
    {
        Paint.Ball(pos, radius, color);
        DrawLineEx(pos - aim * (radius - 2.5f), pos + aim * (radius - 2.5f), 3, stripe);
    }

    /// <summary>Small flames that flicker behind something.</summary>
    public static void Flames(Vector2 pos, Vector2 direction, float size)
    {
        var side = Side(direction);
        for (int i = 0; i < 4; i++)
        {
            float flicker = MathF.Sin((float)GetTime() * 18 + i * 2) * size * 0.25f;
            var color = i % 2 == 0 ? new Color(255, 140, 40, 255) : new Color(255, 215, 80, 255);
            Paint.Circle(pos + direction * i * size * 0.7f + side * flicker, size * (1 - i * 0.2f), Fade(color, 0.9f));
        }
    }
}
