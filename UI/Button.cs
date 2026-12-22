/// <summary>A rectangle with text that can be clicked.</summary>
class Button(float x, float y, float width, float height)
{
    const int FontSize = 18;

    readonly Rectangle area = new(x, y, width, height);

    public bool IsHovered => CheckCollisionPointRec(GetMousePosition(), area);
    public bool IsClicked => IsHovered && IsMouseButtonPressed(MouseButton.Left);

    public void Draw(string text, bool selected = false, bool enabled = true)
    {
        var background = new Color(52, 58, 72, 255);
        if (enabled && IsHovered) background = new Color(76, 86, 108, 255);
        DrawRectangleRec(area, background);

        if (selected) DrawRectangleLinesEx(area, 2, Color.Yellow);

        int textX = (int)(area.X + (area.Width - MeasureText(text, FontSize)) / 2);
        int textY = (int)(area.Y + (area.Height - FontSize) / 2);
        DrawText(text, textX, textY, FontSize, enabled ? Color.White : Color.Gray);
    }
}
