using Raylib_cs;

static class Menu
{
    /// <summary>Returns the chosen map, or null if nothing was chosen this frame.</summary>
    public static Map? Update()
    {
        for (int i = 0; i < Maps.All.Length; i++)
            if (Raylib.IsKeyPressed(KeyboardKey.One + i))
                return Maps.All[i];
        return null;
    }

    public static void Draw()
    {
        Raylib.ClearBackground(new Color(28, 32, 40, 255));
        Raylib.DrawText("Tower Defense", 80, 90, 60, Color.White);
        Raylib.DrawText("Choose a map:", 80, 200, 30, Color.LightGray);
        for (int i = 0; i < Maps.All.Length; i++)
            Raylib.DrawText($"{i + 1}  {Maps.All[i].Name}", 80, 260 + i * 50, 34, Color.SkyBlue);
    }
}
