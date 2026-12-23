/// <summary>Opens the window and scales the game to fit it. All drawing happens at full resolution.</summary>
static class Display
{
    public static void Open(string title)
    {
        SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint); // MSAA gives smooth edges
        InitWindow(Settings.Width, Settings.Height, title);
        SetTargetFPS(60);
        SetExitKey(KeyboardKey.Null); // Esc opens the pause menu instead of closing the game
        FitWindowToMonitor();
        Text.Load();
        Audio.Load();
    }

    public static void Update()
    {
        if (IsKeyPressed(KeyboardKey.F11))
            ToggleBorderlessWindowed();

        // Translate mouse position from screen pixels to game coordinates
        var (area, scale) = GetTargetArea();
        SetMouseOffset(-(int)area.X, -(int)area.Y);
        SetMouseScale(1 / scale, 1 / scale);
    }

    public static void Draw(Action drawGame)
    {
        var (area, scale) = GetTargetArea();
        var camera = new Camera2D { Offset = new Vector2((int)area.X, (int)area.Y), Zoom = scale };

        BeginDrawing();
        ClearBackground(Color.Black);

        // The camera scales the game, and scissor mode hides everything outside it
        BeginScissorMode((int)area.X, (int)area.Y, (int)area.Width, (int)area.Height);
        BeginMode2D(camera);
        drawGame();
        EndMode2D();
        EndScissorMode();

        EndDrawing();
    }

    public static void Close()
    {
        Audio.Close();
        Text.Unload();
        CloseWindow();
    }

    // Start with a window that fills about three quarters of the monitor
    static void FitWindowToMonitor()
    {
        int monitor = GetCurrentMonitor();
        int monitorWidth = GetMonitorWidth(monitor), monitorHeight = GetMonitorHeight(monitor);
        if (monitorWidth <= 0 || monitorHeight <= 0) return;

        float scale = 0.75f * Math.Min((float)monitorWidth / Settings.Width, (float)monitorHeight / Settings.Height);
        int width = (int)(Settings.Width * scale), height = (int)(Settings.Height * scale);
        var corner = GetMonitorPosition(monitor);
        SetWindowSize(width, height);
        SetWindowPosition((int)corner.X + (monitorWidth - width) / 2, (int)corner.Y + (monitorHeight - height) / 2);
    }

    // The largest centred area that keeps the game's proportions
    static (Rectangle Area, float Scale) GetTargetArea()
    {
        float screenWidth = Math.Max(1, GetScreenWidth()), screenHeight = Math.Max(1, GetScreenHeight());
        float scale = Math.Min(screenWidth / Settings.Width, screenHeight / Settings.Height);
        float width = Settings.Width * scale, height = Settings.Height * scale;
        return (new Rectangle((screenWidth - width) / 2, (screenHeight - height) / 2, width, height), scale);
    }
}
