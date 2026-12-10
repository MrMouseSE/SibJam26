using System;

namespace StationScripts.SteamScripts
{
    /// <summary>Numbers of the steam mini-game: heating, air, bands and scoring.</summary>
    [Serializable]
    public class SteamSettings
    {
        /// <summary>Milk from the fridge, in degrees.</summary>
        public float StartTemp = 5f;

        /// <summary>Degrees per second while steaming, picked per use from the week random.</summary>
        public float HeatRateMin = 16f;
        public float HeatRateMax = 22f;

        public float PerfectMin = 60f;
        public float PerfectMax = 65f;

        /// <summary>Outside [OkMin, OkMax] the temperature score is MinTempShare.</summary>
        public float OkMin = 50f;
        public float OkMax = 72f;

        /// <summary>At or above this the milk is curdled.</summary>
        public float CurdleTemp = 75f;

        /// <summary>The steam stops by itself.</summary>
        public float MaxTemp = 80f;

        public float MinTempShare = 0.2f;
        public float CurdledMultiplier = 0.5f;

        /// <summary>Viewport y of depth 0 (pitcher low, tip at the surface) and of depth 1 (pitcher high, tip deep).</summary>
        public float DepthLowY = 0.25f;
        public float DepthHighY = 0.75f;

        /// <summary>Depth below this lets air in.</summary>
        public float AirDepth = 0.35f;

        /// <summary>Foam per second in the air zone.</summary>
        public float AirRate = 0.35f;

        public float FoamTarget = 0.45f;
        public float FoamPerfect = 0.08f;
        public float FoamWorst = 0.35f;
        public float MinFoamShare = 0.3f;

        public float MaxPlus = 5f;
        public float PerfectMultiplier = 1.1f;
        public float ResultSeconds = 0.8f;

        /// <summary>A copy to change for one use (the equipment eases the mini-game, the data stays as it is).</summary>
        public SteamSettings Clone() => (SteamSettings)MemberwiseClone();
    }
}
