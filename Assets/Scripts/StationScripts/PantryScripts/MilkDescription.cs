using System;
using UnityEngine;

namespace StationScripts.PantryScripts
{
    /// <summary>A milk carton in the fridge.</summary>
    [Serializable]
    public class MilkDescription
    {
        public string Name;
        public string Tag;
        public float Plus;

        /// <summary>Portions in the fridge at the start of a week.</summary>
        public int StartPortions = 8;
        public Sprite Sprite;
    }
}
