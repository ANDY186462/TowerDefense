/// <summary>A map is a name, a ground colour and the points enemies walk between.</summary>
record Map(string Name, Color Ground, Vector2[] Path)
{
    static readonly Color PathColor = new(222, 198, 152, 255);

    readonly List<Decoration> decorations = CreateDecorations(Name, Path);

    /// <summary>Total length of the path in pixels.</summary>
    public float Length { get; } = Enumerable.Range(1, Path.Length - 1).Sum(i => Vector2.Distance(Path[i - 1], Path[i]));

    /// <summary>The position and direction after walking a given distance along the path.</summary>
    public (Vector2 Pos, Vector2 Direction) PointAt(float distance)
    {
        for (int i = 1; i < Path.Length; i++)
        {
            var segment = Path[i] - Path[i - 1];
            float length = segment.Length();
            if (distance <= length || i == Path.Length - 1)
                return (Path[i - 1] + segment / length * Math.Min(distance, length), segment / length);
            distance -= length;
        }
        throw new InvalidOperationException("A map needs at least two points");
    }

    public bool CanBuildAt(Vector2 pos)
    {
        const float r = Settings.TowerRadius;
        if (pos.X < r || pos.X > Settings.Width - r || pos.Y < r || pos.Y > Settings.PanelY - r)
            return false;

        return DistanceToPath(pos, Path) >= Settings.PathWidth / 2 + r;
    }

    public void Draw()
    {
        DrawRectangle(0, 0, Settings.Width, Settings.Height, Ground);
        foreach (var d in decorations.Where(d => !d.OnPath)) DrawDecoration(d);

        // Three layers: soft shadow, dark edge and the road itself
        DrawRoad(Settings.PathWidth + 14, Paint.Shade(Ground, -0.12f));
        DrawRoad(Settings.PathWidth + 6, Paint.Shade(PathColor, -0.35f));
        DrawRoad(Settings.PathWidth, PathColor);

        foreach (var d in decorations.Where(d => d.OnPath)) DrawDecoration(d);
    }

    void DrawRoad(float width, Color color)
    {
        for (int i = 1; i < Path.Length; i++)
        {
            DrawLineEx(Path[i - 1], Path[i], width, color);
            Paint.Circle(Path[i], width / 2, color);
        }
    }

    void DrawDecoration(Decoration d)
    {
        if (d.OnPath)
        {
            Paint.Circle(d.Pos, d.Size * 0.35f, Paint.Shade(PathColor, -0.13f));
            return;
        }

        switch (d.Kind)
        {
            case 0: // large soft patch
                Paint.Circle(d.Pos, d.Size * 5, Fade(Paint.Shade(Ground, 0.15f), 0.18f));
                break;
            case 1: // tuft
                var color = Paint.Shade(Ground, -0.22f);
                for (int i = -1; i <= 1; i++)
                    DrawLineEx(d.Pos, d.Pos + new Vector2(i * d.Size * 0.6f, -d.Size * (i == 0 ? 1.4f : 1)), 2.2f, color);
                break;
            default: // stone
                Paint.Circle(d.Pos + new Vector2(1, 1.5f), d.Size * 0.6f, Paint.Shade(Ground, -0.25f));
                Paint.Circle(d.Pos, d.Size * 0.55f, Paint.Shade(Ground, 0.35f));
                break;
        }
    }

    // The same map always gets the same decorations, because the random seed is fixed
    static List<Decoration> CreateDecorations(string name, Vector2[] path)
    {
        var random = new Random(name.Sum(c => c));
        var result = new List<Decoration>();
        for (int i = 0; i < 260; i++)
        {
            var pos = new Vector2(random.Next(Settings.Width), random.Next(Settings.PanelY));
            int kind = i < 40 ? 0 : random.Next(1, 4) == 1 ? 2 : 1;
            float size = 4 + random.NextSingle() * 5;
            float distance = DistanceToPath(pos, path);

            bool onPath = kind != 0 && distance < Settings.PathWidth / 2 - 5;
            if (onPath || kind == 0 || distance > Settings.PathWidth / 2 + 16)
                result.Add(new Decoration(pos, kind, size, onPath));
        }
        return result.OrderBy(d => d.Kind).ToList();
    }

    static float DistanceToPath(Vector2 pos, Vector2[] path) =>
        Enumerable.Range(1, path.Length - 1).Min(i => DistanceToSegment(pos, path[i - 1], path[i]));

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Math.Clamp(Vector2.Dot(p - a, ab) / ab.LengthSquared(), 0, 1);
        return Vector2.Distance(p, a + ab * t);
    }

    record Decoration(Vector2 Pos, int Kind, float Size, bool OnPath);
}
