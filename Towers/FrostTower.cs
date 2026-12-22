using System.Numerics;
using Raylib_cs;

class FrostTower(Vector2 pos) : Tower(pos)
{
    public override string Name => "Frost";
    public override int Cost => 150;
    public override float Range => 120;
    public override float Cooldown => 1.0f;
    public override Color Color => Color.White;

    protected override void OnHit(Enemy enemy)
    {
        enemy.TakeDamage(1);
        enemy.Slow(seconds: 2);
    }
}
