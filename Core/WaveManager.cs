/// <summary>Decides when enemies appear and which types they are.</summary>
class WaveManager(Map map)
{
    const float SpawnInterval = 0.7f;

    readonly Queue<Enemy> queue = new();
    float timer;
    int nextRoute;

    public int Number { get; private set; }
    public bool IsSpawning => queue.Count > 0;

    /// <summary>Money the player gets when every enemy in the wave is gone.</summary>
    public int Bonus => 100 + Number * 20;

    public void StartNext()
    {
        Number++;
        timer = 0;

        int count = 6 + Number * 3;
        for (int i = 1; i <= count; i++)
            queue.Enqueue(CreateEnemy(i));

        // Combo boxes come in wave 10, 14, 18 and so on, between the waves with eggs
        if (Number >= 10 && Number % 4 == 2)
            for (int i = 0; i < Number / 4 - 1; i++)
                queue.Enqueue(new ComboBox(map, Number));

        // Easter eggs come last: one in wave 12, then more and more every fourth wave
        if (Number >= 12 && Number % 4 == 0)
            for (int i = 0; i < Number / 4 - 2; i++)
                queue.Enqueue(new EasterEgg(map, Number));
    }

    // Tougher types appear in later waves. i % 8 == 0 means "every eighth enemy".
    Enemy CreateEnemy(int i)
    {
        if (Number >= 8 && i % 16 == 0) return new Pizza(map, Number);
        if (Number >= 6 && i % 8 == 0) return new Burger(map, Number);
        if (Number >= 4 && i % 5 == 0) return new Watermelon(map, Number);
        if (Number >= 3 && i % 4 == 0) return new Corn(map, Number);
        if (Number >= 2 && i % 3 == 0) return new Chili(map, Number);
        return new Tomato(map, Number);
    }

    public void Update(float dt, List<Enemy> enemies)
    {
        if (!IsSpawning) return;

        timer -= dt;
        if (timer > 0) return;

        var enemy = queue.Dequeue();
        enemy.Follow(map.Routes[nextRoute++ % map.Routes.Length]); // take turns between the entrances
        enemies.Add(enemy);
        timer = SpawnInterval;
    }
}
