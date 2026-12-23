/// <summary>What the player chose in the pause menu.</summary>
enum PauseChoice { None, Resume, ReturnToLobby }

/// <summary>The menu that is shown while the game is paused: resume, sound and return to lobby.</summary>
class PauseMenu
{
    const float Width = 340, Height = 330, Left = (Settings.Width - Width) / 2, Top = 95, Margin = 30;

    static readonly Color green = new(76, 160, 80, 255);
    static readonly Color red = new(200, 76, 76, 255);

    readonly Button resume = new(Left + Margin, Top + 68, Width - 2 * Margin, 44);
    readonly Slider musicSlider = new(Left + Margin + 6, Top + 166, Width - 2 * Margin - 12);
    readonly Slider effectSlider = new(Left + Margin + 6, Top + 228, Width - 2 * Margin - 12);
    readonly Button lobby = new(Left + Margin, Top + 262, Width - 2 * Margin, 44);

    readonly Button no = new(Left + Margin, Top + 200, 130, 46);
    readonly Button yes = new(Left + Width - Margin - 130, Top + 200, 130, 46);

    bool isAsking; // true while it asks if the player is sure

    public PauseChoice Update()
    {
        if (isAsking) return UpdateQuestion();

        if (musicSlider.Update(out float music)) Audio.MusicLevel = music;
        if (effectSlider.Update(out float effects))
        {
            Audio.EffectLevel = effects;
            if (IsMouseButtonReleased(MouseButton.Left)) Audio.Play(Sfx.Pop); // so you can hear the new level
        }

        if (lobby.IsClicked)
        {
            isAsking = true;
            Audio.Play(Sfx.Click);
        }

        bool wantsToResume = resume.IsClicked || IsKeyPressed(KeyboardKey.P) || IsKeyPressed(KeyboardKey.Escape);
        return wantsToResume ? PauseChoice.Resume : PauseChoice.None;
    }

    PauseChoice UpdateQuestion()
    {
        if (yes.IsClicked) return PauseChoice.ReturnToLobby;

        if (no.IsClicked || IsKeyPressed(KeyboardKey.Escape))
        {
            isAsking = false;
            Audio.Play(Sfx.Click);
        }
        return PauseChoice.None;
    }

    public void Draw()
    {
        const float center = Settings.Width / 2f;

        DrawRectangle(0, 0, Settings.Width, Settings.Height, Fade(Color.Black, 0.55f));
        Paint.RoundedBox(new Rectangle(Left - 3, Top - 3, Width + 6, Height + 6), 18, Paint.Outline);
        Paint.RoundedBox(new Rectangle(Left, Top, Width, Height), 16, new Color(56, 52, 72, 255));

        if (isAsking)
        {
            Text.DrawCentered("Are you sure?", center, Top + 24, 36, Icons.Gold);
            Text.DrawCentered("If you return to the lobby,", center, Top + 88, 19, Color.White);
            Text.DrawCentered("everything you have done", center, Top + 113, 19, Color.White);
            Text.DrawCentered("in this game will be deleted.", center, Top + 138, 19, Color.White);
            no.Draw("No, go back", color: green);
            yes.Draw("Yes, return", color: red);
            return;
        }

        Text.DrawCentered("Paused", center, Top + 16, 38, Icons.Gold);
        resume.Draw("Resume", color: green);
        musicSlider.Draw("Music", Audio.MusicLevel);
        effectSlider.Draw("Sound effects", Audio.EffectLevel);
        lobby.Draw("Return to lobby", color: red);
    }
}
