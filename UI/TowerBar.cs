/// <summary>The row of towers at the bottom. It scrolls when there are more towers than it can show.</summary>
static class TowerBar
{
    const int Y = Settings.PanelY;
    const int VisibleCards = 6;

    /// <summary>Used when no tower is selected.</summary>
    public const int None = -1;
    const float CardWidth = 140, CardHeight = 60, Gap = 8;

    static readonly CircleButton left = new(20, Y + 41, 13);
    static readonly CircleButton right = new(Settings.Width - 20, Y + 41, 13);

    static int firstVisible;

    static int Count => TowerShop.Items.Length;
    static int MaxScroll => Math.Max(0, Count - VisibleCards);

    /// <summary>Handles scrolling, clicks and number keys. Returns the tower that is selected.
    /// chose is true if the player just picked one.</summary>
    public static int Update(int selected, out bool chose)
    {
        chose = false;
        var mouse = GetMousePosition();

        if (mouse.Y >= Y)
        {
            float wheel = GetMouseWheelMove();
            if (wheel < 0) firstVisible++;
            if (wheel > 0) firstVisible--;
        }
        if (right.IsClicked) firstVisible++;
        if (left.IsClicked) firstVisible--;
        firstVisible = Math.Clamp(firstVisible, 0, MaxScroll);

        // Keys 1-9 choose a tower and scroll to it if it is hidden
        for (int i = 0; i < Math.Min(Count, 9); i++)
            if (IsKeyPressed(KeyboardKey.One + i))
            {
                (selected, chose) = (i == selected ? None : i, true);
                firstVisible = Math.Clamp(firstVisible, Math.Max(0, i - VisibleCards + 1), Math.Min(i, MaxScroll));
            }

        if (IsMouseButtonPressed(MouseButton.Left))
            for (int i = firstVisible; i < LastVisible(); i++)
                if (CheckCollisionPointRec(mouse, CardArea(i)))
                {
                    // Clicking the selected card again puts the tower away
                    (selected, chose) = (i == selected ? None : i, true);
                    break;
                }

        return selected;
    }

    public static void Draw(int selected, int money)
    {
        DrawRectangle(0, Y, Settings.Width, Settings.Height - Y, Paint.Outline);
        DrawRectangle(0, Y, Settings.Width, 3, Paint.Shade(Paint.Outline, 0.25f));

        for (int i = firstVisible; i < LastVisible(); i++)
            DrawCard(i, i == selected, money >= TowerShop.Items[i].Preview.Cost);

        if (MaxScroll == 0) return;
        DrawArrow(left, -1, enabled: firstVisible > 0);
        DrawArrow(right, 1, enabled: firstVisible < MaxScroll);
    }

    static int LastVisible() => Math.Min(Count, firstVisible + VisibleCards);

    static Rectangle CardArea(int i)
    {
        int shown = Math.Min(Count, VisibleCards);
        float rowWidth = shown * CardWidth + (shown - 1) * Gap;
        float x = (Settings.Width - rowWidth) / 2 + (i - firstVisible) * (CardWidth + Gap);
        return new Rectangle(x, Y + 11, CardWidth, CardHeight);
    }

    static void DrawCard(int i, bool selected, bool affordable)
    {
        var area = CardArea(i);
        var tower = TowerShop.Items[i].Preview;

        var color = selected ? new Color(222, 150, 45, 255) : new Color(72, 112, 190, 255);
        if (CheckCollisionPointRec(GetMousePosition(), area)) color = Paint.Shade(color, 0.15f);
        if (!affordable) color = Paint.Shade(color, -0.5f);

        Paint.RoundedBox(new Rectangle(area.X, area.Y + 3, area.Width, area.Height), 10, Paint.Shade(color, -0.45f));
        Paint.RoundedBox(area, 10, color);

        tower.DrawAt(new Vector2(area.X + 30, area.Y + 32));

        Text.Draw(tower.Name, area.X + 58, area.Y + 12, 16, affordable ? Color.White : Color.Gray);
        Icons.Coin(new Vector2(area.X + 65, area.Y + 41), 6);

        if (tower.LivesInWater) Icons.Drop(new Vector2(area.X + area.Width - 14, area.Y + 41), 6); // only for water

        var priceColor = !affordable ? new Color(240, 110, 100, 255) : selected ? Color.White : Icons.Gold;
        Text.Draw($"{tower.Cost}", area.X + 76, area.Y + 32, 18, priceColor);
    }

    static void DrawArrow(CircleButton button, int direction, bool enabled)
    {
        button.Draw(new Color(72, 112, 190, 255), enabled);
        Icons.Triangle(button.Center, 6 * direction, enabled ? Color.White : Color.Gray);
    }
}
