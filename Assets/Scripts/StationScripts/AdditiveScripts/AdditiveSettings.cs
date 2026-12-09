using System;
using System.Collections.Generic;

namespace StationScripts.AdditiveScripts
{
    /// <summary>Balance of the additives: the list, the cost of forgetting or adding what was not asked for.</summary>
    [Serializable]
    public class AdditiveSettings
    {
        public List<AdditiveDescription> Items = new();

        /// <summary>Asked for an additive, served without it (or with another one).</summary>
        public float MissingPenalty = 5f;

        /// <summary>Added what nobody asked for.</summary>
        public float WrongPenalty = 3f;

        /// <summary>Adding one costs ticks, like a compliment.</summary>
        public int Ticks = 1;
    }
}
