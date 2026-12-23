/// <summary>A short burst that is shown when an enemy dies.</summary>
class Effect(Vector2 pos, Color color)
{
    const float Duration = 0.35f;

    float age;

    public bool IsDone => age >= Duration;

    public void Update(float dt) => age += dt;

    public void Draw()
    {
        float t = Math.Min(1, age / Duration);
        DrawRing(pos, 10 + 18 * t, 14 + 18 * t, 0, 360, 48, Fade(Color.White, 0.7f * (1 - t)));

        for (int i = 0; i < 8; i++)
        {
            float angle = i * MathF.Tau / 8;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            Paint.Circle(pos + direction * (8 + 26 * t), 5 * (1 - t), color);
        }
    }
}
