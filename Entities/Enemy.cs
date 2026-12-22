using System.Numerics;
using Raylib_cs;

class Enemy(Vector2 pos, int health, float speed)
{
    int health = health;
    readonly int maxHealth = health;
    int nextPoint = 1;
    float slowTimer;

    public Vector2 Pos { get; private set; } = pos;
    public float Travelled { get; private set; }
    public int Reward => 10;
    public bool Escaped { get; private set; }
    public bool IsDead => health <= 0;
    public bool IsActive => !IsDead && !Escaped;

    public void Update(float dt, Map map)
    {
        slowTimer -= dt;
        float step = speed * dt * (slowTimer > 0 ? 0.5f : 1f);
        Travelled += step;

        while (step > 0 && nextPoint < map.Path.Length)
        {
            var toTarget = map.Path[nextPoint] - Pos;
            float distance = toTarget.Length();

            if (distance <= step)
            {
                Pos = map.Path[nextPoint++];
                step -= distance;
            }
            else
            {
                Pos += toTarget / distance * step;
                step = 0;
            }
        }

        if (nextPoint >= map.Path.Length) Escaped = true;
    }

    public void TakeDamage(int damage) => health -= damage;

    /// <summary>Halves the speed for a number of seconds.</summary>
    public void Slow(float seconds) => slowTimer = Math.Max(slowTimer, seconds);

    public void Draw()
    {
        Raylib.DrawCircleV(Pos, 14, slowTimer > 0 ? Color.Blue : Color.Purple);
        Raylib.DrawCircleV(Pos + new Vector2(-5, -3), 3, Color.White);
        Raylib.DrawCircleV(Pos + new Vector2(5, -3), 3, Color.White);

        int x = (int)Pos.X - 15, y = (int)Pos.Y - 24;
        Raylib.DrawRectangle(x, y, 30, 5, Color.Maroon);
        Raylib.DrawRectangle(x, y, 30 * Math.Max(0, health) / maxHealth, 5, Color.Lime);
    }
}
