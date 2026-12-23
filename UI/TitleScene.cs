/// <summary>The moving picture in the lobby: the animals fight a giant Easter egg.</summary>
static class TitleScene
{
    static readonly Vector2 eggCenter = new(700, 285);
    static readonly Vector2 elephantPos = new(468, 462), squirrelPos = new(655, 512), kangarooPos = new(885, 478);

    // Two long, straight roads. Nobody sees them, but they make the food walk to the left or to the right
    static readonly Map leftward = new("", Color.White, [new(1_000_000, 0), new(0, 0)]);
    static readonly Map rightward = new("", Color.White, [new(0, 0), new(1_000_000, 0)]);

    static readonly Enemy egg = new EasterEgg(leftward, 1);
    static readonly (Enemy Food, Vector2 Pos, float Scale)[] crowd =
    [
        (new Burger(rightward, 1), new(908, 318), 1.7f),
        (new Tomato(leftward, 1), new(478, 318), 1.7f),
        (new Corn(leftward, 1), new(548, 238), 1.5f),
        (new Chili(leftward, 1), new(560, 528), 1.7f),
        (new PizzaSlice(rightward, 1, 0), new(775, 475), 1.7f),
        (new Popcorn(rightward, 1, 0), new(748, 548), 1.7f),
        (new Popcorn(leftward, 1, 20), new(800, 556), 1.5f),
    ];

    static readonly Tower elephant = Dressed(new Elephant(Vector2.Zero), first: 2, second: 0);
    static readonly Tower squirrel = Dressed(new Squirrel(Vector2.Zero), first: 2, second: 3);
    static readonly Tower kangaroo = Dressed(new Kangaroo(Vector2.Zero), first: 1, second: 4);

    static Tower Dressed(Tower tower, int first, int second)
    {
        for (int i = 0; i < first; i++) tower.Upgrade(tower.Paths[0]);
        for (int i = 0; i < second; i++) tower.Upgrade(tower.Paths[1]);
        return tower;
    }

    public static void Draw()
    {
        float time = (float)GetTime(), dt = Math.Min(GetFrameTime(), 0.05f);

        DrawBackground(time);

        foreach (var (food, pos, scale) in crowd.Where(c => c.Pos.Y < 400)) DrawFood(food, pos, scale, dt);
        DrawEgg(time, dt);
        foreach (var (food, pos, scale) in crowd.Where(c => c.Pos.Y >= 400)) DrawFood(food, pos, scale, dt);

        DrawElephant(time);
        DrawSquirrel(time);
        DrawKangaroo(time);
        DrawPow(new Vector2(832, 172), time);

        // Dark on the left side, so the menu is easy to read
        DrawRectangleGradientH(0, 0, 470, Settings.Height, Fade(Paint.Outline, 0.88f), Fade(Paint.Outline, 0));
    }

    static void DrawBackground(float time)
    {
        DrawRectangleGradientV(0, 0, Settings.Width, 400, new Color(255, 150, 96, 255), new Color(255, 220, 140, 255));

        // Rays that turn slowly behind the egg
        for (int i = 0; i < 14; i++)
        {
            float angle = i * MathF.Tau / 14 + time * 0.06f, half = MathF.Tau / 56;
            Vector2 Far(float a) => eggCenter + new Vector2(MathF.Cos(a), MathF.Sin(a)) * 900;
            DrawTriangle(eggCenter, Far(angle + half), Far(angle - half), Fade(new Color(255, 244, 190, 255), 0.4f));
        }

        // Hills and the battlefield
        var grass = new Color(116, 184, 96, 255);
        DrawRectangle(0, 400, Settings.Width, 200, Paint.Shade(grass, -0.24f));
        Paint.Circle(new Vector2(330, 620), 270, Paint.Shade(grass, -0.24f));
        Paint.Circle(new Vector2(960, 640), 300, Paint.Shade(grass, -0.24f));
        Paint.Circle(new Vector2(640, 1390), 1010, grass);
        DrawRing(new Vector2(640, 1390), 1002, 1010, 180, 360, 128, Paint.Shade(grass, 0.25f));

        var random = new Random(5);
        for (int i = 0; i < 60; i++)
        {
            var pos = new Vector2(random.Next(340, Settings.Width), random.Next(425, Settings.Height));
            for (int k = -1; k <= 1; k++)
                DrawLineEx(pos, pos + new Vector2(k * 4, k == 0 ? -10 : -7), 2.4f, Paint.Shade(grass, -0.2f));
        }
    }

    // The food is moved to the origin and scaled, because it is normally drawn where it stands on a map
    static void DrawFood(Enemy food, Vector2 pos, float scale, float dt)
    {
        food.Update(dt);
        Rlgl.PushMatrix();
        Rlgl.Translatef(pos.X, pos.Y, 0);
        Rlgl.Scalef(scale, scale, 1);
        Rlgl.Translatef(-food.Pos.X, -food.Pos.Y, 0);
        food.Draw();
        Rlgl.PopMatrix();
    }

    static void DrawEgg(float time, float dt)
    {
        const float Scale = 3.5f;
        var shake = new Vector2(MathF.Sin(time * 31), MathF.Cos(time * 27)) * 2.2f;
        var center = eggCenter + shake;
        Vector2 At(float x, float y) => center + new Vector2(x, y) * Scale;

        Paint.Circle(eggCenter + new Vector2(14, 158), 95, Fade(Color.Black, 0.18f));

        // Arms with big gloves that box in turn
        foreach (int side in (int[])[-1, 1])
        {
            float punch = MathF.Max(0, MathF.Sin(time * 4 + (side > 0 ? MathF.PI : 0)));
            Vector2 shoulder = At(side * 28, 4), fist = At(side * (45 + punch * 9), -4 - punch * 7);
            Paint.Bar(shoulder, fist, 11, new Color(110, 205, 235, 255));
            Paint.Ball(fist, 25, new Color(226, 62, 66, 255));
            Paint.Ball(fist + new Vector2(-side * 10, 15), 10, new Color(226, 62, 66, 255));
        }

        DrawFood(egg, center, Scale, dt);

        // Angry eyebrows, an open mouth and cracks
        Paint.Bar(At(-22, -26), At(-5, -19), 9, Paint.Outline);
        Paint.Bar(At(24, -26), At(7, -19), 9, Paint.Outline);
        DrawCircleSector(At(-1, 23), 27, 180, 360, 40, Paint.Outline);
        DrawCircleSector(At(-1, 22.5f), 15, 180, 360, 40, new Color(214, 70, 84, 255));
        foreach (float x in (float[])[-4.5f, -1, 2.5f])
            DrawTriangle(At(x - 1.6f, 23), At(x + 1.6f, 23), At(x, 20.4f), Color.White);

        Vector2[] crack = [At(29, -12), At(22, -8), At(25, -2), At(17, 3), At(20, 9)];
        for (int i = 1; i < crack.Length; i++) DrawLineEx(crack[i - 1], crack[i], 4, Paint.Outline);
    }

    // A jet of water that hits the egg and splashes
    static void DrawElephant(float time)
    {
        const float Scale = 2.7f;
        var hit = new Vector2(598, 338);
        var aim = Vector2.Normalize(hit - elephantPos);
        var start = elephantPos + aim * 25 * Scale;
        var water = new Color(84, 178, 246, 255);

        for (int pass = 0; pass < 3; pass++)
            for (float t = 0; t <= 1; t += 0.02f)
            {
                var side = new Vector2(-aim.Y, aim.X) * MathF.Sin(t * 14 - time * 16) * 3 * t;
                var pos = Vector2.Lerp(start, hit, t) + side;
                float radius = 9 + t * 5;
                if (pass == 0) Paint.Circle(pos, radius + 3, Paint.Outline);
                else if (pass == 1) Paint.Circle(pos, radius, water);
                else Paint.Circle(pos + new Vector2(-2, -3), radius * 0.4f, new Color(196, 232, 255, 255));
            }

        for (int i = 0; i < 14; i++)
        {
            float t = (time * 1.7f + i / 14f) % 1, angle = MathF.PI * (0.55f + i * 0.53f % 1 * 1.1f);
            var drop = hit + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * t * 62 + new Vector2(0, t * t * 34);
            Paint.Ball(drop, 7.5f * (1 - t) + 1, water);
        }
        elephant.DrawPortrait(elephantPos, Scale, aim, withBase: false);
    }

    // Acorns fly in high arcs from the squirrel to the egg
    static void DrawSquirrel(float time)
    {
        var hit = new Vector2(700, 392);
        squirrel.DrawPortrait(squirrelPos, 2.3f, Vector2.Normalize(hit - squirrelPos), withBase: false);

        for (int i = 0; i < 4; i++)
        {
            float t = (time * 1.1f + i / 4f) % 1, bend = i % 2 == 0 ? 46 : -46;
            var pos = Vector2.Lerp(squirrelPos + new Vector2(0, -34), hit, t) + new Vector2(MathF.Sin(t * MathF.PI) * bend, 0);
            var nut = new Color(186, 118, 60, 255);
            Paint.Ball(pos, 10, nut);
            Paint.Circle(pos + new Vector2(0, -4.5f), 6.4f, Paint.Shade(nut, -0.45f));
        }
    }

    // It hops while the boomerang flies in a big loop past the egg
    static void DrawKangaroo(float time)
    {
        float hop = MathF.Abs(MathF.Sin(time * 3.4f)) * 20;
        Paint.Circle(kangarooPos + new Vector2(4, 22), 34 - hop * 0.4f, Fade(Color.Black, 0.2f));
        kangaroo.DrawPortrait(kangarooPos - new Vector2(0, hop), 2.5f, Vector2.Normalize(new Vector2(-0.7f, -0.6f)), withBase: false);

        Vector2 Loop(float angle) => new Vector2(838, 392) + new Vector2(MathF.Cos(angle) * 66, MathF.Sin(angle) * 58);
        float turn = time * 3;
        for (int i = 7; i > 0; i--) Paint.Circle(Loop(turn - i * 0.11f), 11 - i, Fade(Color.White, 0.42f - i * 0.05f));
        Boomerang.DrawAt(Loop(turn), time * 15, 2.5f, new Color(240, 100, 60, 255));
    }

    static void DrawPow(Vector2 pos, float time)
    {
        float size = 1 + 0.08f * MathF.Sin(time * 8);
        foreach (var (extra, color) in ((float, Color)[])[(5, Paint.Outline), (0, new Color(255, 214, 66, 255)), (-9, Color.White)])
            for (int i = 0; i < 11; i++)
            {
                float angle = i * MathF.Tau / 11, half = MathF.Tau / 22;
                Vector2 Point(float a, float r) => pos + new Vector2(MathF.Cos(a), MathF.Sin(a)) * (r + extra) * size;
                DrawTriangle(pos, Point(angle + half, 34), Point(angle, 54), color);
                DrawTriangle(pos, Point(angle, 54), Point(angle - half, 34), color);
            }
        Text.DrawCentered("POW!", pos.X, pos.Y - 15, 30, new Color(226, 62, 66, 255));
    }
}
