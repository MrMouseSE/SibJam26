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

        /// <summary>The cup the drink is served in (shown on the serving tray).</summary>
        public Sprite Cup;
    }
}
