/// <summary>A ring of water that grows and hits every enemy once when it reaches them.</summary>
class Wave(Vector2 center, float reach, Color color, Action<Enemy> onHit) : Projectile
{
    const float Speed = 260;

    readonly HashSet<Enemy> alreadyHit = [];
    float radius = 12;

    public override void Update(float dt, List<Enemy> enemies)
    {
        radius += Speed * dt;
        if (radius >= reach) IsDone = true;

        foreach (var enemy in enemies)
            if (enemy.IsActive && Vector2.Distance(enemy.Pos, center) <= Math.Min(radius, reach) && alreadyHit.Add(enemy))
                onHit(enemy);
    }

    public override void Draw()
    {
        float strength = 1 - radius / reach * 0.7f;
        for (int i = 0; i < 3; i++)
        {
            float r = Math.Max(1, radius - i * 11);
            DrawRing(center, Math.Max(0, r - 5 + i), r, 0, 360, 72, Fade(i == 0 ? Color.White : color, strength * (0.75f - i * 0.2f)));
        }
    }
}
