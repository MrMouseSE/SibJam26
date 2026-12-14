using System;
using UnityEngine;

namespace StationScripts.AddToCupScripts
{
    /// <summary>What a recipe puts into the cup at the step «Добавить в чашку»: ice cream, ice, juice, tonic…</summary>
    [Serializable]
    public class CupIngredientDescription
    {
        /// <summary>Lower case, as it reads on the receipt: "мороженое".</summary>
        public string Name;

        /// <summary>The plus to the taste for a portion in the green band.</summary>
        public float Plus = 6f;

        /// <summary>Portions in the cafe at the start of a week.</summary>
        public int StartPortions = 4;

        /// <summary>The green band of the portion size on the gauge (x min, y max), 1 = the full scoop.</summary>
        public Vector2 Target = new(0.55f, 0.75f);

        /// <summary>The tub / bottle in the close-up; null — a placeholder (Docs/MissingAssets.md).</summary>
        public Sprite Sprite;
    }
}
