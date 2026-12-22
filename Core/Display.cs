using System.Numerics;
using Raylib_cs;

/// <summary>Draws the game at a fixed size and scales it to fit the window or screen.</summary>
static class Display
{
    static RenderTexture2D canvas;

    public static void Open(string title)
    {
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(Settings.Width, Settings.Height, title);
        Raylib.SetTargetFPS(60);

        canvas = Raylib.LoadRenderTexture(Settings.Width, Settings.Height);
        Raylib.SetTextureFilter(canvas.Texture, TextureFilter.Bilinear);
    }

    public static void Update()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.F11))
            Raylib.ToggleBorderlessWindowed();

        // Translate mouse position from screen pixels to game coordinates
        var area = GetTargetArea();
        float scale = area.Width / Settings.Width;
        Raylib.SetMouseOffset(-(int)area.X, -(int)area.Y);
        Raylib.SetMouseScale(1 / scale, 1 / scale);
    }

    public static void Draw(Action drawGame)
    {
        Raylib.BeginTextureMode(canvas);
        drawGame();
        Raylib.EndTextureMode();

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        // Negative height because render textures are stored upside down
        var source = new Rectangle(0, 0, Settings.Width, -Settings.Height);
        Raylib.DrawTexturePro(canvas.Texture, source, GetTargetArea(), Vector2.Zero, 0, Color.White);
        Raylib.EndDrawing();
    }

    public static void Close()
    {
        Raylib.UnloadRenderTexture(canvas);
        Raylib.CloseWindow();
    }

    // The largest centred area that keeps the game's proportions
    static Rectangle GetTargetArea()
    {
        float screenWidth = Math.Max(1, Raylib.GetScreenWidth());
        float screenHeight = Math.Max(1, Raylib.GetScreenHeight());
        float scale = Math.Min(screenWidth / Settings.Width, screenHeight / Settings.Height);
        float width = Settings.Width * scale, height = Settings.Height * scale;
        return new Rectangle((screenWidth - width) / 2, (screenHeight - height) / 2, width, height);
    }
}