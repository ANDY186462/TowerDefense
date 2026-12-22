using System.Numerics;
using Raylib_cs;

/// <summary>Draws the game at a fixed size and scales it to fit the window or screen.</summary>
static class Display
{
    static RenderTexture2D canvas;

    public static void Open(string title)
    {
        SetConfigFlags(ConfigFlags.ResizableWindow);
        InitWindow(Settings.Width, Settings.Height, title);
        SetTargetFPS(60);

        canvas = LoadRenderTexture(Settings.Width, Settings.Height);
        SetTextureFilter(canvas.Texture, TextureFilter.Bilinear);
    }

    public static void Update()
    {
        if (IsKeyPressed(KeyboardKey.F11))
            ToggleBorderlessWindowed();

        // Translate mouse position from screen pixels to game coordinates
        var area = GetTargetArea();
        float scale = area.Width / Settings.Width;
        SetMouseOffset(-(int)area.X, -(int)area.Y);
        SetMouseScale(1 / scale, 1 / scale);
    }

    public static void Draw(Action drawGame)
    {
        BeginTextureMode(canvas);
        drawGame();
        EndTextureMode();

        BeginDrawing();
        ClearBackground(Color.Black);
        // Negative height because render textures are stored upside down
        var source = new Rectangle(0, 0, Settings.Width, -Settings.Height);
        DrawTexturePro(canvas.Texture, source, GetTargetArea(), Vector2.Zero, 0, Color.White);
        EndDrawing();
    }

    public static void Close()
    {
        UnloadRenderTexture(canvas);
        CloseWindow();
    }

    // The largest centred area that keeps the game's proportions
    static Rectangle GetTargetArea()
    {
        float screenWidth = Math.Max(1, GetScreenWidth());
        float screenHeight = Math.Max(1, GetScreenHeight());
        float scale = Math.Min(screenWidth / Settings.Width, screenHeight / Settings.Height);
        float width = Settings.Width * scale, height = Settings.Height * scale;
        return new Rectangle((screenWidth - width) / 2, (screenHeight - height) / 2, width, height);
    }
}