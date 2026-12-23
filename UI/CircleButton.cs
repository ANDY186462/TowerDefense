/// <summary>A small round button. Whoever draws it decides what goes inside.</summary>
class CircleButton(float x, float y, float radius)
{
    public Vector2 Center { get; } = new(x, y);

    public bool IsHovered => CheckCollisionPointCircle(GetMousePosition(), Center, radius);
    public bool IsClicked => IsHovered && IsMouseButtonPressed(MouseButton.Left);

    public void Draw(Color color, bool enabled = true)
    {
        if (!enabled) color = Paint.Shade(color, -0.55f);
        else if (IsHovered) color = Paint.Shade(color, 0.2f);

        Paint.Circle(Center + new Vector2(0, 2), radius + 2, Paint.Outline);
        Paint.Circle(Center, radius + 2, Paint.Outline);
        Paint.Circle(Center, radius, color);
    }
}
