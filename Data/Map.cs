/// <summary>A round part of a lake. Several that overlap make a natural shape.</summary>
record Pond(float X, float Y, float Radius)
{
    public Vector2 Center => new(X, Y);
}

enum Theme { Grass, Jungle, Desert, Snow, Thailand }

enum TreeKind { Leafy, Palm, Cactus, Rock, SnowPine, IceBlock, Snowman, Stall, Barrels, CoconutPalm, Chedi, TukTuk, Moped, NeonSign }

/// <summary>A tree, cactus or big rock. The middle of it blocks the view.</summary>
record Tree(float X, float Y, float Size, TreeKind Kind = TreeKind.Leafy)
{
    public Vector2 Pos => new(X, Y);
    public float TrunkRadius => Size * 0.5f;
}

/// <summary>Only decoration, but nobody can build on it. X and Y are the middle of the bottom edge.</summary>
record Pyramid(float X, float Y, float Width, float Height);

/// <summary>Only decoration, like the pyramids. X and Y are the middle of the bottom edge.</summary>
record Igloo(float X, float Y, float Radius);

/// <summary>Only decoration, like the pyramids. X and Y are the middle of the bottom edge.</summary>
record Temple(float X, float Y, float Width);

/// <summary>A small boat on the water. It takes up space, so no animal can stand there.</summary>
record Boat(float X, float Y);

/// <summary>A string of lanterns between two points.</summary>
record LanternString(Vector2 From, Vector2 To);

/// <summary>A map: the path the food walks along, and everything that stands around it.</summary>
class Map(string name, Color ground, Vector2[] path)
{
    public string Name => name;
    public Vector2[] Path => path;

    public Color PathColor { get; init; } = new(222, 198, 152, 255);
    public Pond[] Water { get; init; } = [];
    public Tree[] Trees { get; init; } = [];
    public Pyramid[] Pyramids { get; init; } = [];
    public Igloo[] Igloos { get; init; } = [];
    public Temple[] Temples { get; init; } = [];
    public Boat[] Boats { get; init; } = [];
    public LanternString[] Lanterns { get; init; } = [];
    /// <summary>Frozen lakes. Animals can stand on them, and food slides faster over them.</summary>
    public Pond[] Ice { get; init; } = [];
    public Theme Theme { get; init; }
    public Color ShoreColor { get; init; } = new(120, 96, 62, 255);

    List<Decoration>? decorations;

    // ---------- The path ----------

    /// <summary>Makes all food slower or faster on this map.</summary>
    public float FoodSpeed { get; init; } = 1;

    /// <summary>How much of the end of every route that is gravel, in pixels.</summary>
    public float GravelLength { get; init; }

    /// <summary>A second entrance, if the map has one.</summary>
    public Vector2[]? SecondPath { get; init; }

    Route[]? routes;
    public Route[] Routes => routes ??= SecondPath == null ? [new(path)] : [new(path), new(SecondPath)];

    public float LongestRoute => Routes.Max(r => r.Length);

    float DistanceToPath(Vector2 pos) =>
        Routes.Min(route => Enumerable.Range(1, route.Points.Length - 1)
            .Min(i => DistanceToSegment(pos, route.Points[i - 1], route.Points[i])));

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        if (ab == Vector2.Zero) return Vector2.Distance(p, a);
        float t = Math.Clamp(Vector2.Dot(p - a, ab) / ab.LengthSquared(), 0, 1);
        return Vector2.Distance(p, a + ab * t);
    }

    public bool IsOnIce(Vector2 pos) => Ice.Any(p => Vector2.Distance(p.Center, pos) < p.Radius);

    // ---------- Building and seeing ----------

    /// <summary>Animals that live in water can only stand in water, and all others only on land.</summary>
    public bool CanBuildAt(Vector2 pos, bool inWater)
    {
        const float r = Settings.TowerRadius;
        if (pos.X < r || pos.X > Settings.Width - r || pos.Y < r || pos.Y > Settings.PanelY - r)
            return false;
        if (Trees.Any(t => Vector2.Distance(t.Pos, pos) < t.Size + r * 0.6f))
            return false;

        if (Boats.Any(b => MathF.Abs(b.X - pos.X) < 68 && MathF.Abs(b.Y - pos.Y) < 34)) return false;
        if (Temples.Any(t => IsOnTemple(t, pos))) return false;
        if (Pyramids.Any(p => IsOnPyramid(p, pos)) || Igloos.Any(i => IsOnIgloo(i, pos))) return false;
        if (DistanceToPath(pos) < Settings.PathWidth / 2 + r) return false; // also keeps the bridges free

        return inWater
            ? Water.Any(w => Vector2.Distance(w.Center, pos) < w.Radius - r * 0.6f)
            : Water.All(w => Vector2.Distance(w.Center, pos) > w.Radius + r);
    }

    static bool IsOnTemple(Temple t, Vector2 pos) =>
        MathF.Abs(t.X - pos.X) < t.Width * 0.5f + Settings.TowerRadius && pos.Y < t.Y + Settings.TowerRadius && pos.Y > t.Y - t.Width;

    static bool IsOnIgloo(Igloo igloo, Vector2 pos) =>
        pos.Y < igloo.Y + Settings.TowerRadius && Vector2.Distance(new(igloo.X, igloo.Y), pos) < igloo.Radius + Settings.TowerRadius;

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
        if (Ice.Length > 0) DrawIce();
        if (Theme == Theme.Thailand)
            foreach (var tree in Trees.Where(t => t.Kind == TreeKind.Stall)) // warm light on the ground
                for (int i = 4; i > 0; i--) Paint.Circle(tree.Pos + new Vector2(0, 14), tree.Size * (0.7f + i * 0.42f), Fade(new Color(255, 170, 80, 255), 0.07f));
        if (Water.Length > 0) DrawWater();
        foreach (var boat in Boats) DrawBoat(boat);

        // Three layers: soft shadow, dark edge and the road itself
        DrawRoad(Settings.PathWidth + 14, Paint.Shade(ground, -0.18f));
        DrawRoad(Settings.PathWidth + 6, Paint.Shade(PathColor, -0.35f));
        DrawRoad(Settings.PathWidth, PathColor);
        if (Ice.Length > 0) foreach (var route in Routes) DrawIcyRoad(route);
        if (Theme == Theme.Thailand) foreach (var route in Routes) DrawRoadMarkings(route);

        foreach (var d in decorations.Where(d => d.OnPath)) DrawDecoration(d);
        if (GravelLength > 0) DrawGravel();
        if (Water.Length > 0) foreach (var route in Routes) DrawBridges(route);
        foreach (var p in Pyramids) DrawPyramid(p);
        foreach (var igloo in Igloos) DrawIgloo(igloo);
        foreach (var temple in Temples) DrawTemple(temple);
        foreach (var tree in Trees) Paint.Circle(tree.Pos + new Vector2(6, 9), tree.Size * 1.05f, Fade(Color.Black, 0.22f));
    }

    /// <summary>Trees are drawn last, because they are taller than everything else.</summary>
    public void DrawAbove()
    {
        for (int i = 0; i < Trees.Length; i++)
        {
            if (Trees[i].Kind == TreeKind.Cactus) DrawCactus(Trees[i]);
            else if (Trees[i].Kind == TreeKind.Rock) DrawRock(Trees[i]);
            else if (Trees[i].Kind == TreeKind.SnowPine) DrawSnowPine(Trees[i]);
            else if (Trees[i].Kind == TreeKind.IceBlock) DrawIceBlock(Trees[i]);
            else if (Trees[i].Kind == TreeKind.Snowman) DrawSnowman(Trees[i]);
            else if (Trees[i].Kind == TreeKind.Stall) DrawStall(Trees[i], i);
            else if (Trees[i].Kind == TreeKind.Barrels) DrawBarrels(Trees[i]);
            else if (Trees[i].Kind == TreeKind.CoconutPalm) DrawCoconutPalm(Trees[i], i);
            else if (Trees[i].Kind == TreeKind.Chedi) DrawChedi(Trees[i]);
            else if (Trees[i].Kind == TreeKind.TukTuk) DrawTukTuk(Trees[i], i);
            else if (Trees[i].Kind == TreeKind.Moped) DrawMoped(Trees[i]);
            else if (Trees[i].Kind == TreeKind.NeonSign) DrawNeonSign(Trees[i], i);
            else DrawTree(Trees[i], i);
        }
        if (Theme == Theme.Snow) DrawFallingSnow();
        foreach (var lanterns in Lanterns) DrawLanterns(lanterns);
        if (Theme == Theme.Thailand) DrawSkyLanterns();
    }

    void DrawRoad(float width, Color color)
    {
        foreach (var route in Routes)
            for (int i = 1; i < route.Points.Length; i++)
            {
                DrawLineEx(route.Points[i - 1], route.Points[i], width, color);
                Paint.Circle(route.Points[i], width / 2, color);
            }
    }

    void DrawWater()
    {
        bool isCrystal = Theme == Theme.Thailand;
        var deep = isCrystal ? new Color(44, 190, 200, 255) : new Color(38, 122, 150, 255);
        var shallow = isCrystal ? new Color(140, 236, 222, 255) : new Color(62, 158, 176, 255);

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

                if (isCrystal && i == 0)
                {
                    // Pebbles on the bottom, and a fish that swims back and forth
                    Paint.Circle(pos, 3, Fade(new Color(236, 214, 160, 255), 0.55f));
                    Paint.Circle(pos + new Vector2(8, 5), 2, Fade(new Color(236, 214, 160, 255), 0.55f));
                    if (random.Next(3) > 0) continue;

                    float swim = time * 0.5f + w.X, direction = MathF.Cos(swim) > 0 ? 1 : -1;
                    var fish = pos + new Vector2(MathF.Sin(swim) * 16, 0);
                    var orange = new Color(255, 138, 58, 255);
                    DrawLineEx(fish - new Vector2(direction * 5, 0), fish - new Vector2(direction * 9, 3), 2.4f, orange);
                    DrawLineEx(fish - new Vector2(direction * 5, 0), fish - new Vector2(direction * 9, -3), 2.4f, orange);
                    DrawLineEx(fish - new Vector2(direction * 5, 0), fish + new Vector2(direction * 3, 0), 5, orange);
                    Paint.Circle(fish + new Vector2(direction * 3, 0), 2.5f, Color.White);
                    continue;
                }
                if (isCrystal && i == 1 && random.Next(3) == 0)
                {
                    // Lotus
                    for (int k = 0; k < 7; k++)
                    {
                        float petal = k * MathF.Tau / 7;
                        Paint.Circle(pos + new Vector2(MathF.Cos(petal), MathF.Sin(petal)) * 4, 3, k % 2 == 0 ? new Color(255, 142, 190, 255) : new Color(255, 184, 214, 255));
                    }
                    Paint.Circle(pos, 2.4f, new Color(255, 222, 96, 255));
                    continue;
                }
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
    void DrawBridges(Route route)
    {
        const float Half = Settings.PathWidth / 2 + 2;
        var wood = new Color(170, 114, 66, 255);
        bool IsWater(Vector2 pos, float margin) => Water.Any(w => Vector2.Distance(w.Center, pos) < w.Radius + margin);

        int plank = 0;
        for (float d = 0; d < route.Length; d += 8)
        {
            var (pos, direction) = route.PointAt(d);
            if (!IsWater(pos, 14)) continue;

            var side = new Vector2(-direction.Y, direction.X);
            DrawLineEx(pos - side * (Half + 1), pos + side * (Half + 1), 9.5f, Paint.Outline);
            DrawLineEx(pos - side * Half, pos + side * Half, 6.5f, Paint.Shade(wood, plank++ % 3 * 0.09f));
        }

        // Rails with posts along both edges
        for (float d = 0; d < route.Length; d += 8)
        {
            var (pos, direction) = route.PointAt(d);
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

    void DrawIce()
    {
        var ice = new Color(172, 218, 240, 255);
        foreach (var p in Ice) Paint.Circle(p.Center, p.Radius + 8, Paint.Shade(ground, -0.1f));
        foreach (var p in Ice) Paint.Circle(p.Center, p.Radius + 3, Color.White);
        foreach (var p in Ice) Paint.Circle(p.Center, p.Radius, ice);
        foreach (var p in Ice) Paint.Circle(p.Center, p.Radius * 0.8f, Paint.Shade(ice, 0.16f));

        // Cracks and shiny stripes. The seed is fixed, so they stay in the same place
        var random = new Random(11);
        foreach (var p in Ice)
            for (int i = 0; i < 5; i++)
            {
                float angle = random.NextSingle() * MathF.Tau, distance = random.NextSingle() * p.Radius * 0.65f;
                var pos = p.Center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;
                if (i < 2)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        var next = pos + new Vector2(random.Next(5, 13), random.Next(-9, 10));
                        DrawLineEx(pos, next, 1.6f, Paint.Shade(ice, -0.2f));
                        pos = next;
                    }
                    continue;
                }
                DrawLineEx(pos, pos + new Vector2(14, -14), 3, Fade(Color.White, 0.75f));
                DrawLineEx(pos + new Vector2(8, 1), pos + new Vector2(16, -7), 2, Fade(Color.White, 0.75f));
            }
    }

    // The part of the path that lies on ice is blue and shiny, so you can see where it is slippery
    void DrawIcyRoad(Route route)
    {
        var icy = new Color(116, 184, 222, 255);
        for (float d = 0; d < route.Length; d += 6)
        {
            var (pos, _) = route.PointAt(d);
            if (IsOnIce(pos)) Paint.Circle(pos, Settings.PathWidth / 2, icy);
        }
        for (float d = 0; d < route.Length; d += 34)
        {
            var (pos, direction) = route.PointAt(d);
            if (!IsOnIce(pos)) continue;
            var side = new Vector2(-direction.Y, direction.X) * ((int)(d / 34) % 3 - 1) * 10;
            DrawLineEx(pos + side - direction * 8, pos + side + direction * 8, 2.4f, Fade(Color.White, 0.6f));
        }
    }

    void DrawIgloo(Igloo igloo)
    {
        var snow = new Color(236, 246, 253, 255);
        var line = new Color(160, 194, 220, 255);
        var center = new Vector2(igloo.X, igloo.Y);
        float r = igloo.Radius;

        Paint.Circle(center + new Vector2(0, 1), 3, line);
        DrawRectangleRec(new Rectangle(center.X - r - 6, center.Y - 3, r * 2 + 12, 9), Paint.Shade(ground, -0.14f));
        DrawCircleSector(center, r + 3, 180, 360, 64, Paint.Outline);
        DrawCircleSector(center, r, 180, 360, 64, Paint.Shade(snow, -0.1f));
        DrawCircleSector(center + new Vector2(-r * 0.08f, 0), r * 0.9f, 180, 360, 64, snow);

        // Rows of snow blocks
        for (int row = 1; row <= 4; row++)
        {
            float y = r * row * 0.21f, half = MathF.Sqrt(r * r - y * y), below = MathF.Sqrt(r * r - (y - r * 0.21f) * (y - r * 0.21f));
            DrawLineEx(center + new Vector2(-half, -y), center + new Vector2(half, -y), 2, line);
            for (int i = -3; i <= 3; i++)
            {
                float x = (i + row % 2 * 0.5f) / 3.6f;
                if (MathF.Abs(x) < 1) DrawLineEx(center + new Vector2(x * below, -y + r * 0.21f), center + new Vector2(x * half, -y), 2, line);
            }
        }

        // The entrance, with warm light inside
        var door = center + new Vector2(-r * 0.25f, 0);
        DrawCircleSector(door, r * 0.46f + 3, 180, 360, 40, Paint.Outline);
        DrawCircleSector(door, r * 0.46f, 180, 360, 40, snow);
        DrawCircleSector(door, r * 0.31f + 2, 180, 360, 40, Paint.Outline);
        DrawCircleSector(door, r * 0.31f, 180, 360, 40, new Color(255, 178, 84, 255));
        DrawCircleSector(door, r * 0.18f, 180, 360, 40, new Color(255, 224, 140, 255));
        DrawLineEx(center + new Vector2(-r - 3, 0), center + new Vector2(r + 3, 0), 3, Paint.Outline);
    }

    // A market stall with a striped roof, goods on the table and smoke from the grill
    static void DrawStall(Tree tree, int index)
    {
        Color[] colors = [new(224, 72, 78, 255), new(52, 150, 160, 255), new(240, 158, 52, 255), new(150, 92, 190, 255)];
        var color = colors[index % colors.Length];
        var cream = new Color(255, 238, 208, 255);
        var wood = new Color(140, 90, 58, 255);
        float s = tree.Size, half = s * 1.05f, time = (float)GetTime();
        var pos = tree.Pos;

        // Posts, the lit room behind and the table
        Paint.RoundedBox(new Rectangle(pos.X - half - 2, pos.Y - s * 0.5f, half * 2 + 4, s * 1.35f + 2), 4, Paint.Outline);
        Paint.RoundedBox(new Rectangle(pos.X - half, pos.Y - s * 0.5f, half * 2, s * 0.9f), 2, new Color(255, 196, 104, 255));
        Paint.RoundedBox(new Rectangle(pos.X - half, pos.Y + s * 0.38f, half * 2, s * 0.45f), 3, wood);
        DrawLineEx(pos + new Vector2(-half, s * 0.4f), pos + new Vector2(half, s * 0.4f), 3, Paint.Shade(wood, 0.3f));

        // Bowls and fruit on the table
        for (int i = -1; i <= 1; i++)
        {
            var goods = pos + new Vector2(i * s * 0.62f, s * 0.28f);
            switch ((index + i + 3) % 3)
            {
                case 0: // coconut with a straw
                    DrawLineEx(goods, goods + new Vector2(s * 0.16f, -s * 0.36f), 2, new Color(255, 96, 130, 255));
                    Paint.Ball(goods, s * 0.2f, new Color(120, 184, 84, 255));
                    Paint.Circle(goods + new Vector2(0, -s * 0.07f), s * 0.1f, Color.White);
                    break;
                case 1: // mangoes
                    Paint.Ball(goods + new Vector2(-s * 0.1f, 0), s * 0.15f, new Color(255, 190, 50, 255));
                    Paint.Ball(goods + new Vector2(s * 0.12f, 0), s * 0.15f, new Color(255, 150, 60, 255));
                    break;
                default: // grilled skewers
                    for (int k = -1; k <= 1; k++)
                        Paint.Bar(goods + new Vector2(k * s * 0.13f, s * 0.12f), goods + new Vector2(k * s * 0.13f, -s * 0.2f), s * 0.08f, new Color(196, 104, 52, 255));
                    break;
            }
        }

        // The roof: stripes with round edges
        const int Stripes = 6;
        float width = (half * 2 + 8) / Stripes, left = pos.X - half - 4, top = pos.Y - s * 0.95f, bottom = pos.Y - s * 0.22f;
        Paint.RoundedBox(new Rectangle(left - 2, top - 2, width * Stripes + 4, bottom - top + 4), 4, Paint.Outline);
        for (int i = 0; i < Stripes; i++) Paint.Circle(new Vector2(left + (i + 0.5f) * width, bottom), width / 2 + 2, Paint.Outline);
        for (int i = 0; i < Stripes; i++)
        {
            var stripe = i % 2 == 0 ? color : cream;
            DrawRectangleRec(new Rectangle(left + i * width, top, width + 0.3f, bottom - top), stripe);
            Paint.Circle(new Vector2(left + (i + 0.5f) * width, bottom), width / 2, stripe);
        }
        DrawRectangleRec(new Rectangle(left, top, width * Stripes, 4), Fade(Color.White, 0.25f));

        // Smoke from every second stall
        if (index % 2 == 0)
            for (int i = 0; i < 4; i++)
            {
                float t = (time * 0.35f + i * 0.25f + index * 0.13f) % 1;
                Paint.Circle(new Vector2(pos.X + s * 0.5f + MathF.Sin(t * 5 + i) * 5, top - t * 34), 4 + t * 8, Fade(new Color(220, 220, 235, 255), 0.28f * (1 - t)));
            }
    }

    static void DrawBarrels(Tree tree)
    {
        var wood = new Color(156, 100, 62, 255);
        float s = tree.Size;
        foreach (var (x, y) in ((float, float)[])[(-0.5f, 0.2f), (0.55f, 0.3f), (0, -0.35f)])
        {
            var pos = tree.Pos + new Vector2(x, y) * s;
            Paint.Ball(pos, s * 0.55f, wood);
            DrawRing(pos, s * 0.34f, s * 0.42f, 0, 360, 32, new Color(96, 100, 118, 255));
            DrawLineEx(pos + new Vector2(-s * 0.3f, 0), pos + new Vector2(s * 0.3f, 0), 1.6f, Paint.Shade(wood, -0.35f));
        }
    }

    // A longtail boat: slim hull, a high bow with ribbons, a roof and a long motor shaft
    static void DrawBoat(Boat boat)
    {
        float time = (float)GetTime();
        var pos = new Vector2(boat.X, boat.Y + MathF.Sin(time * 1.3f + boat.X) * 1.5f);
        var wood = new Color(176, 98, 54, 255);
        Color[] ribbons = [new(255, 96, 150, 255), new(255, 214, 70, 255), new(88, 206, 120, 255)];

        // The motor and its shaft behind the boat
        Paint.Bar(pos + new Vector2(-42, 1), pos + new Vector2(-62, 9), 2, new Color(150, 156, 172, 255));
        Paint.Ball(pos + new Vector2(-40, -2), 4.5f, new Color(108, 116, 136, 255));

        // The hull bends upwards towards the bow
        Vector2 Hull(float t) => pos + new Vector2(-44 + 92 * t, 5 - MathF.Pow(t, 4) * 25 - MathF.Pow(1 - t, 6) * 6);
        for (int pass = 0; pass < 3; pass++)
            for (float t = 0; t < 1; t += 0.03f)
            {
                float width = 13 - MathF.Pow(t, 3) * 9;
                DrawLineEx(Hull(t), Hull(Math.Min(1, t + 0.05f)), pass == 0 ? width + 5 : pass == 1 ? width : 3,
                    pass == 0 ? Paint.Outline : pass == 1 ? wood : new Color(250, 214, 120, 255));
            }

        // Fruit for sale, and the roof on four posts
        for (int i = 0; i < 3; i++)
            Paint.Ball(pos + new Vector2(17 + i * 7, -2 - i), 4, i % 2 == 0 ? new Color(255, 176, 50, 255) : new Color(128, 192, 80, 255));
        foreach (int x in (int[])[-26, 8]) Paint.Bar(pos + new Vector2(x, 2), pos + new Vector2(x, -13), 1.6f, wood);
        Paint.RoundedBox(new Rectangle(pos.X - 34, pos.Y - 21, 50, 11), 5, Paint.Outline);
        Paint.RoundedBox(new Rectangle(pos.X - 32, pos.Y - 19, 46, 7), 3, new Color(52, 160, 170, 255));
        for (int i = 0; i < 4; i++) DrawRectangleRec(new Rectangle(pos.X - 28 + i * 12, pos.Y - 19, 5, 7), new Color(255, 240, 214, 255));

        // Ribbons and flowers around the bow
        for (int i = 0; i < 3; i++)
        {
            var knot = Hull(0.93f) + new Vector2(-1, 2 + i * 2);
            var end = knot + new Vector2(-3 + i * 4 + MathF.Sin(time * 3 + i) * 2, 13 + i % 2 * 3);
            Paint.Bar(knot, end, 2, ribbons[i]);
        }
        Paint.Ball(Hull(0.94f), 4.2f, ribbons[0]);
        Paint.Circle(Hull(0.94f), 1.6f, ribbons[1]);
    }

    // A temple with white walls, golden columns and three layers of roof
    void DrawTemple(Temple temple)
    {
        var gold = new Color(250, 196, 66, 255);
        var red = new Color(206, 72, 48, 255);
        var green = new Color(38, 132, 98, 255);
        var wall = new Color(255, 244, 224, 255);
        float w = temple.Width, x = temple.X, y = temple.Y;

        for (int i = 5; i > 0; i--) Paint.Circle(new Vector2(x, y - w * 0.3f), w * (0.3f + i * 0.09f), Fade(new Color(255, 190, 90, 255), 0.06f));

        // Steps
        for (int i = 0; i < 3; i++)
        {
            float half = w * (0.5f - i * 0.035f);
            Paint.RoundedBox(new Rectangle(x - half - 2, y - 6 - i * 6, half * 2 + 4, 9), 2, Paint.Outline);
            Paint.RoundedBox(new Rectangle(x - half, y - 5 - i * 6, half * 2, 6), 1, Paint.Shade(wall, -0.12f));
        }

        // Walls, columns, windows and the door
        float floor = y - 17, height = w * 0.23f, wide = w * 0.4f;
        DrawRectangleRec(new Rectangle(x - wide - 2, floor - height, wide * 2 + 4, height + 1), Paint.Outline);
        DrawRectangleRec(new Rectangle(x - wide, floor - height, wide * 2, height), wall);
        for (int i = -3; i <= 3; i++)
        {
            if (i == 0) continue;
            Paint.Bar(new Vector2(x + i * wide * 0.31f, floor - 1), new Vector2(x + i * wide * 0.31f, floor - height), 3.4f, gold);
        }
        Paint.RoundedBox(new Rectangle(x - 10, floor - height * 0.86f, 20, height * 0.86f), 6, Paint.Outline);
        Paint.RoundedBox(new Rectangle(x - 8, floor - height * 0.8f, 16, height * 0.8f), 5, new Color(255, 186, 84, 255));
        DrawLineEx(new Vector2(x, floor), new Vector2(x, floor - height * 0.7f), 1.6f, red);

        // The roofs, from the widest to the narrowest
        for (int layer = 0; layer < 3; layer++)
        {
            float half = w * (0.5f - layer * 0.12f), bottom = floor - height + 4 - layer * w * 0.115f, tall = w * (0.42f - layer * 0.03f);
            Vector2 top = new(x, bottom - tall), left = new(x - half, bottom), right = new(x + half, bottom);

            Vector2 innerTop = top + new Vector2(0, 7), innerLeft = left + new Vector2(13, -3), innerRight = right + new Vector2(-13, -3);
            DrawTriangle(top, left, right, green);
            DrawTriangle(innerTop, innerLeft, innerRight, red);

            // Rows of roof tiles
            for (int row = 1; row < 4; row++)
            {
                float t = row / 4f;
                DrawLineEx(Vector2.Lerp(innerTop, innerLeft, t), Vector2.Lerp(innerTop, innerRight, t), 1.3f, Paint.Shade(red, -0.25f));
            }

            // Golden edges that curl up at the ends
            foreach (var (corner, side) in ((Vector2, int)[])[(left, -1), (right, 1)])
            {
                var curl = corner + new Vector2(side * 5, -14);
                Paint.Bar(top, corner, 3, gold);
                Paint.Bar(corner, curl, 1.8f, gold);
                Paint.Circle(curl, 1.4f, gold);
            }
            Paint.Bar(left, right, 2.6f, gold);
            if (layer == 2)
            {
                Paint.Bar(top, top + new Vector2(0, -15), 2.6f, gold);
                Paint.Ball(top + new Vector2(0, -4), 4, gold);
            }
        }
    }

    // A golden bell-shaped tower
    static void DrawChedi(Tree tree)
    {
        var gold = new Color(248, 194, 62, 255);
        float s = tree.Size;
        var pos = tree.Pos + new Vector2(0, s * 0.75f);
        for (int pass = 0; pass < 2; pass++)
        {
            float extra = pass == 0 ? 2.4f : 0;
            for (float t = 0; t <= 1; t += 0.012f)
            {
                float half = t switch
                {
                    < 0.09f => 1f,
                    < 0.18f => 0.86f,
                    < 0.27f => 0.72f,
                    < 0.52f => 0.6f - MathF.Pow((t - 0.27f) / 0.25f, 2.2f) * 0.3f,
                    < 0.58f => 0.34f,
                    _ => 0.2f * (1 - (t - 0.58f) / 0.42f) + 0.02f,
                };
                float y = -t * s * 2.35f;
                var color = pass == 0 ? Paint.Outline : Paint.Shade(gold, (int)(t * 34) % 3 == 0 ? -0.16f : 0);
                DrawLineEx(pos + new Vector2(-half * s - extra, y), pos + new Vector2(half * s + extra, y), s * 0.045f + 0.6f + extra * 1.6f, color);
            }
        }
        DrawLineEx(pos + new Vector2(-s * 0.3f, -s * 0.72f), pos + new Vector2(-s * 0.22f, -s * 1.05f), 2.6f, Fade(Color.White, 0.6f));
    }

    static void DrawTukTuk(Tree tree, int index)
    {
        float s = tree.Size;
        var pos = tree.Pos;
        var blue = index % 2 == 0 ? new Color(44, 116, 214, 255) : new Color(226, 70, 120, 255);
        var yellow = new Color(255, 208, 66, 255);

        // Wheels, body, windscreen and roof
        foreach (float x in (float[])[-0.75f, 0.85f])
        {
            Paint.Circle(pos + new Vector2(x * s, s * 0.62f), s * 0.3f, Paint.Outline);
            Paint.Circle(pos + new Vector2(x * s, s * 0.62f), s * 0.13f, new Color(200, 206, 220, 255));
        }
        foreach (float x in (float[])[-1.02f, -0.1f, 0.55f])
            Paint.Bar(pos + new Vector2(x * s, 0), pos + new Vector2((x == 0.55f ? 0.38f : x) * s, -s * 0.72f), 2, new Color(200, 206, 220, 255));
        Paint.RoundedBox(new Rectangle(pos.X - s * 1.15f - 2, pos.Y - 2, s * 1.75f + 4, s * 0.6f + 4), 6, Paint.Outline);
        Paint.RoundedBox(new Rectangle(pos.X - s * 1.15f, pos.Y, s * 1.75f, s * 0.6f), 5, blue);
        Paint.Bar(pos + new Vector2(s * 0.55f, s * 0.12f), pos + new Vector2(s * 1.02f, s * 0.42f), s * 0.28f, blue);
        DrawLineEx(pos + new Vector2(-s * 1.1f, s * 0.32f), pos + new Vector2(s * 0.55f, s * 0.32f), 3.4f, yellow);
        Paint.RoundedBox(new Rectangle(pos.X - s * 0.95f, pos.Y - s * 0.3f, s * 0.75f, s * 0.34f), 4, new Color(214, 62, 74, 255));
        Paint.RoundedBox(new Rectangle(pos.X - s * 1.25f - 2, pos.Y - s * 0.95f - 2, s * 1.85f + 4, s * 0.3f + 4), 6, Paint.Outline);
        Paint.RoundedBox(new Rectangle(pos.X - s * 1.25f, pos.Y - s * 0.95f, s * 1.85f, s * 0.3f), 5, yellow);
        for (int i = 0; i < 5; i++) Paint.Circle(pos + new Vector2((-1.08f + i * 0.37f) * s, -s * 0.6f), 2, i % 2 == 0 ? new Color(255, 96, 120, 255) : new Color(110, 230, 190, 255));

        // Headlight
        var light = pos + new Vector2(s * 1.12f, s * 0.2f);
        for (int i = 4; i > 0; i--) Paint.Circle(light, 3 + i * 3, Fade(new Color(255, 236, 160, 255), 0.1f));
        Paint.Ball(light, 4, new Color(255, 240, 180, 255));
    }

    // The asphalt ends and the food walks on over sand and gravel.
    // Each layer is drawn for all routes before the next, so they melt together where they meet
    void DrawGravel()
    {
        const float Half = Settings.PathWidth / 2;
        var sand = new Color(222, 184, 126, 255);

        void Layer(float skip, float radius, float wobble, Color color)
        {
            foreach (var route in Routes)
                for (float d = route.Length - GravelLength + skip; d < route.Length; d += 5)
                    Paint.Circle(route.PointAt(d).Pos, radius + MathF.Sin(d * 0.21f) * wobble, color);
        }
        Layer(14, Half + 4, 1.4f, Paint.Shade(sand, -0.38f));
        Layer(0, Half + 1, 1.4f, sand);
        Layer(8, Half - 7, 2.5f, Paint.Shade(sand, 0.14f));

        // Loose sand and stones that spill out on the asphalt, and gravel all the way to the end
        Color[] stones = [Paint.Shade(sand, -0.32f), Paint.Shade(sand, 0.45f), new(150, 140, 132, 255), Paint.Shade(sand, -0.18f)];
        var random = new Random(23);
        foreach (var route in Routes)
        {
            float start = route.Length - GravelLength;
            for (int i = 0; i < 16; i++)
            {
                var (pos, direction) = route.PointAt(start - 18 - random.NextSingle() * 26);
                var side = new Vector2(-direction.Y, direction.X) * (random.NextSingle() * 2 - 1) * (Half - 4);
                Paint.Circle(pos + side, 1.4f + random.NextSingle() * 2.6f, sand);
            }
            for (float d = start; d < route.Length; d += 7)
            {
                var (pos, direction) = route.PointAt(d);
                var side = new Vector2(-direction.Y, direction.X) * (random.NextSingle() * 2 - 1) * (Half - 3);
                float size = 1.1f + random.NextSingle() * 1.9f;
                Paint.Circle(pos + side + new Vector2(0.6f, 1), size, Paint.Shade(sand, -0.4f));
                Paint.Circle(pos + side, size, stones[random.Next(stones.Length)]);
            }
        }
    }

    // A white dashed line, so the path looks like a real street
    void DrawRoadMarkings(Route route)
    {
        for (float d = 0; d < route.Length - GravelLength - 30; d += 30)
        {
            var (a, _) = route.PointAt(d);
            var (b, _) = route.PointAt(d + 13);
            DrawLineEx(a, b, 2.6f, new Color(236, 230, 210, 255));
        }
    }

    // A green delivery moped with a box on the back
    static void DrawMoped(Tree tree)
    {
        float s = tree.Size;
        var green = new Color(38, 178, 84, 255);
        var dark = new Color(58, 62, 78, 255);
        Vector2 At(float x, float y) => tree.Pos + new Vector2(x, y) * s;

        // Wheels
        foreach (float x in (float[])[-0.72f, 0.82f])
        {
            Paint.Circle(At(x, 0.6f), s * 0.36f, Paint.Outline);
            Paint.Circle(At(x, 0.6f), s * 0.17f, new Color(206, 212, 224, 255));
        }

        // Body: from the back wheel, over the floor and up to the handlebars
        Paint.Bar(At(0.82f, 0.6f), At(0.52f, -0.55f), s * 0.17f, new Color(206, 212, 224, 255));
        Paint.Bar(At(-0.1f, 0.5f), At(0.5f, 0.5f), s * 0.2f, dark);
        Paint.Bar(At(0.44f, 0.45f), At(0.52f, -0.35f), s * 0.3f, green);
        Paint.Bar(At(-0.75f, 0.2f), At(-0.12f, 0.24f), s * 0.44f, green);
        Paint.Bar(At(-0.6f, -0.08f), At(-0.02f, -0.06f), s * 0.17f, dark);
        Paint.Bar(At(0.36f, -0.66f), At(0.62f, -0.58f), s * 0.12f, dark);
        DrawLineEx(At(-0.78f, 0.24f), At(-0.2f, 0.26f), 2, Color.White);

        // Delivery box with a picture of a bowl
        var box = new Rectangle(tree.Pos.X - s * 1.12f, tree.Pos.Y - s * 0.95f, s * 0.8f, s * 0.8f);
        Paint.RoundedBox(new Rectangle(box.X - 2, box.Y - 2, box.Width + 4, box.Height + 4), 4, Paint.Outline);
        Paint.RoundedBox(box, 3, green);
        DrawRectangleRec(new Rectangle(box.X, box.Y + box.Height * 0.2f, box.Width, 2), Paint.Shade(green, -0.3f));
        DrawCircleSector(new Vector2(box.X + box.Width / 2, box.Y + box.Height * 0.52f), s * 0.23f, 0, 180, 20, Color.White);

        // Headlight
        for (int i = 4; i > 0; i--) Paint.Circle(At(0.66f, -0.28f), 2 + i * 2.6f, Fade(new Color(255, 236, 160, 255), 0.12f));
        Paint.Ball(At(0.66f, -0.28f), 3.4f, new Color(255, 240, 180, 255));
    }

    // A sign on a pole that lights up and blinks now and then
    static void DrawNeonSign(Tree tree, int index)
    {
        string[] words = ["NOODLES", "SMOOTHIE", "MASSAGE"];
        Color[] colors = [new(255, 92, 158, 255), new(84, 226, 236, 255), new(255, 214, 82, 255)];
        var color = colors[index % 3];
        string word = words[index % 3];
        float s = tree.Size, width = Text.Measure(word, 14) + 16, time = (float)GetTime();
        bool isLit = MathF.Sin(time * 2.3f + index) > -0.93f;

        Paint.Bar(tree.Pos + new Vector2(0, s), tree.Pos + new Vector2(0, -s * 0.2f), 3, new Color(108, 112, 130, 255));
        var sign = new Rectangle(tree.Pos.X - width / 2, tree.Pos.Y - s - 6, width, 24);
        if (isLit)
            for (int i = 3; i > 0; i--) Paint.RoundedBox(new Rectangle(sign.X - i * 4, sign.Y - i * 4, sign.Width + i * 8, sign.Height + i * 8), 12, Fade(color, 0.12f));
        Paint.RoundedBox(new Rectangle(sign.X - 2, sign.Y - 2, sign.Width + 4, sign.Height + 4), 8, isLit ? color : Paint.Shade(color, -0.5f));
        Paint.RoundedBox(sign, 6, new Color(44, 36, 66, 255));
        Text.DrawCentered(word, tree.Pos.X, sign.Y + 5, 14, isLit ? Paint.Shade(color, 0.45f) : Paint.Shade(color, -0.4f));
    }

    static void DrawCoconutPalm(Tree tree, int index)
    {
        float s = tree.Size, lean = index % 2 == 0 ? 1 : -1, sway = MathF.Sin((float)GetTime() * 1.1f + index) * 1.6f;
        var bark = new Color(158, 112, 72, 255);
        Vector2 bottom = tree.Pos + new Vector2(0, s * 0.8f);
        Vector2 Trunk(float t) => bottom + new Vector2(lean * t * t * s * 0.55f + sway * t, -t * s * 1.7f);

        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < 12; i++)
                DrawLineEx(Trunk(i / 12f), Trunk((i + 1.2f) / 12f), 7.5f - i * 0.25f + (pass == 0 ? 4 : 0), pass == 0 ? Paint.Outline : Paint.Shade(bark, i % 2 * -0.16f));

        // Leaves that hang down in arches
        var top = Trunk(1);
        for (int i = 0; i < 9; i++)
        {
            float angle = i * MathF.Tau / 9 + 0.2f;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle) * 0.75f);
            Vector2 middle = top + direction * s * 0.55f + new Vector2(0, -s * 0.1f), tip = top + direction * s * 1.02f + new Vector2(sway * 0.5f, s * 0.22f);
            var green = Paint.Shade(new Color(56, 156, 92, 255), i % 2 * 0.17f);
            Paint.Bar(top, middle, s * 0.2f, green);
            Paint.Bar(middle, tip, s * 0.12f, green);
        }
        foreach (int x in (int[])[-4, 1, 5]) Paint.Ball(top + new Vector2(x, 4 + x % 2), 3.8f, new Color(134, 86, 50, 255));
    }

    // Paper lanterns that rise slowly over the market
    static void DrawSkyLanterns()
    {
        float time = (float)GetTime();
        for (int i = 0; i < 9; i++)
        {
            float t = (time * (0.018f + i % 3 * 0.005f) + i * 0.111f) % 1;
            var pos = new Vector2((i * 173 + 60) % Settings.Width + MathF.Sin(time * 0.5f + i) * 12, Settings.PanelY + 20 - t * (Settings.PanelY + 50));
            float size = 5 + i % 3, alpha = 0.85f * MathF.Sin(t * MathF.PI);
            for (int k = 4; k > 0; k--) Paint.Circle(pos, size * (1 + k * 0.7f), Fade(new Color(255, 170, 70, 255), 0.07f * alpha));
            Paint.RoundedBox(new Rectangle(pos.X - size * 0.8f, pos.Y - size, size * 1.6f, size * 2.1f), size * 0.6f, Fade(new Color(255, 176, 84, 255), alpha));
            Paint.Circle(pos + new Vector2(0, size * 0.6f), size * 0.45f, Fade(new Color(255, 242, 180, 255), alpha));
        }
    }

    static void DrawLantern(Vector2 pos, float size, Color color)
    {
        for (int i = 4; i > 0; i--) Paint.Circle(pos, size * (1 + i * 0.8f), Fade(color, 0.09f));
        Paint.Circle(pos, size + 1.6f, Paint.Outline);
        Paint.Circle(pos, size, color);
        Paint.Circle(pos, size * 0.5f, Paint.Shade(color, 0.6f));
    }

    // A rope that hangs down a little in the middle, with lanterns that swing
    static void DrawLanterns(LanternString lanterns)
    {
        Color[] colors = [new(255, 204, 100, 255), new(255, 112, 96, 255), new(110, 214, 206, 255)];
        float length = Vector2.Distance(lanterns.From, lanterns.To), time = (float)GetTime();
        Vector2 Point(float t) => Vector2.Lerp(lanterns.From, lanterns.To, t) + new Vector2(0, MathF.Sin(t * MathF.PI) * length * 0.12f);

        for (int i = 0; i < 16; i++) DrawLineEx(Point(i / 16f), Point((i + 1) / 16f), 1.8f, Paint.Outline);
        int count = Math.Max(2, (int)(length / 34));
        for (int i = 0; i < count; i++)
        {
            var pos = Point((i + 0.5f) / count) + new Vector2(MathF.Sin(time * 1.4f + i) * 1.2f, 6);
            DrawLantern(pos, 4.6f, colors[i % colors.Length]);
        }
        Paint.Ball(lanterns.From, 3.4f, new Color(140, 90, 58, 255));
        Paint.Ball(lanterns.To, 3.4f, new Color(140, 90, 58, 255));
    }

    static void DrawSnowPine(Tree tree)
    {
        float s = tree.Size;
        var green = new Color(48, 108, 96, 255);
        Paint.Bar(tree.Pos + new Vector2(0, s * 0.7f), tree.Pos + new Vector2(0, s), s * 0.24f, new Color(112, 78, 56, 255));

        // Three layers of branches with snow on each of them
        for (int i = 0; i < 3; i++)
        {
            float half = s * (0.9f - i * 0.2f), y = s * (0.72f - i * 0.55f), height = s * 0.95f;
            Vector2 top = tree.Pos + new Vector2(0, y - height), left = tree.Pos + new Vector2(-half, y), right = tree.Pos + new Vector2(half, y);
            foreach (var (a, b) in ((Vector2, Vector2)[])[(top, left), (left, right), (right, top)])
            {
                DrawLineEx(a, b, 4.5f, Paint.Outline);
                Paint.Circle(a, 2.2f, Paint.Outline);
            }
            DrawTriangle(top, left, right, Paint.Shade(green, i * 0.1f));

            Vector2 snowLeft = Vector2.Lerp(top, left, 0.55f), snowRight = Vector2.Lerp(top, right, 0.55f);
            DrawTriangle(top, snowLeft, snowRight, Color.White);
            for (int k = 0; k < 3; k++) Paint.Circle(Vector2.Lerp(snowLeft, snowRight, 0.2f + k * 0.3f), s * 0.1f, Color.White);
        }
    }

    static void DrawIceBlock(Tree tree)
    {
        float s = tree.Size;
        var ice = new Color(132, 200, 238, 255);
        Vector2[] corners = [new(-0.75f, 0.6f), new(0.7f, 0.65f), new(0.9f, -0.1f), new(0.25f, -1.05f), new(-0.45f, -0.6f), new(-0.95f, 0)];
        var p = corners.Select(c => tree.Pos + c * s).ToArray();

        for (int i = 0; i < p.Length; i++)
        {
            DrawLineEx(p[i], p[(i + 1) % p.Length], 5, Paint.Outline);
            Paint.Circle(p[i], 2.5f, Paint.Outline);
        }

        // Every side of the crystal has its own shade
        var middle = tree.Pos + new Vector2(0.05f, -0.1f) * s;
        float[] shades = [-0.22f, -0.12f, 0.05f, 0.35f, 0.55f, 0.2f];
        for (int i = 0; i < p.Length; i++) DrawTriangle(middle, p[i], p[(i + 1) % p.Length], Paint.Shade(ice, shades[i]));
        DrawLineEx(Vector2.Lerp(middle, p[4], 0.35f), Vector2.Lerp(middle, p[4], 0.75f), 2.5f, Fade(Color.White, 0.9f));
    }

    static void DrawSnowman(Tree tree)
    {
        float s = tree.Size;
        var snow = new Color(248, 252, 255, 255);
        Vector2 body = tree.Pos + new Vector2(0, s * 0.35f), head = tree.Pos + new Vector2(0, -s * 0.5f);

        foreach (int side in (int[])[-1, 1]) // arms
            Paint.Bar(body + new Vector2(side * s * 0.5f, -s * 0.15f), body + new Vector2(side * s * 1.15f, -s * 0.6f), 2.2f, new Color(112, 78, 56, 255));
        Paint.Ball(body, s * 0.72f, snow);
        Paint.Ball(head, s * 0.52f, snow);

        // Scarf, buttons, eyes, nose and hat
        Paint.Bar(head + new Vector2(-s * 0.4f, s * 0.42f), head + new Vector2(s * 0.4f, s * 0.42f), 4, new Color(222, 54, 60, 255));
        Paint.Bar(head + new Vector2(s * 0.25f, s * 0.45f), head + new Vector2(s * 0.35f, s * 0.95f), 4, new Color(222, 54, 60, 255));
        for (int i = 0; i < 2; i++) Paint.Circle(body + new Vector2(-s * 0.05f, s * (i * 0.28f)), 2, Paint.Outline);
        foreach (int side in (int[])[-1, 1]) Paint.Circle(head + new Vector2(side * s * 0.18f, -s * 0.06f), 1.9f, Paint.Outline);
        Paint.Bar(head + new Vector2(0, s * 0.1f), head + new Vector2(s * 0.42f, s * 0.16f), 2.6f, new Color(250, 140, 50, 255));
        Paint.Bar(head + new Vector2(-s * 0.5f, -s * 0.42f), head + new Vector2(s * 0.5f, -s * 0.42f), 3, new Color(60, 58, 78, 255));
        Paint.Bar(head + new Vector2(0, -s * 0.45f), head + new Vector2(0, -s * 0.85f), s * 0.5f, new Color(60, 58, 78, 255));
    }

    static void DrawFallingSnow()
    {
        float time = (float)GetTime();
        for (int i = 0; i < 110; i++)
        {
            float size = 1.4f + i % 4 * 0.6f, speed = 22 + i % 4 * 12;
            float x = (i * 137.5f + time * 9 + MathF.Sin(time * 0.9f + i) * 14) % (Settings.Width + 20);
            float y = (i * 71.3f + time * speed) % Settings.PanelY;
            Paint.Circle(new Vector2(x, y) + new Vector2(0.8f, 1), size, Fade(new Color(120, 160, 200, 255), 0.4f));
            Paint.Circle(new Vector2(x, y), size, Color.White);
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
            case 2 when Theme == Theme.Thailand: // frangipani flowers
                for (int i = 0; i < 5; i++)
                {
                    float angle = i * MathF.Tau / 5 + d.Size;
                    Paint.Circle(d.Pos + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 3, 2.3f, new Color(255, 246, 232, 255));
                }
                Paint.Circle(d.Pos, 1.8f, new Color(255, 200, 70, 255));
                break;
            case 0 when Theme == Theme.Snow: // snowdrift
                DrawRing(d.Pos + new Vector2(0, 3), d.Size * 4.5f - 4, d.Size * 4.5f, 205, 335, 24, Paint.Shade(ground, -0.07f));
                DrawRing(d.Pos, d.Size * 4.5f - 4, d.Size * 4.5f, 200, 340, 24, Color.White);
                break;
            case 1 when Theme == Theme.Snow: // small waves in the snow
                DrawLineEx(d.Pos, d.Pos + new Vector2(d.Size * 2.6f, 0), 2.4f, Paint.Shade(ground, -0.08f));
                DrawLineEx(d.Pos + new Vector2(5, 5), d.Pos + new Vector2(5 + d.Size * 1.6f, 5), 2.4f, Paint.Shade(ground, -0.05f));
                break;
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
            if (Igloos.Any(g => IsOnIgloo(g, pos)) || Ice.Any(p => Vector2.Distance(p.Center, pos) < p.Radius + (kind == 0 ? 40 : 14))) continue;
            if (Theme == Theme.Snow && kind == 0 && distance < 60) continue;
            if (Temples.Any(t => IsOnTemple(t, pos))) continue;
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
