using System.Numerics;
using Raylib_cs;

class Archer(Vector2 pos) : Tower(pos)
{
    public override string Name => "Archer";
    public override int Cost => 100;
    public override float Range => 130;
    public override float Cooldown => 0.6f;
    public override Color Color => Color.SkyBlue;

    protected override void OnHit(Enemy enemy) => enemy.TakeDamage(1);
}
