/// <summary>Follows its target and calls onHit when it arrives. The tower decides how it looks.</summary>
class Shot(Vector2 pos, Enemy target, float speed, Action<Vector2, Vector2> draw, Action<Enemy> onHit) : Projectile
{
    Vector2 pos = pos;
    Vector2 direction = new(1, 0);

    public override void Update(float dt, List<Enemy> enemies)
    {
        if (!target.IsActive)
        {
            IsDone = true;
            return;
        }

        var toTarget = target.Pos - pos;
        float distance = toTarget.Length(), step = speed * dt;

        if (distance > step)
        {
            direction = toTarget / distance;
            pos += direction * step;
            return;
        }

        onHit(target);
        IsDone = true;
    }

    public override void Draw() => draw(pos, direction);
}
