Display.Open("Food Fight");

Game? game = null; // null means we are in the menu

while (!WindowShouldClose())
{
    if (game == null && Menu.Quit.IsClicked) break;

    float dt = Math.Min(GetFrameTime(), 0.05f);
    Display.Update();
    Audio.Update();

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
        bool leavesAfterLosing = game.IsOver && (Hud.BackToMenu.IsClicked || IsKeyPressed(KeyboardKey.Enter));
        if (game.WantsLobby || leavesAfterLosing) game = null;
    }

    Display.Draw(() =>
    {
        if (game == null) Menu.Draw();
        else game.Draw();
    });
}

Display.Close();
