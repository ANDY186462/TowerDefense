Display.Open("Food Fight");

Game? game = null; // null means we are in the menu

while (!WindowShouldClose())
{
    float dt = Math.Min(GetFrameTime(), 0.05f);
    Display.Update();
    Audio.Update();
    if (Hud.Sound.IsClicked) Audio.ToggleMute();

    if (game == null)
    {
        Map? chosen = Menu.Update();
        if (chosen != null)
        {
            game = new Game(chosen);
            Audio.Play(Sfx.Click);
        }
    }
    else
    {
        game.Update(dt);
        if (game.IsOver && (Hud.BackToMenu.IsClicked || IsKeyPressed(KeyboardKey.Enter))) game = null;
    }

    Display.Draw(() =>
    {
        if (game == null) Menu.Draw();
        else game.Draw();
        Hud.DrawSoundButton();
    });
}

Display.Close();
