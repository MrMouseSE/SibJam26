using System;
using UnityEngine.Serialization;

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
        /// <summary>Compliment stock at the start of a week (PantryStock); refilled in the evening shop.</summary>
        [FormerlySerializedAs("CookiesPerShift")] public int StartCookies = 30;

        [FormerlySerializedAs("ChocolatesPerShift")] public int StartChocolates = 15;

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
