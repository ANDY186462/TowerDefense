/// <summary>A flying eagle. The tower decides what it hunts and what happens when it hits.</summary>
class Bird(Vector2 nest)
{
    const float HitDistance = 20;

    Vector2 pos = nest;
    Vector2 heading = new(0, -1);
    float time;         // for the wing beats
    float sinceAttack = 100;

    public bool IsFlying { get; private set; }

    public void Update(float dt, Enemy? target, float speed, float rest, Action<Enemy> onHit)
    {
        time += dt;
        sinceAttack += dt;

        if (target != null) IsFlying = true;
        if (!IsFlying) return;

        // After an attack it flies straight on for a moment before it turns around
        if (sinceAttack >= rest) SteerTowards(target?.Pos ?? nest, dt);
        pos += heading * speed * dt;

        if (target == null)
        {
            if (Vector2.Distance(pos, nest) < HitDistance) Land();
        }
        else if (sinceAttack >= rest && Vector2.Distance(pos, target.Pos) < HitDistance)
        {
            onHit(target);
            sinceAttack = 0;
        }
    }

    // It turns more sharply the longer it has been hunting, so it never circles around a target forever
    void SteerTowards(Vector2 goal, float dt)
    {
        if (Vector2.Distance(goal, pos) < 1) return;

        float turnSpeed = 5 + 8 * Math.Min(sinceAttack, 3);
        var wanted = Vector2.Normalize(goal - pos);
        float difference = MathF.Atan2(heading.X * wanted.Y - heading.Y * wanted.X, Vector2.Dot(heading, wanted));
        float turn = Math.Clamp(difference, -turnSpeed * dt, turnSpeed * dt);
        heading = Vector2.Normalize(Vector2.Transform(heading, Matrix3x2.CreateRotation(turn)));
    }

    void Land()
    {
        IsFlying = false;
        pos = nest;
        heading = new Vector2(0, -1);
        sinceAttack = 100;
    }

    /// <summary>first and second are the upgrade levels, which decide how it looks.</summary>
    public void Draw(int first, int second)
    {
        if (!IsFlying) return;
        Paint.Circle(pos + new Vector2(14, 22), 13, Fade(Color.Black, 0.2f));
        DrawAt(pos, heading, wingSpan: 1 + MathF.Sin(time * 14) * 0.18f, first, second);
    }

    public static void DrawAt(Vector2 pos, Vector2 aim, float wingSpan, int first, int second)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var brown = new Color(112, 74, 52, 255);
        var white = new Color(250, 248, 240, 255);
        var yellow = new Color(255, 190, 50, 255);

        if (first == 4) Outfit.Glow(pos, 38, Outfit.Gold);
        if (second >= 3 && wingSpan > 0.6f)
            for (int i = -2; i <= 2; i++) // wind behind it
                DrawLineEx(pos - aim * 20 + side * i * 9, pos - aim * (32 - Math.Abs(i) * 3) + side * i * 9, 2, Fade(Color.White, 0.55f));

        // The wings get longer with the second path and golden at the top of the first
        if (second >= 1 && wingSpan > 0.6f) wingSpan *= 1.15f;
        var tipColor = first == 4 ? Outfit.Gold : second >= 2 ? new Color(90, 190, 245, 255) : first >= 2 ? Outfit.Steel : brown;

        // White tail feathers
        for (int i = -1; i <= 1; i++)
            Paint.Bar(pos - aim * 8, pos - aim * 17 + side * i * 5, 4, white);

        // Wings: five feathers on each side, the front ones are the longest
        foreach (int s in (int[])[-1, 1])
            for (int i = 4; i >= 0; i--)
            {
                var shoulder = pos + aim * (4 - i * 1.6f) + side * s * 5;
                var tip = shoulder + (side * s * (25 - i * 3) - aim * (3 + i * 3.2f)) * wingSpan;
                Paint.Bar(shoulder, tip, 5, i % 2 == 0 ? brown : Paint.Shade(brown, 0.15f));
                if (tipColor.R != brown.R) DrawLineEx(Vector2.Lerp(shoulder, tip, 0.55f), tip, 5, tipColor);
            }

        // Body, white head and hooked beak
        if (first >= 1) // talons
            foreach (int s in (int[])[-1, 1])
                Paint.Bar(pos + aim * 4 + side * s * 6, pos + aim * 13 + side * s * 9, 3, first >= 3 ? Outfit.Steel : yellow);
        Paint.Ball(pos - aim * 2, 9, brown);
        if (second == 4) // pilot scarf
        {
            float wave = MathF.Sin((float)GetTime() * 9) * 3;
            Paint.Bar(pos + aim * 2 - side * 6, pos + aim * 2 + side * 6, 4, Outfit.Red);
            Paint.Bar(pos + aim * 1, pos - aim * 14 + side * (5 + wave), 4, Outfit.Red);
        }
        Paint.Bar(pos + aim * 13, pos + aim * 18, 4, yellow);
        Paint.Ball(pos + aim * 9, 7.5f, white);
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Circle(pos + aim * 11 + side * s * 3.6f, 1.9f, Paint.Outline);
            DrawLineEx(pos + aim * 8.5f + side * s * 5.5f, pos + aim * 13 + side * s * 2, 1.4f, Paint.Outline); // strict eyebrow
        }

        if (first == 3) Outfit.Helmet(pos + aim * 6.5f, aim, 6, Outfit.Steel, Outfit.Red);
        if (second == 4)
        {
            Paint.Ball(pos + aim * 6, 6, new Color(134, 84, 50, 255));
            Outfit.Glasses(pos + aim * 11, aim, 3.6f, 2.8f, Outfit.Gold, new Color(150, 225, 255, 255));
        }
        if (first == 4) Outfit.Crown(pos + aim * 5, 3.8f, Outfit.Gold, Outfit.Red);
    }
}
