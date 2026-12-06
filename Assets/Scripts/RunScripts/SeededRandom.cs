using System;

namespace RunScripts
{
    /// <summary>Deterministic random from a seed.</summary>
    public class SeededRandom : IRandom
    {
        private readonly Random _random;

        public SeededRandom(int seed)
        {
            _random = new Random(seed);
        }

        public int Range(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);

        public float Value() => (float)_random.NextDouble();
    }
}
