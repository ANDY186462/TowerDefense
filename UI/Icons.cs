/// <summary>Small symbols used in the menus.</summary>
static class Icons
{
    public static readonly Color Gold = new(255, 205, 90, 255);

    public static void Coin(Vector2 center, float radius)
    {
        Paint.Ball(center, radius + 1, Gold);
        DrawRing(center, radius * 0.5f, radius * 0.7f, 0, 360, 32, Paint.Shade(Gold, -0.3f));
    }

    public static void Drop(Vector2 center, float size)
    {
        var blue = new Color(120, 215, 255, 255);
        Paint.Circle(center, size * 0.75f, blue);
        DrawTriangle(center + new Vector2(0, -size * 1.5f), center + new Vector2(-size * 0.68f, -size * 0.3f), center + new Vector2(size * 0.68f, -size * 0.3f), blue);
    }

    public static void Heart(Vector2 center, float size)
    {
        var red = new Color(240, 80, 90, 255);
        DrawHeart(center, size + 2, Paint.Outline);
        DrawHeart(center, size, red);
        Paint.Circle(center + new Vector2(-0.5f, -0.4f) * size, size * 0.18f, Fade(Color.White, 0.7f));
    }

    static void DrawHeart(Vector2 center, float size, Color color)
    {
        Paint.Circle(center + new Vector2(-0.45f, -0.25f) * size, size * 0.55f, color);
        Paint.Circle(center + new Vector2(0.45f, -0.25f) * size, size * 0.55f, color);
        DrawTriangle(center + new Vector2(-0.93f, 0) * size, center + new Vector2(0, size), center + new Vector2(0.93f, 0) * size, color);
    }

    /// <summary>Points right with a positive size and left with a negative size.</summary>
    public static void Triangle(Vector2 center, float size, Color color)
    {
        var tip = center + new Vector2(size, 0);
        var top = center + new Vector2(-size * 0.7f, -Math.Abs(size));
        var bottom = center + new Vector2(-size * 0.7f, Math.Abs(size));

        // Raylib only shows triangles whose corners come counterclockwise
        if (size > 0) DrawTriangle(tip, top, bottom, color);
        else DrawTriangle(tip, bottom, top, color);
    }

    public static void Speaker(Vector2 center, bool muted)
    {
        DrawRectangleRec(new Rectangle(center.X - 8, center.Y - 3, 5, 6), Color.White);
        DrawTriangle(center + new Vector2(1, -8), center + new Vector2(-7, 0), center + new Vector2(1, 8), Color.White);

        if (muted)
        {
            DrawLineEx(center + new Vector2(3, -3), center + new Vector2(9, 3), 2, Color.White);
            DrawLineEx(center + new Vector2(3, 3), center + new Vector2(9, -3), 2, Color.White);
            return;
        }
        DrawRing(center, 4, 5.6f, -45, 45, 12, Color.White);
        DrawRing(center, 7.5f, 9.2f, -45, 45, 12, Color.White);
    }

    public static void Pause(Vector2 center, float size, Color color)
    {
        DrawRectangleRec(new Rectangle(center.X - size, center.Y - size, size * 0.7f, size * 2), color);
        DrawRectangleRec(new Rectangle(center.X + size * 0.3f, center.Y - size, size * 0.7f, size * 2), color);
    }
}
