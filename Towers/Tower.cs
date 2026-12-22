using System.Numerics;
using Raylib_cs;

/// <summary>Shared behaviour for all towers. Each tower type fills in its own stats and effect.</summary>
abstract class Tower(Vector2 pos)
{
    float timer;

    public Vector2 Pos { get; } = pos;

    public abstract string Name { get; }
    public abstract int Cost { get; }
    public abstract float Range { get; }    // pixels
    public abstract float Cooldown { get; } // seconds between shots
    public abstract Color Color { get; }

    /// <summary>What happens when a shot from this tower hits an enemy.</summary>
    protected abstract void OnHit(Enemy enemy);

    public void Update(float dt, List<Enemy> enemies, List<Shot> shots)
    {
        timer -= dt;
        if (timer > 0) return;

        var target = FindTarget(enemies);
        if (target == null) return;

        shots.Add(new Shot(Pos, target, Color, OnHit));
        timer = Cooldown;
    }

    // Picks the enemy in range that has come the furthest
    Enemy? FindTarget(List<Enemy> enemies) => enemies
        .Where(e => e.IsActive && Vector2.Distance(e.Pos, Pos) <= Range)
        .MaxBy(e => e.Travelled);

    public void Draw()
    {
        Raylib.DrawCircleV(Pos, Settings.TowerRadius, Color.DarkGray);
        Raylib.DrawCircleV(Pos, Settings.TowerRadius - 4, Color);
    }
}
