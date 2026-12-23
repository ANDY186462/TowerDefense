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
    // The volume when the sliders in the pause menu are at 100%
    const float MusicVolume = 0.5f;
    const float AttackVolume = 0.43f; // attacks are played often, so they are quieter
    const float EffectVolume = 0.93f;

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

    static float musicLevel = 0.7f, effectLevel = 0.7f;
    static bool isMuted, musicIsOn = true;

    /// <summary>From 0 to 1. Changing a level also turns the sound back on if it was muted.</summary>
    public static float MusicLevel
    {
        get => isMuted || !musicIsOn ? 0 : musicLevel;
        set => (musicLevel, isMuted, musicIsOn) = (value, false, true);
    }

    public static float EffectLevel
    {
        get => isMuted ? 0 : effectLevel;
        set => (effectLevel, isMuted) = (value, false);
    }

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
        PlayMusicStream(music);
        isReady = true;
    }

    /// <summary>Must be called every frame to keep the music playing.</summary>
    public static void Update()
    {
        if (IsKeyPressed(KeyboardKey.M)) isMuted = !isMuted;
        if (IsKeyPressed(KeyboardKey.N)) musicIsOn = !musicIsOn;
        if (!isReady) return;

        SetMusicVolume(music, MusicVolume * MusicLevel);
        UpdateMusicStream(music);
    }

    public static void Play(Sfx sfx)
    {
        if (!isReady || EffectLevel <= 0) return;

        // Many animals can attack at once. Skip sounds that come too close together
        double now = GetTime();
        if (now - lastPlayed.GetValueOrDefault(sfx, -1) < MinimumGap) return;
        lastPlayed[sfx] = now;

        int voice = nextVoice.GetValueOrDefault(sfx);
        nextVoice[sfx] = (voice + 1) % Voices;

        // Attacks and pops get a slightly different pitch each time, so they do not sound like a machine
        var sound = sounds[sfx][voice];
        SetSoundPitch(sound, sfx <= Sfx.BigPop ? 0.9f + random.NextSingle() * 0.2f : 1);
        SetSoundVolume(sound, EffectLevel * (sfx <= Sfx.Claw ? AttackVolume : EffectVolume));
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
