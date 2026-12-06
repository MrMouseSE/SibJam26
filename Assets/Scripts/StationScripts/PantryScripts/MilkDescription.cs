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
        public Sprite Sprite;
    }
}
