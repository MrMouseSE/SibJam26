using System;

namespace StationScripts.GrindScripts
{
    /// <summary>Balance of the grinder.</summary>
    [Serializable]
    public class GrindSettings
    {
        public float SettingStep = 0.1f;
        public float Target = 0.5f;            // ideal setting for the medium roast
        public float PerfectTolerance = 0.05f; // |setting - Target| within this: perfect grind
        public float Tolerance = 0.35f;        // accuracy falls to 0 at this error
        public float PerfectMultiplier = 1.2f;
        public float TargetDose = 18f;         // grams
        public float DoseRate = 6f;            // grams per second while held
        public float MaxDose = 26f;            // auto-stop
        public float DosePerfect = 1f;         // |dose - TargetDose| within this: full plus
        public float DoseWorst = 5f;           // error where the plus bottoms out
        public float MaxPlus = 5f;
        public float MinDoseShare = 0.2f;      // plus share at DoseWorst and beyond
        public float ResultSeconds = 0.8f;
    }
}
