using System;

namespace RunScripts
{
    /// <summary>Gives a new seed at every week start.</summary>
    public interface ISeedSource
    {
        int NextSeed();
    }

    /// <summary>Seeds from the system clock.</summary>
    public class ClockSeedSource : ISeedSource
    {
        private int _calls;

        public int NextSeed() => unchecked((int)DateTime.UtcNow.Ticks) ^ (_calls++ * 7919);
    }
}
