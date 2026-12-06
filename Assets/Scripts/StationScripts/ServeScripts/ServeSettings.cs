using System;

namespace StationScripts.ServeScripts
{
    /// <summary>Numbers of the serving station.</summary>
    [Serializable]
    public class ServeSettings
    {
        /// <summary>Cup on the saucer edge.</summary>
        public float MinPlus = 1f;

        /// <summary>Cup exactly in the center.</summary>
        public float MaxPlus = 4f;

        public float SpoonPlus = 1f;

        /// <summary>With the spoon this accuracy gives the perfect serving.</summary>
        public float PerfectAccuracy = 0.75f;

        public float PerfectMultiplier = 1.1f;
        public float CookiePlus = 3f;
        public float ChocolatePlus = 5f;
        public int ComplimentTicks = 1;
        public int CookiesPerShift = 6;
        public int ChocolatesPerShift = 3;

        /// <summary>The saucer flies to the guest.</summary>
        public float FlySeconds = 0.35f;
    }

    /// <summary>The treat that goes with the drink.</summary>
    public enum Compliment
    {
        None,
        Cookie,
        Chocolate
    }
}
