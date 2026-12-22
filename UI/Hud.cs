using Raylib_cs;

static class Hud
{
    public static void Draw(Game game)
    {
        const int y = Settings.PanelY;
        Raylib.DrawRectangle(0, y, Settings.Width, Settings.Height - y, new Color(28, 32, 40, 255));
        Raylib.DrawText($"Money: {game.Money}   Lives: {game.Lives}   Wave: {game.Wave}", 20, y + 12, 24, Color.White);

        for (int i = 0; i < TowerShop.Items.Length; i++)
        {
            var tower = TowerShop.Items[i].Preview;
            Raylib.DrawText($"{i + 1}: {tower.Name} ({tower.Cost})", 20 + i * 180, y + 48, 20,
                i == game.Selected ? Color.Yellow : Color.Gray);
        }

        if (game.CanStartWave)
            Raylib.DrawText("Space: next wave", 720, y + 12, 22, Color.Lime);

        if (game.IsOver) DrawGameOver(game.Wave);
    }

    static void DrawGameOver(int wave)
    {
        Raylib.DrawRectangle(0, 0, Settings.Width, Settings.Height, Raylib.Fade(Color.Black, 0.7f));
        Raylib.DrawText($"You lost on wave {wave}", 250, 220, 44, Color.White);
        Raylib.DrawText("Press Enter for the menu", 300, 290, 26, Color.LightGray);
    }
}
