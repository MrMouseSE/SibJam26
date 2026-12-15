using System;

namespace StationScripts.ExtractScripts
{
    /// <summary>Balance of the extraction gauge.</summary>
    [Serializable]
    public class ExtractSettings
    {
        public float FillSpeedMin = 0.45f;   // gauge per second
        public float FillSpeedMax = 0.7f;
        public float PeakStart = 0.62f;      // green zone
        public float PeakEnd = 0.74f;
        public float MaxPlus = 8f;           // quality at the peak
        public float UnderShare = 0.6f;      // under-extraction at v = PeakStart gives MaxPlus * UnderShare
        public float OverStartShare = 0.7f;
        public float OverEndShare = 0.25f;
        public float BurntMultiplier = 0.5f;
        public float WarningStart = 0.95f;
        public float EmptyShotDose = 9f;     // grams: less coffee in the basket makes an empty shot (a defect) whatever the gauge   // the last stretch before the burnt end (1) is a warning: still over-extraction
        public float MinWindowShare = 0.4f;  // the green zone keeps this share of its width at grind accuracy 0
        public float ResultSeconds = 0.8f;   // the result stays on the gauge

        /// <summary>A copy to change for one use (the equipment eases the mini-game, the data stays as it is).</summary>
        public ExtractSettings Clone() => (ExtractSettings)MemberwiseClone();
    }
}
