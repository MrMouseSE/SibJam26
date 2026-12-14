using System;
using System.Collections.Generic;

namespace StationScripts.AddToCupScripts
{
    /// <summary>Balance of the step «Добавить в чашку»: the ingredients and the portion gauge.</summary>
    [Serializable]
    public class AddToCupSettings
    {
        /// <summary>Ingredient slots in the close-up (one row over the cup, CounterSceneBuilder).</summary>
        public const int MaxItems = 8;

        /// <summary>The ingredients; a recipe names one by its index (DrinkRecipe.Ingredient).</summary>
        public List<CupIngredientDescription> Items = new();

        /// <summary>Holding the button fills the portion from 0 to 1 in this many seconds.</summary>
        public float FillSeconds = 1.6f;

        /// <summary>The portion stops by itself here (above 1 — too much).</summary>
        public float AutoStopFill = 1.25f;

        /// <summary>Outside the band the plus falls off over this share of the gauge (to 0, then below).</summary>
        public float Falloff = 0.3f;

        /// <summary>The worst minus, far outside the band.</summary>
        public float MaxPenalty = 4f;

        /// <summary>How long the result stays in the close-up.</summary>
        public float ResultSeconds = 0.8f;
    }
}
