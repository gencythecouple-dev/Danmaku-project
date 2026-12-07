public enum Difficulty
{
    Easy,
    Normal,
    Hard,
    Lunatic
}

public static class GameDifficulty
{
    public static Difficulty Level { get; set; } = Difficulty.Normal;
    public static float LifeDropMultiplier { get; set; } = 1f;
    public static float PatternDensity { get; set; } = 1f;
}