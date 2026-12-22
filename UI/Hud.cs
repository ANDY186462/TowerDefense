using Raylib_cs;

static class Hud
{
    public static void Draw(Game game)
    {
        const int y = Settings.PanelY;
        DrawRectangle(0, y, Settings.Width, Settings.Height - y, new Color(28, 32, 40, 255));
        DrawText($"Money: {game.Money}   Lives: {game.Lives}   Wave: {game.Wave}", 20, y + 12, 24, Color.White);

        for (int i = 0; i < TowerShop.Items.Length; i++)
        {
            var tower = TowerShop.Items[i].Preview;
            DrawText($"{i + 1}: {tower.Name} ({tower.Cost})", 20 + i * 180, y + 48, 20,
                i == game.Selected ? Color.Yellow : Color.Gray);
        }

        if (game.CanStartWave)
            DrawText("Space: next wave", 720, y + 12, 22, Color.Lime);

        DrawText($"P: pause   F: speed {game.Speed}x", 720, y + 48, 18, Color.LightGray);

        if (game.IsPaused)
        DrawText("PAUSED", 380, 230, 50, Color.White);

        if (game.IsOver) DrawGameOver(game.Wave);
    }

    static void DrawGameOver(int wave)
    {
        DrawRectangle(0, 0, Settings.Width, Settings.Height, Fade(Color.Black, 0.7f));
        DrawText($"You lost on wave {wave}", 250, 220, 44, Color.White);
        DrawText("Press Enter for the menu", 300, 290, 26, Color.LightGray);
    }
}
