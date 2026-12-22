using System.Numerics;
using Raylib_cs;

/// <summary>Follows its target and calls onHit when it arrives.</summary>
class Shot(Vector2 pos, Enemy target, Color color, Action<Enemy> onHit)
{
    const float Speed = 500;

    Vector2 pos = pos;

    public bool IsDone { get; private set; }

    public void Update(float dt)
    {
        if (!target.IsActive)
        {
            IsDone = true;
            return;
        }

        var toTarget = target.Pos - pos;
        float distance = toTarget.Length(), step = Speed * dt;

        if (distance > step)
        {
            pos += toTarget / distance * step;
            return;
        }

        onHit(target);
        IsDone = true;
    }

    public void Draw() => Raylib.DrawCircleV(pos, 5, color);
}
