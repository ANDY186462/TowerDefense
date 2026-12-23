/// <summary>One way through a map. Most maps have one, but some have several entrances.</summary>
class Route(Vector2[] points)
{
    public Vector2[] Points => points;

    /// <summary>Total length in pixels.</summary>
    public float Length { get; } = Enumerable.Range(1, points.Length - 1).Sum(i => Vector2.Distance(points[i - 1], points[i]));

    /// <summary>The position and direction after walking a given distance.</summary>
    public (Vector2 Pos, Vector2 Direction) PointAt(float distance)
    {
        for (int i = 1; i < points.Length; i++)
        {
            var segment = points[i] - points[i - 1];
            float length = segment.Length();
            if (distance <= length || i == points.Length - 1)
                return (points[i - 1] + segment / length * Math.Min(distance, length), segment / length);
            distance -= length;
        }
        throw new InvalidOperationException("A route needs at least two points");
    }
}
