/// <summary>One playthrough of a map: money, lives and everything on the board.</summary>
class Game(Map map)
{
    readonly List<Enemy> enemies = [];
    readonly List<Tower> towers = [];
    readonly List<Projectile> shots = [];
    readonly List<Effect> effects = [];
    float bonusTimer;
    readonly WaveManager waves = new(map);

    public int Money { get; private set; } = Settings.StartMoney;
    public int Lives { get; private set; } = Settings.StartLives;
    public int Wave => waves.Number;
    /// <summary>The tower that is ready to be placed, or None when the mouse is free.</summary>
    public int Selected { get; private set; } = TowerBar.None;
    /// <summary>The tower whose panel is open, if any.</summary>
    public Tower? Inspected { get; private set; }
    public int LastBonus { get; private set; }
    public bool ShowBonus => bonusTimer > 0;
    PauseMenu? pauseMenu;
    public bool IsPaused => pauseMenu != null;
    /// <summary>True when the player has confirmed that they want to leave.</summary>
    public bool WantsLobby { get; private set; }
    public int Speed { get; private set; } = 1;
    public bool IsOver => Lives <= 0;
    public bool CanStartWave => !waves.IsSpawning && enemies.Count == 0;

    public void Update(float dt)
    {
        if (IsOver) return;

        if (pauseMenu != null)
        {
            HandlePauseMenu(pauseMenu.Update());
            return;
        }

        HandleInput();
        if (IsPaused) return;

        // Double speed runs the simulation twice per frame
        for (int i = 0; i < Speed && !IsOver; i++)
            Step(dt);
    }

    void HandlePauseMenu(PauseChoice choice)
    {
        if (choice == PauseChoice.None) return;

        Audio.Play(Sfx.Click);
        WantsLobby = choice == PauseChoice.ReturnToLobby;
        pauseMenu = null;
    }

    void Step(float dt)
    {
        bool waveWasActive = !CanStartWave;
        bonusTimer -= dt;

        waves.Update(dt, enemies);
        foreach (var enemy in enemies) enemy.Update(dt);
        foreach (var tower in towers) tower.Update(dt, enemies, shots);
        foreach (var shot in shots) shot.Update(dt, enemies);
        foreach (var effect in effects) effect.Update(dt);

        var spawned = new List<Enemy>();
        foreach (var enemy in enemies)
        {
            if (enemy.IsDead)
            {
                spawned.AddRange(enemy.SpawnOnDeath());
                Audio.Play(enemy.DeathSound);
                Money += enemy.Reward;
                effects.Add(new Effect(enemy.Pos, enemy.JuiceColor));
            }
            else if (enemy.Escaped)
            {
                Lives = Math.Max(0, Lives - enemy.LivesLost);
                Audio.Play(IsOver ? Sfx.GameOver : Sfx.LoseLife);
            }
        }

        enemies.RemoveAll(e => !e.IsActive);
        enemies.AddRange(spawned);
        shots.RemoveAll(s => s.IsDone);
        effects.RemoveAll(e => e.IsDone);

        if (waveWasActive && CanStartWave && !IsOver)
        {
            Money += waves.Bonus;
            LastBonus = waves.Bonus;
            bonusTimer = 2.5f;
            Audio.Play(Sfx.WaveClear);
        }
    }

    void HandleInput()
    {
        if (Hud.Pause.IsClicked || IsKeyPressed(KeyboardKey.P) || IsKeyPressed(KeyboardKey.Escape))
        {
            pauseMenu = new PauseMenu();
            Audio.Play(Sfx.Click);
            return;
        }

        if (Hud.Speed.IsClicked) Audio.Play(Sfx.Click);
        if (Hud.Speed.IsClicked || IsKeyPressed(KeyboardKey.F)) Speed = Speed == 1 ? 2 : 1;

        int chosen = TowerBar.Update(Selected, out bool clickedCard);
        if (clickedCard)
        {
            Inspected = null;
            Audio.Play(Sfx.Click);
        }
        Selected = chosen;

        if (CanStartWave && (Hud.NextWave.IsClicked || IsKeyPressed(KeyboardKey.Space)))
        {
            waves.StartNext();
            Audio.Play(Sfx.WaveStart);
        }

        // Right click puts the tower away and closes the panel
        if (IsMouseButtonPressed(MouseButton.Right))
        {
            Selected = TowerBar.None;
            Inspected = null;
        }

        if (IsMouseButtonPressed(MouseButton.Left)) HandleMapClick(GetMousePosition());
    }

    void HandleMapClick(Vector2 mouse)
    {
        if (Inspected != null && TowerPanel.Contains(Inspected, mouse))
        {
            HandlePanelClick(Inspected);
            return;
        }
        if (mouse.Y >= Settings.PanelY || Hud.Covers(mouse, 0)) return;

        var clicked = TowerAt(mouse);
        bool wasOpen = Inspected != null;
        Inspected = clicked;
        if (clicked != null) Audio.Play(Sfx.Click);

        // The first click outside an open panel only closes it
        if (clicked == null && !wasOpen) TryPlaceTower(mouse);
    }

    void HandlePanelClick(Tower tower)
    {
        if (TowerPanel.CloseClicked(tower)) Inspected = null;

        foreach (var path in tower.Paths)
            if (TowerPanel.UpgradeClicked(tower, path) && tower.CanUpgrade(path, Money))
            {
                Money -= path.Next!.Cost;
                tower.Upgrade(path);
                Audio.Play(Sfx.Upgrade);
                return;
            }

        if (TowerPanel.SellClicked(tower))
        {
            Money += tower.SellPrice;
            towers.Remove(tower);
            Audio.Play(Sfx.Sell);
            Inspected = null;
        }
    }

    Tower? TowerAt(Vector2 pos) =>
        towers.FirstOrDefault(t => Vector2.Distance(t.Pos, pos) <= Settings.TowerRadius + 2);

    void TryPlaceTower(Vector2 pos)
    {
        if (Selected == TowerBar.None || !CanPlace(pos)) return;

        var tower = TowerShop.Items[Selected].Create(pos);
        tower.Map = map;
        towers.Add(tower);
        Money -= tower.Cost;
        Audio.Play(Sfx.Place);

        // The mouse is free again, unless Shift is held to place several
        if (!IsKeyDown(KeyboardKey.LeftShift) && !IsKeyDown(KeyboardKey.RightShift)) Selected = TowerBar.None;
    }

    bool CanPlace(Vector2 pos) =>
        Money >= TowerShop.Items[Selected].Preview.Cost
        && map.CanBuildAt(pos, TowerShop.Items[Selected].Preview.LivesInWater)
        && !Hud.Covers(pos, Settings.TowerRadius)
        && towers.All(t => Vector2.Distance(t.Pos, pos) >= Settings.TowerRadius * 2);

    public void Draw()
    {
        map.Draw();
        if (Inspected != null) DrawRange(Inspected, Inspected.Pos, Color.White);
        foreach (var tower in towers) tower.Draw();
        foreach (var enemy in enemies) enemy.Draw();
        foreach (var shot in shots) shot.Draw();
        foreach (var effect in effects) effect.Draw();
        map.DrawAbove();
        foreach (var tower in towers) tower.DrawAbove();

        if (!IsOver && !IsPaused) DrawPlacementPreview();
        Hud.Draw(this);
        pauseMenu?.Draw();
    }

    void DrawPlacementPreview()
    {
        var mouse = GetMousePosition();
        if (Inspected != null || mouse.Y >= Settings.PanelY || Hud.Covers(mouse, 0)) return;

        // Over a tower we show that it can be clicked instead
        if (TowerAt(mouse) is Tower hovered)
        {
            DrawRing(hovered.Pos, Settings.TowerRadius + 2, Settings.TowerRadius + 5, 0, 360, 48, Color.White);
            return;
        }

        if (Selected == TowerBar.None) return;

        var preview = TowerShop.Items[Selected].Preview;
        var rangeColor = CanPlace(mouse) ? Color.White : Color.Red;
        DrawRange(preview, mouse, rangeColor);
        preview.DrawAt(mouse);
    }

    // Shows what the tower can reach. Trees leave a shadow where it cannot see
    void DrawRange(Tower tower, Vector2 center, Color color)
    {
        const int Rays = 240;

        Vector2 Edge(int i)
        {
            float angle = -i * MathF.Tau / Rays;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            return center + direction * (tower.SeesPastTrees ? tower.Range : map.ViewDistance(center, direction, tower.Range));
        }

        for (int i = 0; i < Rays; i++)
        {
            Vector2 a = Edge(i), b = Edge(i + 1);
            DrawTriangle(center, a, b, Fade(color, 0.2f));
            DrawLineEx(a, b, 2, Fade(color, 0.6f));
        }
    }
}
