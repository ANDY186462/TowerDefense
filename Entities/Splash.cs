/// <summary>A ring that shows how far an area attack reached. It does no damage itself.</summary>
class Splash(Vector2 pos, float radius, Color color) : Projectile
{
    const float Duration = 0.3f;

    float age;

    public override void Update(float dt, List<Enemy> enemies)
    {
        age += dt;
        IsDone = age >= Duration;
    }

    public override void Draw()
    {
        float t = Math.Min(1, age / Duration), r = radius * (0.4f + 0.6f * t);
        Paint.Circle(pos, r, Fade(color, 0.35f * (1 - t)));
        DrawRing(pos, r - 3, r, 0, 360, 64, Fade(color, 0.9f * (1 - t)));
    }
}
