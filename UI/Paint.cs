/// <summary>Small drawing helpers that give everything in the game the same style.</summary>
static class Paint
{
    public static readonly Color Outline = new(38, 34, 48, 255);

    // Raylib's normal circles look angular when they are large, so we use more segments
    public static void Circle(Vector2 center, float radius, Color color) =>
        DrawCircleSector(center, radius, 0, 360, 64, color);

    /// <summary>A ball with an outline and a soft highlight.</summary>
    public static void Ball(Vector2 center, float radius, Color color)
    {
        Circle(center, radius, Outline);
        Circle(center, radius - 2, Shade(color, -0.2f));
        Circle(center + new Vector2(-0.08f, -0.12f) * radius, radius * 0.75f, color);
        Circle(center + new Vector2(-0.3f, -0.4f) * radius, radius * 0.22f, Fade(Color.White, 0.45f));
    }

    public static void Shadow(Vector2 center, float radius) =>
        Circle(center + new Vector2(3, 5), radius, Fade(Color.Black, 0.22f));

    /// <summary>A thick outlined line, used for barrels and similar.</summary>
    public static void Bar(Vector2 from, Vector2 to, float thickness, Color color)
    {
        var extra = Vector2.Normalize(to - from) * 2;
        DrawLineEx(from - extra, to + extra, thickness + 4, Outline);
        DrawLineEx(from, to, thickness, color);
    }

    public static void RoundedBox(Rectangle area, float radius, Color color) =>
        DrawRectangleRounded(area, Math.Min(1, 2 * radius / Math.Min(area.Width, area.Height)), 12, color);

    /// <summary>Makes a colour lighter (above 0) or darker (below 0).</summary>
    public static Color Shade(Color color, float amount)
    {
        int Mix(int channel) => (int)(amount > 0 ? channel + (255 - channel) * amount : channel * (1 + amount));
        return new Color(Mix(color.R), Mix(color.G), Mix(color.B), (int)color.A);
    }
}
