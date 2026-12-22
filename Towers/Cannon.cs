using System.Numerics;
using Raylib_cs;

class Cannon(Vector2 pos) : Tower(pos)
{
    public override string Name => "Cannon";
    public override int Cost => 220;
    public override float Range => 170;
    public override float Cooldown => 1.5f;
    public override Color Color => Color.Orange;

    protected override void OnHit(Enemy enemy) => enemy.TakeDamage(4);
}
