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

    public void Draw()
    {
        if (!IsFlying) return;
        Paint.Circle(pos + new Vector2(14, 22), 13, Fade(Color.Black, 0.2f));
        DrawAt(pos, heading, wingSpan: 1 + MathF.Sin(time * 14) * 0.18f);
    }

    public static void DrawAt(Vector2 pos, Vector2 aim, float wingSpan)
    {
        var side = new Vector2(-aim.Y, aim.X);
        var brown = new Color(112, 74, 52, 255);
        var white = new Color(250, 248, 240, 255);
        var yellow = new Color(255, 190, 50, 255);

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
            }

        // Body, white head and hooked beak
        Paint.Ball(pos - aim * 2, 9, brown);
        Paint.Bar(pos + aim * 13, pos + aim * 18, 4, yellow);
        Paint.Ball(pos + aim * 9, 7.5f, white);
        foreach (int s in (int[])[-1, 1])
        {
            Paint.Circle(pos + aim * 11 + side * s * 3.6f, 1.9f, Paint.Outline);
            DrawLineEx(pos + aim * 8.5f + side * s * 5.5f, pos + aim * 13 + side * s * 2, 1.4f, Paint.Outline); // strict eyebrow
        }
    }
}
