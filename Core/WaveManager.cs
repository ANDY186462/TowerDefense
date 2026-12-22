/// <summary>Decides when enemies appear and how strong they are.</summary>
class WaveManager
{
    const float SpawnInterval = 0.7f;

    int remaining;
    float timer;

    public int Number { get; private set; }
    public bool IsSpawning => remaining > 0;

    public void StartNext()
    {
        Number++;
        remaining = 6 + Number * 3;
        timer = 0;
    }

    public void Update(float dt, List<Enemy> enemies, Map map)
    {
        if (!IsSpawning) return;

        timer -= dt;
        if (timer > 0) return;

        enemies.Add(new Enemy(map.Path[0], health: 2 + Number, speed: 70 + Number * 4));
        remaining--;
        timer = SpawnInterval;
    }
}
