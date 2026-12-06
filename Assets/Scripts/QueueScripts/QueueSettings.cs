using System;

namespace QueueScripts
{
    /// <summary>Balance of the line.</summary>
    [Serializable]
    public class QueueSettings
    {
        public int MaxLength = 6;
        public int GuestsAtOpen = 1;
        public float ExpectationPerTick = 0.5f;
        public float TipShare = 0.25f;
    }
}
