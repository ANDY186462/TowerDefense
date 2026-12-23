/// <summary>The panel that opens when a tower on the map is clicked: a picture, damage, food eaten, upgrades and selling.</summary>
static class TowerPanel
{
    const float Width = 264, Height = 400, Top = 54, Margin = 10, PathHeight = 104;
    const float PortraitSize = 88;

    static readonly Color panelColor = new(56, 52, 72, 245);
    static readonly Color green = new(76, 160, 80, 255);
    static readonly Color red = new(200, 76, 76, 255);

    // The panel opens on the opposite side, so it never covers the tower
    static float Left(Tower tower) => tower.Pos.X > Settings.Width / 2f ? 8 : Settings.Width - Width - 8;

    static Rectangle Area(Tower tower) => new(Left(tower), Top, Width, Height);
    static Rectangle CloseArea(Tower tower) => new(Left(tower) + Width - 34, Top + 8, 26, 26);
    static Rectangle SellArea(Tower tower) => new(Left(tower) + Margin, Top + Height - 46, Width - 2 * Margin, 34);

    static Rectangle UpgradeArea(Tower tower, UpgradePath path)
    {
        int index = Array.IndexOf(tower.Paths, path);
        return new Rectangle(Left(tower) + Margin, Top + 132 + index * PathHeight, Width - 2 * Margin, 74);
    }

    public static bool Contains(Tower tower, Vector2 pos) => CheckCollisionPointRec(pos, Area(tower));
    public static bool CloseClicked(Tower tower) => IsHovered(CloseArea(tower));
    public static bool SellClicked(Tower tower) => IsHovered(SellArea(tower));
    public static bool UpgradeClicked(Tower tower, UpgradePath path) => IsHovered(UpgradeArea(tower, path));

    static bool IsHovered(Rectangle area) => CheckCollisionPointRec(GetMousePosition(), area);

    public static void Draw(Tower tower, int money)
    {
        var area = Area(tower);
        Paint.RoundedBox(new Rectangle(area.X - 2, area.Y - 2, area.Width + 4, area.Height + 4), 14, Paint.Outline);
        Paint.RoundedBox(area, 12, panelColor);

        // Picture of the animal
        var frame = new Rectangle(area.X + Margin, area.Y + Margin, PortraitSize, PortraitSize);
        Paint.RoundedBox(new Rectangle(frame.X - 2, frame.Y - 2, frame.Width + 4, frame.Height + 4), 12, Paint.Outline);
        Paint.RoundedBox(frame, 10, tower.LivesInWater ? new Color(38, 122, 150, 255) : new Color(74, 122, 70, 255));
        tower.DrawPortrait(new Vector2(frame.X + frame.Width / 2, frame.Y + frame.Height / 2), scale: 1.35f);

        float textX = frame.X + frame.Width + 12;
        Text.Draw(tower.Name, textX, area.Y + 11, 22, Icons.Gold);
        DrawStat("Damage", tower.DamageText, textX, area.Y + 40);
        DrawStat("Food eaten", $"{tower.Kills}", textX, area.Y + 68);

        var close = CloseArea(tower);
        Paint.RoundedBox(close, 8, IsHovered(close) ? Paint.Shade(red, 0.15f) : red);
        Text.DrawCentered("X", close.X + close.Width / 2, close.Y + 4, 18, Color.White);

        for (int i = 0; i < tower.Paths.Length; i++)
            DrawPath(tower, tower.Paths[i], Tower.UpgradeColors[i], money);

        DrawBox(SellArea(tower), red, enabled: true);
        Text.DrawCentered($"Sell for {tower.SellPrice}", area.X + area.Width / 2, SellArea(tower).Y + 8, 18, Color.White);
    }

    // A small grey name with the value below it
    static void DrawStat(string name, string value, float x, float y)
    {
        Text.Draw(name, x, y, 13, new Color(190, 186, 206, 255));
        Text.Draw(value, x, y + 11, 17, Color.White);
    }

    static void DrawPath(Tower tower, UpgradePath path, Color pathColor, int money)
    {
        var box = UpgradeArea(tower, path);

        // Name of the path and one dot for each level
        Text.Draw(path.Name, box.X + 2, box.Y - 22, 16, pathColor);
        for (int i = 0; i < path.MaxLevel; i++)
        {
            var dot = new Vector2(box.X + box.Width - 8 - (path.MaxLevel - 1 - i) * 15, box.Y - 13);
            Paint.Circle(dot, 6, Paint.Outline);
            Paint.Circle(dot, 4.5f, i < path.Level ? pathColor : Paint.Shade(panelColor, 0.2f));
        }

        if (path.Next == null || tower.IsLocked(path))
        {
            DrawBox(box, Paint.Shade(panelColor, 0.1f), enabled: false);
            string message = path.Next == null ? "Fully upgraded!" : "Locked: only 2 upgrades here";
            Text.DrawCentered(message, box.X + box.Width / 2, box.Y + 28, 15, path.Next == null ? pathColor : Color.LightGray);
            return;
        }

        bool affordable = money >= path.Next.Cost;
        DrawBox(box, affordable ? green : Paint.Shade(green, -0.55f), affordable);
        Text.Draw(path.Next.Name, box.X + 10, box.Y + 8, 18, affordable ? Color.White : Color.LightGray);
        Text.Draw(path.Next.Description, box.X + 10, box.Y + 29, 14, Fade(Color.White, affordable ? 0.95f : 0.6f));
        Icons.Coin(new Vector2(box.X + 18, box.Y + 58), 6);
        Text.Draw($"{path.Next.Cost}", box.X + 29, box.Y + 49, 18, affordable ? Color.White : new Color(240, 110, 100, 255));
    }

    static void DrawBox(Rectangle area, Color color, bool enabled)
    {
        if (enabled && IsHovered(area)) color = Paint.Shade(color, 0.15f);
        Paint.RoundedBox(new Rectangle(area.X, area.Y + 3, area.Width, area.Height), 8, Paint.Shade(color, -0.45f));
        Paint.RoundedBox(area, 8, color);
    }
}
