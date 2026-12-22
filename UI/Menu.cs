static class Menu
{
    static readonly Button[] mapButtons = Maps.All
        .Select((_, i) => new Button(80, 260 + i * 60, 260, 48))
        .ToArray();

    /// <summary>Returns the chosen map, or null if nothing was chosen this frame.</summary>
    public static Map? Update()
    {
        for (int i = 0; i < Maps.All.Length; i++)
            if (mapButtons[i].IsClicked || IsKeyPressed(KeyboardKey.One + i))
                return Maps.All[i];
        return null;
    }

    public static void Draw()
    {
        ClearBackground(new Color(28, 32, 40, 255));
        DrawText("Tower Defense", 80, 90, 60, Color.White);
        DrawText("Choose a map:", 80, 200, 30, Color.LightGray);
        for (int i = 0; i < Maps.All.Length; i++)
            mapButtons[i].Draw($"{i + 1}: {Maps.All[i].Name}");
    }
}
