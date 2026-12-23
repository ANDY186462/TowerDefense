/// <summary>A horizontal slider with a value from 0 to 1.</summary>
class Slider(float x, float y, float width)
{
    bool isDragging;

    float Fraction => Math.Clamp((GetMousePosition().X - x) / width, 0, 1);

    /// <summary>Returns true while the player drags it, with the new value.</summary>
    public bool Update(out float value)
    {
        var area = new Rectangle(x - 10, y - 12, width + 20, 24);
        if (IsMouseButtonPressed(MouseButton.Left) && CheckCollisionPointRec(GetMousePosition(), area)) isDragging = true;

        value = Fraction;
        bool wasDragging = isDragging;
        if (!IsMouseButtonDown(MouseButton.Left)) isDragging = false;
        return wasDragging;
    }

    public void Draw(string name, float value)
    {
        Text.Draw(name, x, y - 32, 18, Color.White);
        string percent = $"{(int)MathF.Round(value * 100)}%";
        Text.Draw(percent, x + width - Text.Measure(percent, 18), y - 32, 18, Icons.Gold);

        Paint.RoundedBox(new Rectangle(x - 2, y - 6, width + 4, 12), 6, Paint.Outline);
        Paint.RoundedBox(new Rectangle(x, y - 4, width, 8), 4, new Color(92, 90, 112, 255));
        if (value > 0.02f) Paint.RoundedBox(new Rectangle(x, y - 4, width * value, 8), 4, new Color(86, 176, 84, 255));
        Paint.Ball(new Vector2(x + width * value, y), 10, isDragging ? Icons.Gold : Color.White);
    }
}
