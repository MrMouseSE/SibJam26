namespace RunScripts
{
    /// <summary>All game-logic randomness goes through this (seeded per week).</summary>
    public interface IRandom
    {
        int Range(int minInclusive, int maxExclusive);
        float Value();
    }
}
