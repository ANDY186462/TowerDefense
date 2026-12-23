/// <summary>Flies out and back again, and can hit each enemy once in each direction.</summary>
class Boomerang(Vector2 start, Vector2 direction, float reach, float size, int maxHits, Action<Enemy> onHit) : Projectile
{
    public const float Speed = 380;

    readonly HashSet<Enemy> alreadyHit = [];
    float travelled;
    bool returning;

    // Curves a little to the side, so it does not take the same way back
    Vector2 Pos
    {
        get
        {
            float outward = returning ? 2 * reach - travelled : travelled;
            var side = new Vector2(-direction.Y, direction.X) * (returning ? -1 : 1);
            return start + direction * outward + side * MathF.Sin(outward / reach * MathF.PI) * 16;
        }
    }

    public override void Update(float dt, List<Enemy> enemies)
    {
        travelled += Speed * dt;

        if (!returning && travelled >= reach)
        {
            returning = true;
            alreadyHit.Clear();
        }
        if (travelled >= 2 * reach)
        {
            IsDone = true;
            return;
        }

        foreach (var enemy in enemies)
            if (alreadyHit.Count < maxHits && enemy.IsActive && Vector2.Distance(enemy.Pos, Pos) < 11 * size + enemy.Radius && alreadyHit.Add(enemy))
                onHit(enemy);
    }

    public override void Draw() => DrawAt(Pos, travelled * 0.06f, size);

    public static void DrawAt(Vector2 pos, float angle, float size = 1)
    {
        var wood = new Color(236, 170, 70, 255);
        Vector2 Arm(float a) => pos + new Vector2(MathF.Cos(a), MathF.Sin(a)) * 10 * size;
        Paint.Bar(pos, Arm(angle - 0.85f), 4 * size, wood);
        Paint.Bar(pos, Arm(angle + 0.85f), 4 * size, wood);
        Paint.Circle(pos, 2.4f * size, wood);
    }
}
