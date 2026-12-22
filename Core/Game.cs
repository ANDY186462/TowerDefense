/// <summary>One playthrough of a map: money, lives and everything on the board.</summary>
class Game(Map map)
{
    readonly List<Enemy> enemies = [];
    readonly List<Tower> towers = [];
    readonly List<Shot> shots = [];
    readonly WaveManager waves = new();

    public int Money { get; private set; } = Settings.StartMoney;
    public int Lives { get; private set; } = Settings.StartLives;
    public int Wave => waves.Number;
    public int Selected { get; private set; }
    public bool IsPaused { get; private set; }
    public int Speed { get; private set; } = 1;
    public bool IsOver => Lives <= 0;
    public bool CanStartWave => !waves.IsSpawning && enemies.Count == 0;

    public void Update(float dt)
    {
        if (IsOver) return;

        HandleInput();
        if (IsPaused) return;

        // Double speed runs the simulation twice per frame
        for (int i = 0; i < Speed && !IsOver; i++)
            Step(dt);
    }

    void Step(float dt)
    {
        waves.Update(dt, enemies, map);
        foreach (var enemy in enemies) enemy.Update(dt, map);
        foreach (var tower in towers) tower.Update(dt, enemies, shots);
        foreach (var shot in shots) shot.Update(dt);

        foreach (var enemy in enemies)
        {
            if (enemy.Escaped) Lives--;
            else if (enemy.IsDead) Money += enemy.Reward;
        }

        enemies.RemoveAll(e => !e.IsActive);
        shots.RemoveAll(s => s.IsDone);
    }

    void HandleInput()
    {
        if (Hud.Pause.IsClicked || IsKeyPressed(KeyboardKey.P)) IsPaused = !IsPaused;
        if (Hud.Speed.IsClicked || IsKeyPressed(KeyboardKey.F)) Speed = Speed == 1 ? 2 : 1;

        for (int i = 0; i < TowerShop.Items.Length; i++)
            if (Hud.TowerButtons[i].IsClicked || IsKeyPressed(KeyboardKey.One + i))
                Selected = i;

        if (CanStartWave && (Hud.NextWave.IsClicked || IsKeyPressed(KeyboardKey.Space)))
            waves.StartNext();

        if (IsMouseButtonPressed(MouseButton.Left))
            TryPlaceTower(GetMousePosition());
    }

    void TryPlaceTower(Vector2 pos)
    {
        if (!CanPlace(pos)) return;

        var tower = TowerShop.Items[Selected].Create(pos);
        towers.Add(tower);
        Money -= tower.Cost;
    }

    bool CanPlace(Vector2 pos) =>
        Money >= TowerShop.Items[Selected].Preview.Cost
        && map.CanBuildAt(pos)
        && towers.All(t => Vector2.Distance(t.Pos, pos) >= Settings.TowerRadius * 2);

    public void Draw()
    {
        map.Draw();
        foreach (var tower in towers) tower.Draw();
        foreach (var enemy in enemies) enemy.Draw();
        foreach (var shot in shots) shot.Draw();

        if (!IsOver) DrawPlacementPreview();
        Hud.Draw(this);
    }

    void DrawPlacementPreview()
    {
        var mouse = GetMousePosition();
        if (mouse.Y >= Settings.PanelY) return;

        var preview = TowerShop.Items[Selected].Preview;
        var rangeColor = CanPlace(mouse) ? Color.White : Color.Red;
        DrawCircleV(mouse, preview.Range, Fade(rangeColor, 0.2f));
        DrawCircleV(mouse, Settings.TowerRadius, Fade(preview.Color, 0.6f));
    }
}
