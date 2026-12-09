using System;
using UnityEngine;

namespace StationScripts.AdditiveScripts
{
    /// <summary>A syrup, sugar or spice by the serving tray: what a guest may ask to add to the drink.</summary>
    [Serializable]
    public class AdditiveDescription
    {
        /// <summary>Lower case, as it reads in "Латте + карамельный сироп" and on the receipt.</summary>
        public string Name;

        /// <summary>The plus to the taste (and the price) when the guest asked for it.</summary>
        public float Plus = 3f;

        /// <summary>Portions by the tray at the start of a week.</summary>
        public int StartPortions = 6;

        public Sprite Sprite;
    }
}
