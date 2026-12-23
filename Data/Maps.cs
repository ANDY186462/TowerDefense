/// <summary>All maps in the game. Add new maps to this list.</summary>
static class Maps
{
    public static readonly Map[] All =
    [
        new("Amazon", new Color(52, 112, 62, 255), Curve(
            new(-30, 105), new(130, 105), new(235, 165), new(200, 265), new(95, 320), new(105, 430),
            new(235, 460), new(345, 390), new(335, 265), new(395, 140), new(520, 90), new(655, 105),
            new(725, 195), new(690, 310), new(590, 400), new(620, 475), new(745, 475), new(850, 405),
            new(860, 290), new(815, 190), new(880, 115), new(990, 110)))
        {
            IsJungle = true,
            PathColor = new Color(188, 150, 104, 255),
            Water = [new(480, 270, 58), new(545, 245, 66), new(600, 275, 40), new(520, 300, 48)],
            Trees =
            [
                new(300, 95, 27), new(60, 215, 26), new(170, 385, 24), new(270, 340, 23), new(415, 370, 25),
                new(500, 450, 27), new(770, 105, 24), new(770, 360, 26), new(925, 215, 26), new(935, 430, 28),
                new(40, 485, 25), new(330, 495, 20), new(145, 190, 20), new(625, 185, 20),
            ],
        },
        new("Desert", new Color(176, 141, 87, 255),
            [new(-30, 420), new(180, 420), new(180, 100), new(420, 100), new(420, 420), new(660, 420), new(660, 100), new(990, 100)]),
        new("Ice", new Color(110, 150, 175, 255),
            [new(-30, 80), new(860, 200), new(100, 330), new(990, 460)]),
    ];

    /// <summary>Makes a soft curve that goes through all the points (a Catmull-Rom spline).</summary>
    static Vector2[] Curve(params Vector2[] points)
    {
        const int Steps = 7;
        var result = new List<Vector2>();
        for (int i = 0; i < points.Length - 1; i++)
        {
            var before = points[Math.Max(0, i - 1)];
            var after = points[Math.Min(points.Length - 1, i + 2)];
            for (int s = 0; s < Steps; s++)
                result.Add(CurvePoint(before, points[i], points[i + 1], after, s / (float)Steps));
        }
        result.Add(points[^1]);
        return [.. result];
    }

    // The point between b and c. The neighbours a and d decide how the curve bends
    static Vector2 CurvePoint(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t) =>
        0.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
}
