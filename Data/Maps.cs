using Raylib_cs;

/// <summary>All maps in the game. Add new maps to this list.</summary>
static class Maps
{
    public static readonly Map[] All =
    [
        new("Meadow", new Color(74, 122, 70, 255),
            [new(-30, 120), new(700, 120), new(700, 280), new(200, 280), new(200, 430), new(990, 430)]),
        new("Desert", new Color(176, 141, 87, 255),
            [new(-30, 420), new(180, 420), new(180, 100), new(420, 100), new(420, 420), new(660, 420), new(660, 100), new(990, 100)]),
        new("Ice", new Color(110, 150, 175, 255),
            [new(-30, 80), new(860, 200), new(100, 330), new(990, 460)]),
    ];
}
