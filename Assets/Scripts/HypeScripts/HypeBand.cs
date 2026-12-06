using System;

namespace HypeScripts
{
    /// <summary>A range of hype with its own pay multiplier, arrival rate and guest expectation.</summary>
    [Serializable]
    public class HypeBand
    {
        public string Name;
        public float MinHype;
        public float PayMultiplier = 1f;
        public float ArrivalsPerTick;
        public float StartExpectation;
        public bool LeaveCrashes;
    }
}
