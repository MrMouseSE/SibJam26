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
        public List<StationId> Steps = new();

        /// <summary>The empty cup of the drink: waits on the cup warmer.</summary>
        public Sprite CupEmpty;

        /// <summary>The cup with the espresso shot.</summary>
        public Sprite CupEspresso;

        /// <summary>The finished drink in its cup (shown on the serving tray).</summary>
        public Sprite Cup;

        /// <summary>PourMilk: the green band of the cup fill share (x min, y max), 1 = the rim.</summary>
        public Vector2 PourTarget;
    }
}
