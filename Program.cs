using Raylib_cs;

Display.Open("Tower Defense");

Game? game = null; // null means we are in the menu

while (!Raylib.WindowShouldClose())
{
    float dt = Math.Min(Raylib.GetFrameTime(), 0.05f);
    Display.Update();

    if (game == null)
    {
        Map? chosen = Menu.Update();
        if (chosen != null) game = new Game(chosen);
    }
    else
    {
        game.Update(dt);
        if (game.IsOver && Raylib.IsKeyPressed(KeyboardKey.Enter)) game = null;
    }

    Display.Draw(() =>
    {
        if (game == null) Menu.Draw();
        else game.Draw();
    });
}

Display.Close();