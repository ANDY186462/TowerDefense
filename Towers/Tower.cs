/// <summary>
/// Shared behaviour for all towers: aiming, shooting, upgrades and counting kills.
/// Each tower sets its own numbers and upgrades in its constructor.
/// </summary>
abstract class Tower(Vector2 pos)
{
    float timer;
    Vector2 aim = new(0, -1);
    readonly List<Projectile> effects = []; // shown from the next frame
    List<Enemy> allEnemies = [];

    public Vector2 Pos { get; } = pos;

    public abstract string Name { get; }
    public abstract int Cost { get; }
    public abstract Color Color { get; }

    // These can be changed by upgrades
    public float Range { get; protected set; } = 130;      // pixels
    protected float Cooldown { get; set; } = 1;            // seconds between shots
    protected int Targets { get; set; } = 1;               // enemies attacked at the same time

    /// <summary>Water animals can only be placed in water, and all others only on land.</summary>
    public virtual bool LivesInWater => false;
    /// <summary>Most animals cannot hit food that is behind a tree.</summary>
    public virtual bool SeesPastTrees => false;
    /// <summary>The map it stands on. Set when it is placed.</summary>
    public Map? Map { get; set; }

    public UpgradePath[] Paths { get; protected init; } = [];
    public int Kills { get; private set; }

    /// <summary>Damage per hit, as it is shown in the panel.</summary>
    public abstract string DamageText { get; }

    /// <summary>Always uses a point as the decimal sign, like the rest of the game's text.</summary>
    protected static string Number(float value) =>
        value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    // ---------- Upgrading and selling ----------

    int spentOnUpgrades;

    /// <summary>80% of everything that was paid, including upgrades.</summary>
    public int SellPrice => (int)((Cost + spentOnUpgrades) * 0.8f);

    /// <summary>Only one of the two paths can go past level 2.</summary>
    public bool IsLocked(UpgradePath path) =>
        path.Level >= 2 && Paths.Any(other => other != path && other.Level > 2);

    public bool CanUpgrade(UpgradePath path, int money) =>
        path.Next != null && !IsLocked(path) && money >= path.Next.Cost;

    public void Upgrade(UpgradePath path)
    {
        spentOnUpgrades += path.Next?.Cost ?? 0;
        path.BuyNext();
    }

    // ---------- Fighting ----------

    protected virtual Sfx AttackSound => Sfx.Throw;

    /// <summary>What happens when a shot from this tower hits an enemy.</summary>
    protected abstract void OnHit(Enemy enemy);

    /// <summary>Damages an enemy and counts the kill if it dies.</summary>
    protected void Damage(Enemy enemy, float amount)
    {
        if (!enemy.IsActive) return;
        enemy.TakeDamage(amount);
        if (enemy.IsDead) CountKill();
    }

    protected void CountKill() => Kills++;

    /// <summary>The enemy that was hit, and everyone else within the radius.</summary>
    protected List<Enemy> HitArea(Enemy center, float radius)
    {
        if (radius <= 0) return [center];
        effects.Add(new Splash(center.Pos, radius, Color));
        return EnemiesNear(center.Pos, radius);
    }

    protected List<Enemy> EnemiesNear(Vector2 center, float radius) => allEnemies
        .Where(e => e.IsActive && Vector2.Distance(e.Pos, center) <= radius + e.Radius)
        .ToList();

    protected void ShowSplash(Vector2 center, float radius) => effects.Add(new Splash(center, radius, Color));

    /// <summary>Seconds since the last shot, used for animations.</summary>
    protected float TimeSinceShot { get; private set; } = 100;

    public void Update(float dt, List<Enemy> enemies, List<Projectile> shots)
    {
        allEnemies = enemies;
        shots.AddRange(effects);
        effects.Clear();
        Act(dt, enemies, shots);
    }

    /// <summary>Normal towers aim and shoot. Override this for towers that do something else.</summary>
    protected virtual void Act(float dt, List<Enemy> enemies, List<Projectile> shots)
    {
        timer -= dt;
        TimeSinceShot += dt;
        if (timer > 0) return;

        var targets = enemies
            .Where(e => e.IsActive && Vector2.Distance(e.Pos, Pos) <= Range && CanSee(e))
            .OrderByDescending(Priority)
            .Take(Targets)
            .ToList();
        if (targets.Count == 0) return;

        aim = Vector2.Normalize(targets[0].Pos - Pos);
        foreach (var target in targets) Fire(target, aim, shots);
        Audio.Play(AttackSound);
        timer = Cooldown;
        TimeSinceShot = 0;
    }

    bool CanSee(Enemy enemy) => SeesPastTrees || Map == null || Map.CanSee(Pos, enemy.Pos);

    /// <summary>Sends something towards the enemy. Most towers use a shot that follows it.</summary>
    protected virtual void Fire(Enemy target, Vector2 aim, List<Projectile> shots) =>
        shots.Add(new Shot(Pos, target, speed: 500, DrawShot, OnHit));

    /// <summary>The enemy in range with the highest priority is attacked. Normally the one that has come the furthest.</summary>
    protected virtual float Priority(Enemy enemy) => enemy.Progress;

    // ---------- Drawing ----------

    /// <summary>For things that should be drawn on top of the enemies, like birds.</summary>
    public virtual void DrawAbove() { }

    public void Draw()
    {
        DrawAt(Pos);

        // One dot for each upgrade: gold for the first path and blue for the second
        for (int p = 0; p < Paths.Length; p++)
            for (int i = 0; i < Paths[p].Level; i++)
            {
                var dot = Pos + new Vector2((p == 0 ? -1 : 1) * (4 + i * 6), Settings.TowerRadius + 5);
                Paint.Circle(dot, 3.2f, Paint.Outline);
                Paint.Circle(dot, 2, UpgradeColors[p]);
            }
    }

    public static readonly Color[] UpgradeColors = [new(255, 205, 90, 255), new(110, 200, 255, 255)];

    public void DrawAt(Vector2 pos)
    {
        DrawBase(pos);

        // Recoil: the weapon jumps back right after a shot
        float recoil = 4 * Math.Clamp(timer / Cooldown * 4 - 3, 0, 1);
        DrawWeapon(pos - aim * recoil, aim);
    }

    /// <summary>True while the picture in the panel is drawn.</summary>
    protected bool InPortrait { get; private set; }

    /// <summary>A picture of the animal with everything it wears. It looks towards the player if aim is left out.</summary>
    public void DrawPortrait(Vector2 pos, float scale, Vector2? aim = null, bool withBase = true)
    {
        InPortrait = true;
        Rlgl.PushMatrix();
        Rlgl.Translatef(pos.X, pos.Y, 0);
        Rlgl.Scalef(scale, scale, 1);
        if (withBase) DrawBase(Vector2.Zero);
        DrawWeapon(Vector2.Zero, aim ?? new Vector2(0, 1));
        Rlgl.PopMatrix();
        InPortrait = false;
    }

    /// <summary>What it stands on.</summary>
    protected virtual void DrawBase(Vector2 pos)
    {
        const float r = Settings.TowerRadius;
        Paint.Shadow(pos, r + 1);
        Paint.Circle(pos, r + 1, Paint.Outline);

        // A tree stump: bark, wood and one year ring
        Paint.Circle(pos, r - 1, new Color(122, 80, 48, 255));
        Paint.Circle(pos, r - 4, new Color(214, 170, 112, 255));
        DrawRing(pos, r - 8, r - 7, 0, 360, 48, new Color(178, 132, 82, 255));
    }

    /// <summary>What the tower throws or shoots. Override it to change the look.</summary>
    protected virtual void DrawShot(Vector2 pos, Vector2 direction)
    {
        // A ball with a fading tail
        for (int i = 4; i > 0; i--)
            Paint.Circle(pos - direction * i * 5, 5 - i * 0.8f, Fade(Color, 0.5f - i * 0.1f));

        Paint.Circle(pos, 6, Paint.Outline);
        Paint.Circle(pos, 4.5f, Color);
    }

    /// <summary>The part that turns towards the enemy. Override it to give a tower its own look.</summary>
    protected virtual void DrawWeapon(Vector2 pos, Vector2 aim)
    {
        Paint.Bar(pos, pos + aim * 21, 7, Paint.Shade(Color, -0.3f));
        Paint.Ball(pos, 10, Color);
    }
}
