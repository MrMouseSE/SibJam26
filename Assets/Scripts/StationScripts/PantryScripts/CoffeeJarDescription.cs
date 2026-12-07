using System;
using UnityEngine;

namespace StationScripts.PantryScripts
{
    /// <summary>A coffee jar on the shelf: the roast and the grind it needs.</summary>
    [Serializable]
    public class CoffeeJarDescription
    {
        public string Name;
        public string Tag;
        public float GrindTarget;
        public float Plus;

        /// <summary>Portions on the shelf at the start of a week.</summary>
        public int StartPortions = 12;
        public Sprite Sprite;
    }
}
