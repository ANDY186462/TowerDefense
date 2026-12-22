using System.Numerics;
using Raylib_cs;

/// <summary>A map is a name, a ground colour and the points enemies walk between.</summary>
record Map(string Name, Color Ground, Vector2[] Path)
{
    static readonly Color PathColor = new(214, 190, 145, 255);

    public bool CanBuildAt(Vector2 pos)
    {
        const float r = Settings.TowerRadius;
        if (pos.X < r || pos.X > Settings.Width - r || pos.Y < r || pos.Y > Settings.PanelY - r)
            return false;

        for (int i = 1; i < Path.Length; i++)
            if (DistanceToSegment(pos, Path[i - 1], Path[i]) < Settings.PathWidth / 2 + r)
                return false;

        return true;
    }

    public void Draw()
    {
        Raylib.ClearBackground(Ground);
        for (int i = 1; i < Path.Length; i++)
        {
            Raylib.DrawLineEx(Path[i - 1], Path[i], Settings.PathWidth, PathColor);
            Raylib.DrawCircleV(Path[i], Settings.PathWidth / 2, PathColor);
        }
    }

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Math.Clamp(Vector2.Dot(p - a, ab) / ab.LengthSquared(), 0, 1);
        return Vector2.Distance(p, a + ab * t);
    }
}
