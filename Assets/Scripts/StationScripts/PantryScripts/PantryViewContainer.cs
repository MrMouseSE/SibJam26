using System.Collections.Generic;
using PointerScripts;
using TMPro;
using UnityEngine;

namespace StationScripts.PantryScripts
{
    /// <summary>Scene references of the coffee shelf, the milk fridge, the hopper and the pitcher (the renderer of the persistent pitcher item).</summary>
    public class PantryViewContainer : MonoBehaviour
    {
        public SpriteRenderer Hopper;
        public Sprite HopperEmpty, HopperFull;
        public SpriteRenderer Pitcher;
        public Sprite PitcherEmpty, PitcherMilk, PitcherFoam;
        public Transform HopperPour, PitcherPour;

        /// <summary>All jars and cartons.</summary>
        public List<DragItem> Items;

        /// <summary>"×N" portion labels, parallel to Items.</summary>
        public List<TMP_Text> Counts;
    }
}
