using System;

namespace StationScripts.LatteArtScripts
{
    /// <summary>Balance of the latte art station; distances are in cup units (center 0,0, radius 1).</summary>
    [Serializable]
    public class LatteArtSettings
    {
        public float PourSeconds = 4f;
        public float HitRadius = 0.13f;
        public float DotSpacing = 0.12f;
        public float Tolerance = 0.3f;
        public float MinTextureShare = 0.4f;
        public float OkQuality = 0.4f;
        public float PerfectQuality = 0.75f;
        public float MaxPlus = 6f;
        public float HeartMultiplier = 1.1f;
        public float TulipMultiplier = 1.2f;
        public float RosettaMultiplier = 1.35f;
        public float ResultSeconds = 1f;
    }
}
