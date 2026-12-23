/// <summary>All maps in the game. Add new maps to this list.</summary>
static class Maps
{
    // The two paths through the market meet in the square and share the rest of the way
    static readonly Vector2[] marketEnd =
        [new(480, 252), new(478, 325), new(484, 400), new(535, 466), new(660, 478), new(810, 470), new(990, 476)];

    public static readonly Map[] All =
    [
        new("Amazon", new Color(52, 112, 62, 255), Curve(
            new(-30, 105), new(130, 105), new(235, 165), new(200, 265), new(95, 320), new(105, 430),
            new(235, 460), new(345, 390), new(335, 265), new(395, 140), new(520, 90), new(655, 105),
            new(725, 195), new(690, 310), new(590, 400), new(620, 475), new(745, 475), new(850, 405),
            new(860, 290), new(815, 190), new(880, 115), new(990, 110)))
        {
            Theme = Theme.Jungle,
            PathColor = new Color(188, 150, 104, 255),
            Water = [new(480, 270, 58), new(545, 245, 66), new(600, 275, 40), new(520, 300, 48)],
            Trees =
            [
                new(300, 95, 27), new(60, 215, 26), new(170, 385, 24, TreeKind.Palm), new(270, 340, 23), new(415, 370, 25),
                new(500, 450, 27, TreeKind.Palm), new(770, 105, 24), new(770, 360, 26), new(925, 215, 26, TreeKind.Palm), new(935, 430, 28),
                new(40, 485, 25), new(330, 495, 20, TreeKind.Palm), new(145, 190, 20), new(625, 185, 20),
            ],
        },
        new("Sahara", new Color(228, 190, 122, 255), Curve(
            new(-30, 95), new(140, 95), new(320, 88), new(490, 102), new(620, 112), new(668, 195),
            new(590, 268), new(450, 275), new(290, 212), new(140, 222), new(72, 315), new(140, 415),
            new(300, 400), new(450, 425), new(610, 440), new(715, 415), new(765, 315), new(845, 268),
            new(885, 345), new(910, 425), new(990, 455)))
        {
            Theme = Theme.Desert,
            PathColor = new Color(186, 136, 86, 255),
            ShoreColor = new Color(122, 160, 78, 255), // it is green along the Nile
            Water = River(44, new(455, -40), new(480, 60), new(515, 170), new(548, 270), new(525, 380), new(470, 470), new(450, 560)),
            Pyramids = [new(912, 160, 120, 84), new(790, 172, 190, 150)],
            Trees =
            [
                new(405, 165, 22, TreeKind.Palm), new(425, 345, 22, TreeKind.Palm), new(608, 345, 23, TreeKind.Palm),
                new(385, 480, 21, TreeKind.Palm), new(555, 40, 20, TreeKind.Palm),
                new(215, 155, 20, TreeKind.Cactus), new(215, 315, 23, TreeKind.Cactus), new(690, 290, 19, TreeKind.Cactus),
                new(812, 370, 20, TreeKind.Cactus), new(45, 175, 20, TreeKind.Cactus), new(640, 495, 19, TreeKind.Cactus),
                new(310, 305, 24, TreeKind.Rock), new(50, 480, 26, TreeKind.Rock), new(790, 485, 25, TreeKind.Rock),
                new(925, 235, 20, TreeKind.Rock),
            ],
        },
        new("Antarctica", new Color(226, 236, 246, 255), Curve(
            new(-30, 105), new(110, 110), new(240, 165), new(375, 245), new(515, 325), new(655, 360),
            new(765, 305), new(775, 200), new(675, 135), new(550, 165), new(445, 260), new(335, 345),
            new(195, 375), new(95, 420), new(175, 482), new(380, 470), new(620, 478), new(830, 455), new(990, 405)))
        {
            Theme = Theme.Snow,
            PathColor = new Color(170, 188, 210, 255),
            ShoreColor = Color.White,
            Ice =
            [
                new(430, 280, 118), new(540, 240, 125), new(640, 245, 125), new(720, 250, 92),
                new(335, 285, 58), new(560, 320, 95), new(470, 200, 95), new(450, 350, 72), new(660, 330, 76),
            ],
            Water = // fishing holes
            [
                new(600, 262, 29), new(690, 245, 29), new(455, 160, 27), new(312, 283, 24), new(448, 380, 27), new(560, 400, 25),
            ],
            Igloos = [new(885, 150, 62)],
            Trees =
            [
                new(60, 215, 25, TreeKind.SnowPine), new(115, 300, 27, TreeKind.SnowPine), new(215, 285, 24, TreeKind.SnowPine),
                new(265, 75, 24, TreeKind.SnowPine), new(745, 60, 23, TreeKind.SnowPine), new(870, 265, 26, TreeKind.SnowPine),
                new(925, 330, 24, TreeKind.SnowPine), new(740, 412, 19, TreeKind.SnowPine), new(35, 485, 24, TreeKind.SnowPine),
                new(525, 245, 18, TreeKind.IceBlock), new(620, 90, 20, TreeKind.IceBlock), new(385, 120, 21, TreeKind.IceBlock),
                new(840, 375, 21, TreeKind.Snowman), new(155, 200, 20, TreeKind.Snowman),
            ],
        },
        new("Khao San Road", new Color(134, 196, 112, 255), Curve(
            [new(-30, 95), new(130, 90), new(285, 98), new(330, 158), new(255, 206), new(120, 208), new(75, 258), new(140, 304),
             new(300, 298), new(400, 262), .. marketEnd]))
        {
            SecondPath = Curve(
                [new(990, 105), new(830, 92), new(670, 92), new(618, 150), new(695, 202), new(835, 204), new(888, 256), new(820, 306),
                 new(660, 300), new(560, 265), .. marketEnd]),
            Theme = Theme.Thailand,
            GravelLength = 790,
            FoodSpeed = 0.72f, // the paths are short, and the market is crowded
            PathColor = new Color(136, 134, 146, 255),
            ShoreColor = new Color(244, 222, 170, 255), // white sand along the water
            Water = River(36, new(-60, 392), new(130, 396), new(320, 384), new(500, 396), new(690, 384), new(860, 392), new(1020, 384)),
            Boats = [new(205, 392), new(705, 387), new(930, 390)],
            Temples = [new(472, 196, 150)],
            Lanterns =
            [
                new(new(170, 152), new(265, 152)), new(new(775, 150), new(870, 150)),
                new(new(560, 345), new(700, 345)), new(new(260, 345), new(400, 345)),
            ],
            Trees =
            [
                // Along the top
                new(362, 40, 16, TreeKind.Stall), new(600, 46, 17, TreeKind.CoconutPalm), new(690, 36, 16, TreeKind.Stall),
                new(785, 40, 15, TreeKind.NeonSign),
                // Left side
                new(48, 156, 19, TreeKind.Stall), new(228, 152, 16, TreeKind.Moped), new(205, 256, 17, TreeKind.Chedi),
                new(32, 312, 19, TreeKind.CoconutPalm),
                // Around the temple
                new(382, 196, 18, TreeKind.TukTuk), new(574, 204, 15, TreeKind.Moped), new(400, 335, 11, TreeKind.Barrels),
                // Right side
                new(740, 150, 17, TreeKind.Stall), new(790, 254, 18, TreeKind.CoconutPalm), new(930, 175, 20, TreeKind.Chedi),
                new(690, 252, 15, TreeKind.NeonSign), new(925, 325, 20, TreeKind.TukTuk),
                // Along the bottom
                new(50, 484, 19, TreeKind.CoconutPalm), new(180, 480, 21, TreeKind.Stall), new(438, 482, 18, TreeKind.Moped),
            ],
        },
    ];

    /// <summary>A river is a row of round ponds that follow a curve.</summary>
    static Pond[] River(float radius, params Vector2[] points) =>
        Curve(points).Select(p => new Pond(p.X, p.Y, radius)).ToArray();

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
