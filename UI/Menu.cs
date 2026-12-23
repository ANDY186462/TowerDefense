static class Menu
{
    static readonly Button[] mapButtons = Maps.All
        .Select((_, i) => new Button(80, 260 + i * 60, 260, 48))
        .ToArray();

    public static readonly Button Quit = new(80, 270 + Maps.All.Length * 60, 260, 40);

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
        // The first map is the backdrop, with a dark layer on top
        Maps.All[0].Draw();
        Maps.All[0].DrawAbove();
        DrawRectangle(0, 0, Settings.Width, Settings.Height, Fade(Paint.Outline, 0.72f));

        Text.Draw("Food Fight", 80, 80, 80, new Color(255, 205, 90, 255));
        Text.Draw("Choose a map:", 80, 200, 32, Color.White);
        for (int i = 0; i < Maps.All.Length; i++)
            mapButtons[i].Draw($"{i + 1}: {Maps.All[i].Name}");
        Quit.Draw("Quit game", color: new Color(200, 76, 76, 255));
    }
}
