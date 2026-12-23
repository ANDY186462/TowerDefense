/// <summary>Anything a tower sends out: quills, snowballs, boomerangs and so on.</summary>
abstract class Projectile
{
    public bool IsDone { get; protected set; }

    public abstract void Update(float dt, List<Enemy> enemies);
    public abstract void Draw();
}
