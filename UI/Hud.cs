static class Hud
{
    const int Y = Settings.PanelY;

    public static readonly Button[] TowerButtons = TowerShop.Items
        .Select((_, i) => new Button(20 + i * 172, Y + 42, 164, 30))
        .ToArray();

    public static readonly Button NextWave = new(730, Y + 8, 210, 28);
    public static readonly Button Pause = new(730, Y + 42, 120, 30);
    public static readonly Button Speed = new(858, Y + 42, 82, 30);
    public static readonly Button BackToMenu = new(380, 290, 200, 44);

    public static void Draw(Game game)
    {
        DrawRectangle(0, Y, Settings.Width, Settings.Height - Y, new Color(28, 32, 40, 255));
        DrawText($"Money: {game.Money}   Lives: {game.Lives}   Wave: {game.Wave}", 20, Y + 10, 24, Color.White);

        for (int i = 0; i < TowerButtons.Length; i++)
        {
            var tower = TowerShop.Items[i].Preview;
            TowerButtons[i].Draw($"{i + 1}: {tower.Name} ({tower.Cost})",
                selected: i == game.Selected, enabled: game.Money >= tower.Cost);
        }

        NextWave.Draw("Next wave (Space)", enabled: game.CanStartWave);
        Pause.Draw(game.IsPaused ? "Resume (P)" : "Pause (P)", selected: game.IsPaused);
        Speed.Draw($"{game.Speed}x (F)", selected: game.Speed > 1);

        if (game.IsPaused) DrawCentered("PAUSED", 230, 50);
        if (game.IsOver) DrawGameOver(game.Wave);
    }

    static void DrawGameOver(int wave)
    {
        DrawRectangle(0, 0, Settings.Width, Settings.Height, Fade(Color.Black, 0.7f));
        DrawCentered($"You lost on wave {wave}", 210, 44);
        BackToMenu.Draw("Menu (Enter)");
    }

    static void DrawCentered(string text, int y, int fontSize) =>
        DrawText(text, (Settings.Width - MeasureText(text, fontSize)) / 2, y, fontSize, Color.White);
}
