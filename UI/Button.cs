/// <summary>A rectangle with text that can be clicked.</summary>
class Button(float x, float y, float width, float height)
{
    const int FontSize = 18;

    readonly Rectangle area = new(x, y, width, height);

    public bool IsHovered => CheckCollisionPointRec(GetMousePosition(), area);
    public bool IsClicked => IsHovered && IsMouseButtonPressed(MouseButton.Left);

    public void Draw(string text, bool selected = false, bool enabled = true, Color? color = null)
    {
        var box = color ?? (selected ? new Color(222, 150, 45, 255) : new Color(72, 112, 190, 255));
        if (!enabled) box = Paint.Shade(box, -0.55f);
        else if (IsHovered) box = Paint.Shade(box, 0.15f);

        // A darker box underneath makes the button look raised
        Paint.RoundedBox(new Rectangle(area.X, area.Y + 3, area.Width, area.Height), 8, Paint.Shade(box, -0.45f));
        Paint.RoundedBox(area, 8, box);

        Text.DrawCentered(text, area.X + area.Width / 2, area.Y + (area.Height - FontSize) / 2, FontSize,
            enabled ? Color.White : Color.Gray);
    }
}
