/// <summary>Shared behaviour for all enemies. Each type fills in its own stats and look.</summary>
abstract class Enemy(Map map, float health, float speed, float travelled = 0)
{
    float health = health;
    readonly float maxHealth = health;
    float slowTimer;
    float slowFactor = 1;
    float poisonTimer, poisonDamage;
    Action? onPoisonKill;
    bool isBrittle;
    float pushTimer; // counts down until it can be pushed again
    float freezeTimer = -100; // below zero it counts how long ago the ice melted

    const float IceSpeed = 1.35f;     // food slides faster on ice
    const float FreezeImmunity = 3; // seconds after thawing before it can be frozen again

    protected Map Map => map;
    public float Health => health;
    public bool IsSlowed => slowTimer > 0;
    public bool IsFrozen => freezeTimer > 0;
    public bool CanBeFrozen => freezeTimer < -FreezeImmunity;

    /// <summary>The way it walks. The first one is used unless it is told to follow another.</summary>
    public Route Route { get; private set; } = map.Routes[0];

    public void Follow(Route route)
    {
        Route = route;
        (Pos, Direction) = route.PointAt(Travelled);
    }

    /// <summary>How close it is to the end. Can be compared between routes of different length.</summary>
    public float Progress => Travelled + map.LongestRoute - Route.Length;

    /// <summary>How far along the path the enemy has come, in pixels.</summary>
    public float Travelled { get; private set; } = travelled;
    /// <summary>The sound when it dies. Big food has a deeper one.</summary>
    public virtual Sfx DeathSound => Radius > 16 ? Sfx.BigPop : Sfx.Pop;

    public Vector2 Pos { get; private set; } = map.Routes[0].PointAt(travelled).Pos;
    protected Vector2 Direction { get; private set; } = map.Routes[0].PointAt(travelled).Direction;

    public abstract float Radius { get; }
    /// <summary>The colour of the splash when it dies.</summary>
    public abstract Color JuiceColor { get; }
    public abstract int Reward { get; }
    /// <summary>Lives the player loses if this enemy gets through. Bigger food costs more.</summary>
    public abstract int LivesLost { get; }

    public bool Escaped => Travelled >= Route.Length;
    public bool IsDead => health <= 0;
    public bool IsActive => !IsDead && !Escaped;

    public void Update(float dt)
    {
        slowTimer -= dt;
        freezeTimer -= dt;
        pushTimer -= dt;
        UpdatePoison(dt);
        if (IsFrozen) return;

        Travelled += speed * map.FoodSpeed * dt * (IsSlowed ? slowFactor : 1f) * (map.IsOnIce(Pos) ? IceSpeed : 1f);
        (Pos, Direction) = Route.PointAt(Travelled);
    }

    public void TakeDamage(float damage) => health -= damage * (IsFrozen && isBrittle ? 1.5f : 1f);

    void UpdatePoison(float dt)
    {
        poisonTimer -= dt;
        if (poisonTimer <= 0 || IsDead) return;

        TakeDamage(poisonDamage * dt);
        if (IsDead) onPoisonKill?.Invoke();
    }

    /// <summary>Makes the enemy slower for a while. A factor of 0.5 means half speed. The strongest effect wins.</summary>
    public void Slow(float seconds, float factor = 0.5f)
    {
        slowFactor = IsSlowed ? Math.Min(slowFactor, factor) : factor;
        slowTimer = Math.Max(slowTimer, seconds);
    }

    /// <summary>Hurts the enemy a little all the time. onKill is called if the poison kills it.</summary>
    public void Poison(float damagePerSecond, float seconds, Action onKill)
    {
        if (poisonTimer > 0 && poisonDamage > damagePerSecond) return;
        poisonDamage = damagePerSecond;
        poisonTimer = seconds;
        onPoisonKill = onKill;
    }

    /// <summary>Stops the enemy completely for a number of seconds.</summary>
    public void Freeze(float seconds, bool brittle = false)
    {
        if (!CanBeFrozen) return;
        freezeTimer = seconds;
        isBrittle = brittle; // brittle food takes 50% more damage while it is frozen
    }

    /// <summary>Moves the enemy back along the path. It cannot happen again for a few seconds.</summary>
    public void PushBack(float distance)
    {
        if (pushTimer > 0) return;
        pushTimer = 4;
        Travelled = Math.Max(0, Travelled - distance);
        (Pos, Direction) = Route.PointAt(Travelled);
    }

    /// <summary>New enemies that appear when this one dies. Most types leave nothing behind.</summary>
    public virtual IEnumerable<Enemy> SpawnOnDeath() => [];

    /// <summary>Places a number of new enemies in a row along the path, around the spot where this one died.</summary>
    protected IEnumerable<Enemy> InARow(int count, float gap, Func<int, float, Enemy> create)
    {
        for (int i = 0; i < count; i++)
        {
            float travelled = Travelled + (count - 1) * gap / 2 - i * gap;
            var enemy = create(i, Math.Clamp(travelled, 0, Route.Length - 1));
            enemy.Follow(Route);
            yield return enemy;
        }
    }

    public void Draw()
    {
        float size = Radius / 15; // everything on the body scales with the radius

        Paint.Shadow(Pos, Radius);

        // Two feet that are lifted in turn
        float step = MathF.Sin(Travelled * 0.25f / size) * 2.5f * size;
        Paint.Circle(Pos + new Vector2(-7 * size, Radius + step), 4.5f * size, Paint.Outline);
        Paint.Circle(Pos + new Vector2(7 * size, Radius - step), 4.5f * size, Paint.Outline);

        DrawBody();

        // The eyes look where the enemy is going
        foreach (float x in (float[])[-5.5f, 5.5f])
        {
            var eye = Pos + new Vector2(x, -2) * size + Direction * 2 * size;
            Paint.Circle(eye, 4.5f * size, Color.White);
            Paint.Circle(eye + Direction * 1.8f * size, 2.3f * size, Paint.Outline);
        }

        if (IsSlowed) DrawSlime();
        if (IsFrozen) DrawIce();
        if (health < maxHealth) DrawHealthBar();
    }

    /// <summary>Draws the food itself. Feet, eyes and health bar are added automatically.</summary>
    protected abstract void DrawBody();

    void DrawSlime()
    {
        var slime = new Color(170, 225, 80, 255);
        Paint.RoundedBox(new Rectangle(Pos.X - Radius, Pos.Y + Radius * 0.55f, Radius * 2, 6), 3, Fade(slime, 0.85f));
        for (int i = -1; i <= 1; i++)
            Paint.Circle(Pos + new Vector2(i * Radius * 0.6f, Radius * 0.55f + 6), 3 + (i == 0 ? 1 : 0), Fade(slime, 0.85f));
    }

    void DrawIce()
    {
        float r = Radius + 5;
        var ice = new Color(150, 215, 255, 255);
        Paint.RoundedBox(new Rectangle(Pos.X - r, Pos.Y - r, r * 2, r * 2), 6, Fade(ice, 0.55f));
        DrawLineEx(Pos + new Vector2(-r + 5, -r + 14), Pos + new Vector2(-r + 14, -r + 5), 3, Fade(Color.White, 0.9f));
        DrawLineEx(Pos + new Vector2(r - 11, r - 5), Pos + new Vector2(r - 5, r - 11), 2, Fade(Color.White, 0.7f));
    }

    void DrawHealthBar()
    {
        float fraction = Math.Max(0, health / maxHealth), width = Radius * 2 + 4, y = Pos.Y - Radius - 13;
        var barColor = fraction > 0.5f ? new Color(110, 220, 90, 255) : new Color(245, 170, 60, 255);
        Paint.RoundedBox(new Rectangle(Pos.X - width / 2, y, width, 8), 4, Paint.Outline);
        Paint.RoundedBox(new Rectangle(Pos.X - width / 2 + 2, y + 2, (width - 4) * fraction, 4), 2, barColor);
    }
}
