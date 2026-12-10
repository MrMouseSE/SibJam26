using System;

namespace StationScripts.TampScripts
{
    /// <summary>Numbers of the tamp mini-game: bubble swing, pressure zone and scoring.</summary>
    [Serializable]
    public class TampSettings
    {
        /// <summary>Seconds for the bubble to go left, right and back.</summary>
        public float SwingPeriod = 2.4f;

        /// <summary>Pressure share per second, picked per use from the week random.</summary>
        public float PressureRateMin = 0.45f;
        public float PressureRateMax = 0.7f;

        /// <summary>Green zone of pressure; matches the green arc of the gauge art.</summary>
        public float GreenStart = 0.43f;
        public float GreenEnd = 0.86f;

        /// <summary>Pressure score at 0 and at 1.</summary>
        public float MinPressureShare = 0.2f;

        /// <summary>Plus share at evenness 0.</summary>
        public float MinEvenShare = 0.4f;

        /// <summary>With pressure in green: perfect tamp.</summary>
        public float PerfectEvenness = 0.85f;

        /// <summary>Below this evenness the puck has a channel.</summary>
        public float ChannelEvenness = 0.4f;

        public float MaxPlus = 5f;
        public float PerfectMultiplier = 1.1f;
        public float ResultSeconds = 0.8f;

        /// <summary>A copy to change for one use (the equipment eases the mini-game, the data stays as it is).</summary>
        public TampSettings Clone() => (TampSettings)MemberwiseClone();
    }
}
