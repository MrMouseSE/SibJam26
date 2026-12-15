using System;
using System.Collections.Generic;
using UnityEngine;

namespace StationScripts
{
    /// <summary>Steps are the preparation steps after the order, the last one is Serve.</summary>
    [Serializable]
    public class DrinkRecipe
    {
        public string Name;
        public int BasePrice;

        /// <summary>On the menu from the start of a run; the others are signature recipes of cafes (RecipeMechanic).</summary>
        public bool Starter;

        /// <summary>How often guests order it, among the open recipes.</summary>
        public float Weight = 1f;
        public List<StationId> Steps = new();

        /// <summary>The empty cup of the drink: waits on the cup warmer.</summary>
        public Sprite CupEmpty;

        /// <summary>The cup with the espresso shot.</summary>
        public Sprite CupEspresso;

        /// <summary>The finished drink in its cup (shown on the serving tray).</summary>
        public Sprite Cup;

        /// <summary>AddToCup: the ingredient put into the cup, an index in AddToCupSettings.Items.</summary>
        public int Ingredient;

        /// <summary>
        /// Where the green zone of the extraction gauge sits for this drink, relative to the espresso (0): the ristretto
        /// is shorter (negative), the lungo longer (positive). ExtractMechanic.ForRecipe; the validator keeps it reachable.
        /// </summary>
        public float ShotShift;

        /// <summary>Grams the grinder aims at for this drink; 0 — GrindSettings.TargetDose (the doppio doses more).</summary>
        public float Dose;

        /// <summary>PourMilk: the green band of the cup fill share (x min, y max), 1 = the rim.</summary>
        public Vector2 PourTarget;
    }
}
