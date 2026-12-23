/// <summary>Every sound effect. The file name is given in Audio.FileNames.</summary>
enum Sfx
{
    Quill, Throw, Water, Snow, Slime, Boomerang, Spit, Wave, Claw,
    Pop, BigPop, EggCrack,
    Click, Place, Upgrade, Sell, WaveStart, WaveClear, LoseLife, GameOver,
}

/// <summary>Plays music and sound effects. Replace a file in Assets/Sounds to change a sound.</summary>
static class Audio
{
    const float MusicVolume = 0.35f;
    const float AttackVolume = 0.3f; // attacks are played often, so they are quieter
    const float EffectVolume = 0.65f;
    const int Voices = 4;            // how many copies of one sound can overlap
    const double MinimumGap = 0.06;  // seconds between two of the same sound

    static readonly Dictionary<Sfx, string> FileNames = new()
    {
        [Sfx.Quill] = "quill", [Sfx.Throw] = "throw", [Sfx.Water] = "water", [Sfx.Snow] = "snow",
        [Sfx.Slime] = "slime", [Sfx.Boomerang] = "boomerang", [Sfx.Spit] = "spit", [Sfx.Wave] = "wave",
        [Sfx.Claw] = "claw", [Sfx.Pop] = "pop", [Sfx.BigPop] = "big_pop", [Sfx.EggCrack] = "egg_crack",
        [Sfx.Click] = "click", [Sfx.Place] = "place", [Sfx.Upgrade] = "upgrade", [Sfx.Sell] = "sell",
        [Sfx.WaveStart] = "wave_start", [Sfx.WaveClear] = "wave_clear", [Sfx.LoseLife] = "lose_life",
        [Sfx.GameOver] = "game_over",
    };

    static readonly Dictionary<Sfx, Sound[]> sounds = [];
    static readonly Dictionary<Sfx, int> nextVoice = [];
    static readonly Dictionary<Sfx, double> lastPlayed = [];
    static readonly Random random = new();
    static Music music;
    static bool isReady;

    public static bool IsMuted { get; private set; }
    public static bool MusicIsOn { get; private set; } = true;

    public static void Load()
    {
        InitAudioDevice();
        if (!IsAudioDeviceReady()) return; // the game also works without speakers

        foreach (var (sfx, name) in FileNames)
        {
            string path = Assets.Find($"Sounds/{name}.wav");
            sounds[sfx] = Enumerable.Range(0, Voices).Select(_ => LoadSound(path)).ToArray();
        }

        music = LoadMusicStream(Assets.Find("Sounds/music.ogg"));
        SetMusicVolume(music, MusicVolume);
        PlayMusicStream(music);
        isReady = true;
    }

    /// <summary>Must be called every frame to keep the music playing.</summary>
    public static void Update()
    {
        if (IsKeyPressed(KeyboardKey.M)) ToggleMute();
        if (IsKeyPressed(KeyboardKey.N)) MusicIsOn = !MusicIsOn;
        if (!isReady) return;

        SetMusicVolume(music, MusicIsOn ? MusicVolume : 0);
        UpdateMusicStream(music);
    }

    public static void ToggleMute()
    {
        IsMuted = !IsMuted;
        SetMasterVolume(IsMuted ? 0 : 1);
    }

    public static void Play(Sfx sfx)
    {
        if (!isReady || IsMuted) return;

        // Many animals can attack at once. Skip sounds that come too close together
        double now = GetTime();
        if (now - lastPlayed.GetValueOrDefault(sfx, -1) < MinimumGap) return;
        lastPlayed[sfx] = now;

        int voice = nextVoice.GetValueOrDefault(sfx);
        nextVoice[sfx] = (voice + 1) % Voices;

        // Attacks and pops get a slightly different pitch each time, so they do not sound like a machine
        var sound = sounds[sfx][voice];
        SetSoundPitch(sound, sfx <= Sfx.BigPop ? 0.9f + random.NextSingle() * 0.2f : 1);
        SetSoundVolume(sound, sfx <= Sfx.Claw ? AttackVolume : EffectVolume);
        PlaySound(sound);
    }

    public static void Close()
    {
        if (isReady)
        {
            foreach (var sound in sounds.Values.SelectMany(voices => voices)) UnloadSound(sound);
            UnloadMusicStream(music);
        }
        CloseAudioDevice();
    }
}
