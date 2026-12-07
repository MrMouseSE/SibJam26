using System;

namespace StationScripts.PourMilkScripts
{
    /// <summary>Balance of pouring the milk by hand; fill is the share of the cup, 1 = the rim.</summary>
    [Serializable]
    public class PourMilkSettings
    {
        /// <summary>Seconds from empty to the rim while the button is held.</summary>
        public float FillSeconds = 2.4f;

        /// <summary>The pour stops by itself at this fill: spilled.</summary>
        public float AutoStopFill = 1.1f;

        /// <summary>The score falls from 1 at the band edge to 0 this far away.</summary>
        public float Falloff = 0.25f;

        public float MaxPlus = 4f;

        /// <summary>The plus is multiplied by Lerp(MinTextureShare, 1, milk texture).</summary>
        public float MinTextureShare = 0.5f;

        public float SpillMultiplier = 0.8f;
        public float ResultSeconds = 1f;
    }
}
