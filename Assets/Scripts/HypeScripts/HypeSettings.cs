using System;
using System.Collections.Generic;

namespace HypeScripts
{
    /// <summary>Balance of the hype: bands and changes.</summary>
    [Serializable]
    public class HypeSettings
    {
        public List<HypeBand> Bands = new();
        public int FreeQueue = 2;
        public float QueueAdPerGuest = 0.5f;
        public float EmptyHallPerTick = -1f;
        public float Satisfied = 4f;
        public float Disappointed = -6f;
        public float GuestLeft = -8f;

        /// <summary>A guest refused at the counter: no crash of a high band, unlike a guest who leaves the line.</summary>
        public float Refused = -8f;
        public float CrashTo = 60f;
    }
}
