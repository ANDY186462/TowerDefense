/// <summary>A round part of a lake. Several that overlap make a natural shape.</summary>
record Pond(float X, float Y, float Radius)
{
    public Vector2 Center => new(X, Y);
}

enum Theme { Grass, Jungle, Desert }

enum TreeKind { Leafy, Palm, Cactus, Rock }

/// <summary>A tree, cactus or big rock. The middle of it blocks the view.</summary>
record Tree(float X, float Y, float Size, TreeKind Kind = TreeKind.Leafy)
{
    public Vector2 Pos => new(X, Y);
    public float TrunkRadius => Size * 0.5f;
}

/// <summary>Only decoration, but nobody can build on it. X and Y are the middle of the bottom edge.</summary>
record Pyramid(float X, float Y, float Width, float Height);

/// <summary>A map: the path the food walks along, and everything that stands around it.</summary>
class Map(string name, Color ground, Vector2[] path)
{
    public string Name => name;
    public Vector2[] Path => path;

    public Color PathColor { get; init; } = new(222, 198, 152, 255);
    public Pond[] Water { get; init; } = [];
    public Tree[] Trees { get; init; } = [];
    public Pyramid[] Pyramids { get; init; } = [];
    public Theme Theme { get; init; }
    public Color ShoreColor { get; init; } = new(120, 96, 62, 255);

    List<Decoration>? decorations;

    // ---------- The path ----------

    /// <summary>Total length of the path in pixels.</summary>
    public float Length { get; } = Enumerable.Range(1, path.Length - 1).Sum(i => Vector2.Distance(path[i - 1], path[i]));

    /// <summary>The position and direction after walking a given distance along the path.</summary>
    public (Vector2 Pos, Vector2 Direction) PointAt(float distance)
    {
        for (int i = 1; i < path.Length; i++)
        {
            var segment = path[i] - path[i - 1];
            float length = segment.Length();
            if (distance <= length || i == path.Length - 1)
                return (path[i - 1] + segment / length * Math.Min(distance, length), segment / length);
            distance -= length;
        }
        throw new InvalidOperationException("A map needs at least two points");
    }

    float DistanceToPath(Vector2 pos) =>
        Enumerable.Range(1, path.Length - 1).Min(i => DistanceToSegment(pos, path[i - 1], path[i]));

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        if (ab == Vector2.Zero) return Vector2.Distance(p, a);
        float t = Math.Clamp(Vector2.Dot(p - a, ab) / ab.LengthSquared(), 0, 1);
        return Vector2.Distance(p, a + ab * t);
    }

    // ---------- Building and seeing ----------

    /// <summary>Animals that live in water can only stand in water, and all others only on land.</summary>
    public bool CanBuildAt(Vector2 pos, bool inWater)
    {
        const float r = Settings.TowerRadius;
        if (pos.X < r || pos.X > Settings.Width - r || pos.Y < r || pos.Y > Settings.PanelY - r)
            return false;
        if (Trees.Any(t => Vector2.Distance(t.Pos, pos) < t.Size + r * 0.6f))
            return false;

        if (Pyramids.Any(p => IsOnPyramid(p, pos))) return false;
        if (DistanceToPath(pos) < Settings.PathWidth / 2 + r) return false; // also keeps the bridges free

        return inWater
            ? Water.Any(w => Vector2.Distance(w.Center, pos) < w.Radius - r * 0.6f)
            : Water.All(w => Vector2.Distance(w.Center, pos) > w.Radius + r);
    }

    static bool IsOnPyramid(Pyramid p, Vector2 pos)
    {
        const float r = Settings.TowerRadius;
        float height = Math.Clamp((p.Y - pos.Y) / p.Height, 0, 1); // 0 at the bottom and 1 at the top
        return pos.Y > p.Y - p.Height - r && pos.Y < p.Y + r
            && MathF.Abs(pos.X - p.X) < p.Width / 2 * (1 - height) + r;
    }

    /// <summary>True if no tree trunk stands between the two points.</summary>
    public bool CanSee(Vector2 from, Vector2 to) =>
        Trees.All(t => DistanceToSegment(t.Pos, from, to) > t.TrunkRadius);

    /// <summary>How far you can see in one direction before a tree is in the way.</summary>
    public float ViewDistance(Vector2 from, Vector2 direction, float max)
    {
        foreach (var tree in Trees)
        {
            var toTree = tree.Pos - from;
            float along = Vector2.Dot(toTree, direction);
            float aside = MathF.Abs(toTree.X * direction.Y - toTree.Y * direction.X);
            if (along > 0 && aside < tree.TrunkRadius) max = Math.Min(max, along);
        }
        return max;
    }

    // ---------- Drawing ----------

    public void Draw()
    {
        decorations ??= CreateDecorations();

        DrawRectangle(0, 0, Settings.Width, Settings.Height, ground);
        foreach (var d in decorations.Where(d => !d.OnPath)) DrawDecoration(d);
        if (Water.Length > 0) DrawWater();

        // Three layers: soft shadow, dark edge and the road itself
        DrawRoad(Settings.PathWidth + 14, Paint.Shade(ground, -0.18f));
        DrawRoad(Settings.PathWidth + 6, Paint.Shade(PathColor, -0.35f));
        DrawRoad(Settings.PathWidth, PathColor);

        foreach (var d in decorations.Where(d => d.OnPath)) DrawDecoration(d);
        if (Water.Length > 0) DrawBridges();
        foreach (var p in Pyramids) DrawPyramid(p);
        foreach (var tree in Trees) Paint.Circle(tree.Pos + new Vector2(6, 9), tree.Size * 1.05f, Fade(Color.Black, 0.22f));
    }

    /// <summary>Trees are drawn last, because they are taller than everything else.</summary>
    public void DrawAbove()
    {
        for (int i = 0; i < Trees.Length; i++)
        {
            if (Trees[i].Kind == TreeKind.Cactus) DrawCactus(Trees[i]);
            else if (Trees[i].Kind == TreeKind.Rock) DrawRock(Trees[i]);
            else DrawTree(Trees[i], i);
        }
    }

    void DrawRoad(float width, Color color)
    {
        for (int i = 1; i < path.Length; i++)
        {
            DrawLineEx(path[i - 1], path[i], width, color);
            Paint.Circle(path[i], width / 2, color);
        }
    }

    void DrawWater()
    {
        var deep = new Color(38, 122, 150, 255);
        var shallow = new Color(62, 158, 176, 255);

        foreach (var w in Water) Paint.Circle(w.Center, w.Radius + 9, Paint.Shade(ground, -0.25f));
        foreach (var w in Water) Paint.Circle(w.Center, w.Radius + 5, ShoreColor);
        foreach (var w in Water) Paint.Circle(w.Center, w.Radius, shallow);
        foreach (var w in Water) Paint.Circle(w.Center, w.Radius - 9, deep);

        // Small waves that move slowly back and forth, and water lilies
        float time = (float)GetTime();
        var random = new Random(4);
        foreach (var w in Water)
            for (int i = 0; i < w.Radius / 9; i++)
            {
                float angle = random.NextSingle() * MathF.Tau, distance = MathF.Sqrt(random.NextSingle()) * (w.Radius - 18);
                var pos = w.Center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;

                if (i % 4 == 0 && Theme == Theme.Jungle)
                {
                    float size = 6 + random.NextSingle() * 3;
                    DrawCircleSector(pos, size + 1.5f, 30, 340, 24, Paint.Outline);
                    DrawCircleSector(pos, size, 34, 336, 24, new Color(96, 176, 84, 255));
                    if (i % 8 == 0) Paint.Ball(pos, 3.6f, new Color(250, 160, 200, 255));
                    continue;
                }
                pos.X += MathF.Sin(time * 0.8f + i * 1.7f) * 4;
                DrawLineEx(pos - new Vector2(7, 0), pos + new Vector2(7, 0), 2, Fade(Color.White, 0.28f));
            }
    }

    // Where the path crosses water it lies on wooden planks
    void DrawBridges()
    {
        const float Half = Settings.PathWidth / 2 + 2;
        var wood = new Color(170, 114, 66, 255);
        bool IsWater(Vector2 pos, float margin) => Water.Any(w => Vector2.Distance(w.Center, pos) < w.Radius + margin);

        int plank = 0;
        for (float d = 0; d < Length; d += 8)
        {
            var (pos, direction) = PointAt(d);
            if (!IsWater(pos, 14)) continue;

            var side = new Vector2(-direction.Y, direction.X);
            DrawLineEx(pos - side * (Half + 1), pos + side * (Half + 1), 9.5f, Paint.Outline);
            DrawLineEx(pos - side * Half, pos + side * Half, 6.5f, Paint.Shade(wood, plank++ % 3 * 0.09f));
        }

        // Rails with posts along both edges
        for (float d = 0; d < Length; d += 8)
        {
            var (pos, direction) = PointAt(d);
            if (!IsWater(pos, 14)) continue;

            var side = new Vector2(-direction.Y, direction.X);
            foreach (int s in (int[])[-1, 1])
            {
                var rail = pos + side * s * Half;
                DrawLineEx(rail - direction * 5, rail + direction * 5, 4.5f, Paint.Shade(wood, -0.4f));
                if ((int)(d / 8) % 4 == 0) Paint.Ball(rail, 4.2f, wood);
            }
        }
    }

    void DrawPyramid(Pyramid p)
    {
        var stone = new Color(236, 196, 112, 255);
        Vector2 top = new(p.X, p.Y - p.Height), left = new(p.X - p.Width / 2, p.Y), right = new(p.X + p.Width / 2, p.Y);
        var corner = new Vector2(p.X + p.Width * 0.14f, p.Y + p.Height * 0.07f); // the edge that points towards us

        // Shadow in the sand
        DrawTriangle(corner, new Vector2(p.X + p.Width * 0.72f, p.Y + 2), right + new Vector2(-10, -14), Fade(Color.Black, 0.18f));

        DrawTriangle(top, left, corner, stone);
        DrawTriangle(top, corner, right, Paint.Shade(stone, -0.3f));

        // Rows of stone blocks. They follow the two sides
        const int Rows = 11;
        for (int row = 1; row < Rows; row++)
        {
            float t = row / (float)Rows, next = (row + 1) / (float)Rows;
            Vector2 l = Vector2.Lerp(top, left, t), c = Vector2.Lerp(top, corner, t), r = Vector2.Lerp(top, right, t);
            Vector2 l2 = Vector2.Lerp(top, left, next), c2 = Vector2.Lerp(top, corner, next), r2 = Vector2.Lerp(top, right, next);
            DrawLineEx(l, c, 1.6f, Paint.Shade(stone, -0.22f));
            DrawLineEx(c, r, 1.6f, Paint.Shade(stone, -0.45f));

            for (int i = 1; i <= row; i++)
            {
                float x = (i - (row % 2 == 0 ? 0.5f : 0)) / (row + 0.5f);
                if (x is <= 0 or >= 1) continue;
                DrawLineEx(Vector2.Lerp(l, c, x), Vector2.Lerp(l2, c2, x), 1.2f, Paint.Shade(stone, -0.18f));
                if (i % 2 == 0) DrawLineEx(Vector2.Lerp(c, r, x), Vector2.Lerp(c2, r2, x), 1.2f, Paint.Shade(stone, -0.42f));
            }
        }

        // Golden top and outline
        float cap = 0.16f;
        DrawTriangle(top, Vector2.Lerp(top, left, cap), Vector2.Lerp(top, corner, cap), new Color(255, 220, 90, 255));
        DrawTriangle(top, Vector2.Lerp(top, corner, cap), Vector2.Lerp(top, right, cap), new Color(225, 165, 50, 255));
        foreach (var (a, b) in ((Vector2, Vector2)[])[(top, left), (left, corner), (corner, right), (right, top)])
        {
            DrawLineEx(a, b, 3, Paint.Outline);
            Paint.Circle(a, 1.5f, Paint.Outline);
        }
    }

    static void DrawCactus(Tree tree)
    {
        var green = new Color(84, 158, 84, 255);
        float s = tree.Size;
        Vector2 bottom = tree.Pos + new Vector2(0, s * 0.75f), top = tree.Pos + new Vector2(0, -s * 0.95f);
        Vector2[][] parts =
        [
            [bottom, top],
            [tree.Pos + new Vector2(0, s * 0.25f), tree.Pos + new Vector2(-s * 0.8f, s * 0.2f), tree.Pos + new Vector2(-s * 0.8f, -s * 0.4f)],
            [tree.Pos + new Vector2(0, -s * 0.05f), tree.Pos + new Vector2(s * 0.8f, -s * 0.1f), tree.Pos + new Vector2(s * 0.8f, -s * 0.65f)],
        ];

        for (int pass = 0; pass < 2; pass++)
            for (int p = 0; p < parts.Length; p++)
            {
                float width = (p == 0 ? s * 0.55f : s * 0.36f) + (pass == 0 ? 4 : 0);
                var color = pass == 0 ? Paint.Outline : green;
                for (int i = 0; i < parts[p].Length; i++)
                {
                    Paint.Circle(parts[p][i], width / 2, color);
                    if (i > 0) DrawLineEx(parts[p][i - 1], parts[p][i], width, color);
                }
            }

        // Light stripes and a flower on top
        foreach (float x in (float[])[-0.12f, 0.08f])
            DrawLineEx(bottom + new Vector2(x * s, 0), top + new Vector2(x * s, 2), 1.6f, Paint.Shade(green, 0.3f));
        Paint.Ball(top + new Vector2(0, -s * 0.25f), 4, new Color(255, 110, 150, 255));
    }

    static void DrawRock(Tree tree)
    {
        var stone = new Color(186, 140, 98, 255);
        float s = tree.Size;
        (float X, float Y, float R)[] parts = [(-0.45f, 0.15f, 0.55f), (0.45f, 0.2f, 0.5f), (0, -0.15f, 0.72f)];
        foreach (var (x, y, r) in parts) Paint.Circle(tree.Pos + new Vector2(x, y) * s, r * s + 2, Paint.Outline);
        foreach (var (x, y, r) in parts)
        {
            Paint.Circle(tree.Pos + new Vector2(x, y) * s, r * s, Paint.Shade(stone, -0.18f));
            Paint.Circle(tree.Pos + new Vector2(x - 0.06f, y - 0.1f) * s, r * s * 0.8f, stone);
            Paint.Circle(tree.Pos + new Vector2(x - 0.15f, y - 0.25f) * s, r * s * 0.35f, Paint.Shade(stone, 0.22f));
        }
        DrawLineEx(tree.Pos + new Vector2(0.1f, -0.4f) * s, tree.Pos + new Vector2(0.22f, 0.05f) * s, 2, Paint.Shade(stone, -0.4f));
    }

    static void DrawTree(Tree tree, int index)
    {
        Color[] greens = [new(58, 142, 66, 255), new(40, 122, 74, 255), new(88, 158, 58, 255)];
        var green = greens[index % greens.Length];
        float s = tree.Size, sway = MathF.Sin((float)GetTime() * 1.2f + index) * 1.5f;

        if (tree.Kind == TreeKind.Palm)
        {
            // A palm: long leaves around the trunk
            for (int i = 0; i < 9; i++)
            {
                float angle = i * MathF.Tau / 9 + index + sway * 0.03f;
                var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                var middle = tree.Pos + direction * s * 0.65f;
                var tip = tree.Pos + direction * s * 1.1f + new Vector2(0, 3);
                Paint.Bar(tree.Pos, middle, s * 0.24f, Paint.Shade(green, i % 2 * 0.15f));
                Paint.Bar(middle, tip, s * 0.14f, Paint.Shade(green, i % 2 * 0.15f));
            }
            Paint.Ball(tree.Pos + new Vector2(-3, 1), 4, new Color(130, 84, 50, 255));
            Paint.Ball(tree.Pos + new Vector2(4, 2), 4, new Color(130, 84, 50, 255));
            return;
        }

        // A leafy tree: a ring of round leaves, then a lighter top
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < 8; i++)
            {
                float angle = i * MathF.Tau / 8 + index;
                var leaf = tree.Pos + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * s * 0.62f + new Vector2(sway, 0);
                Paint.Circle(leaf, s * 0.42f + (pass == 0 ? 2 : 0), pass == 0 ? Paint.Outline : Paint.Shade(green, -0.15f));
            }
        Paint.Circle(tree.Pos + new Vector2(sway, 0), s * 0.68f, green);
        Paint.Circle(tree.Pos + new Vector2(sway - s * 0.18f, -s * 0.22f), s * 0.38f, Paint.Shade(green, 0.16f));
        Paint.Circle(tree.Pos + new Vector2(sway + s * 0.25f, s * 0.2f), s * 0.16f, Paint.Shade(green, 0.1f));
    }

    void DrawDecoration(Decoration d)
    {
        if (d.OnPath)
        {
            Paint.Circle(d.Pos, d.Size * 0.35f, Paint.Shade(PathColor, -0.13f));
            return;
        }

        var dark = Paint.Shade(ground, -0.22f);
        switch (d.Kind)
        {
            case 0 when Theme == Theme.Desert: // sand dune: a light top and a soft shadow
                DrawRing(d.Pos, d.Size * 4 - 2.5f, d.Size * 4, 200, 340, 24, Paint.Shade(ground, 0.3f));
                DrawRing(d.Pos + new Vector2(0, 4), d.Size * 4 - 3, d.Size * 4, 205, 335, 24, Paint.Shade(ground, -0.1f));
                break;
            case 0: // large soft patch
                Paint.Circle(d.Pos, d.Size * 5, Fade(Paint.Shade(ground, 0.15f), 0.18f));
                break;
            case 1 when Theme == Theme.Jungle: // fern
                for (int i = 0; i < 7; i++)
                {
                    float angle = MathF.PI + i * MathF.PI / 6;
                    var tip = d.Pos + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * d.Size * 2.2f;
                    DrawLineEx(d.Pos, tip, 3, i % 2 == 0 ? dark : Paint.Shade(ground, 0.14f));
                }
                break;
            case 1 when Theme == Theme.Desert: // ripples in the sand
                for (int i = 0; i < 2; i++)
                    DrawLineEx(d.Pos + new Vector2(i * 5, i * 5), d.Pos + new Vector2(i * 5 + d.Size * 2.4f, i * 5), 2, Paint.Shade(ground, -0.1f));
                break;
            case 1: // tuft
                for (int i = -1; i <= 1; i++)
                    DrawLineEx(d.Pos, d.Pos + new Vector2(i * d.Size * 0.6f, -d.Size * (i == 0 ? 1.4f : 1)), 2.2f, dark);
                break;
            case 2 when Theme == Theme.Jungle: // flower
                Color[] colors = [new(255, 110, 130, 255), new(255, 190, 70, 255), new(200, 130, 255, 255)];
                for (int i = 0; i < 5; i++)
                {
                    float angle = i * MathF.Tau / 5;
                    Paint.Circle(d.Pos + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 3.4f, 2.8f, colors[(int)(d.Size * 10) % 3]);
                }
                Paint.Circle(d.Pos, 2, new Color(255, 245, 200, 255));
                break;
            default: // stone
                Paint.Circle(d.Pos + new Vector2(1, 1.5f), d.Size * 0.6f, Paint.Shade(ground, -0.25f));
                Paint.Circle(d.Pos, d.Size * 0.55f, Paint.Shade(ground, 0.35f));
                break;
        }
    }

    // The same map always gets the same decorations, because the random seed is fixed
    List<Decoration> CreateDecorations()
    {
        var random = new Random(name.Sum(c => c));
        var result = new List<Decoration>();
        for (int i = 0; i < 260; i++)
        {
            var pos = new Vector2(random.Next(Settings.Width), random.Next(Settings.PanelY));
            int kind = i < 40 ? 0 : random.Next(1, 4) == 1 ? 2 : 1;
            float size = 4 + random.NextSingle() * 5;
            float distance = DistanceToPath(pos);
            if (kind != 0 && Pyramids.Any(p => IsOnPyramid(p, pos))) continue;
            if (Theme == Theme.Desert && kind == 0 && (distance < 70 || Pyramids.Any(p => Vector2.Distance(new(p.X, p.Y), pos) < p.Width) || Water.Any(w => Vector2.Distance(w.Center, pos) < w.Radius + 45))) continue;
            if (kind != 0 && Water.Any(w => Vector2.Distance(w.Center, pos) < w.Radius + 16)) continue;

            bool onPath = kind != 0 && distance < Settings.PathWidth / 2 - 5;
            if (onPath || kind == 0 || distance > Settings.PathWidth / 2 + 18)
                result.Add(new Decoration(pos, kind, size, onPath));
        }
        return result.OrderBy(d => d.Kind).ThenBy(d => d.Pos.Y).ToList();
    }

    record Decoration(Vector2 Pos, int Kind, float Size, bool OnPath);
}
