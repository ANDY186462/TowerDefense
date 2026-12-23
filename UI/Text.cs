/// <summary>Draws text with the game's own font instead of Raylib's built-in one.</summary>
static class Text
{
    static Font font;

    public static void Load()
    {
        // Characters 32-255 cover English and Norwegian (æ, ø, å)
        int[] characters = Enumerable.Range(32, 224).ToArray();
        font = LoadFontEx(Assets.Find("LilitaOne-Regular.ttf"), 96, characters, characters.Length);
        GenTextureMipmaps(ref font.Texture);
        SetTextureFilter(font.Texture, TextureFilter.Trilinear);
    }

    public static void Unload() => UnloadFont(font);

    public static float Measure(string text, float size) => MeasureTextEx(font, text, size, 0).X;

    public static void Draw(string text, float x, float y, float size, Color color)
    {
        DrawTextEx(font, text, new Vector2(x, y + size * 0.07f), size, 0, Fade(Color.Black, 0.35f));
        DrawTextEx(font, text, new Vector2(x, y), size, 0, color);
    }

    public static void DrawCentered(string text, float centerX, float y, float size, Color color) =>
        Draw(text, centerX - Measure(text, size) / 2, y, size, color);
}
