/// <summary>Everything that is shown on top of the map: status, round buttons and messages.</summary>
static class Hud
{
    static readonly Color blue = new(72, 112, 190, 255);
    static readonly Color green = new(86, 176, 84, 255);
    static readonly Color orange = new(222, 150, 45, 255);

    static readonly Rectangle statusArea = new(8, 8, 296, 32);
    static readonly Rectangle buttonArea = new(804, 4, 156, 42);

    public static readonly CircleButton Sound = new(826, 25, 15);
    public static readonly CircleButton NextWave = new(862, 25, 15);
    public static readonly CircleButton Speed = new(898, 25, 15);
    public static readonly CircleButton Pause = new(934, 25, 15);
    public static readonly Button BackToMenu = new(380, 290, 200, 44);

    /// <summary>True if something with this position and size would be hidden behind the HUD.</summary>
    public static bool Covers(Vector2 pos, float radius) =>
        CheckCollisionCircleRec(pos, radius, statusArea) || CheckCollisionCircleRec(pos, radius, buttonArea);

    public static void Draw(Game game)
    {
        TowerBar.Draw(game.Selected, game.Money);
        DrawStatus(game);
        DrawButtons(game);

        if (game.Inspected != null) TowerPanel.Draw(game.Inspected, game.Money);
        if (game.ShowBonus && !game.IsPaused)
            Text.DrawCentered($"Wave {game.Wave} cleared!  +{game.LastBonus}", Settings.Width / 2f, 60, 32, Icons.Gold);
        if (game.IsPaused) Text.DrawCentered("PAUSED", Settings.Width / 2f, 230, 50, Color.White);
        if (game.IsOver) DrawGameOver(game.Wave);
    }

    static void DrawStatus(Game game)
    {
        Paint.RoundedBox(statusArea, 16, Fade(Paint.Outline, 0.8f));

        Icons.Coin(new Vector2(26, 24), 8);
        Text.Draw($"{game.Money}", 40, 14, 20, Icons.Gold);

        Icons.Heart(new Vector2(122, 24), 8);
        Text.Draw($"{game.Lives}", 137, 14, 20, Color.White);

        Text.Draw($"Wave {game.Wave}", 204, 14, 20, Color.White);
    }

    static void DrawButtons(Game game)
    {
        NextWave.Draw(green, enabled: game.CanStartWave);
        Icons.Triangle(NextWave.Center + new Vector2(-1, 0), 7, game.CanStartWave ? Color.White : Color.Gray);

        Speed.Draw(game.Speed > 1 ? orange : blue);
        Text.DrawCentered($"{game.Speed}x", Speed.Center.X, Speed.Center.Y - 8, 16, Color.White);

        Pause.Draw(game.IsPaused ? orange : blue);
        if (game.IsPaused) Icons.Triangle(Pause.Center + new Vector2(-1, 0), 7, Color.White);
        else Icons.Pause(Pause.Center, 6, Color.White);
    }

    /// <summary>Also shown in the menu.</summary>
    public static void DrawSoundButton()
    {
        Sound.Draw(Audio.IsMuted ? new Color(110, 108, 124, 255) : blue);
        Icons.Speaker(Sound.Center, Audio.IsMuted);
    }

    static void DrawGameOver(int wave)
    {
        DrawRectangle(0, 0, Settings.Width, Settings.Height, Fade(Color.Black, 0.7f));
        Text.DrawCentered($"You lost on wave {wave}", Settings.Width / 2f, 210, 44, Color.White);
        BackToMenu.Draw("Menu (Enter)");
    }
}
