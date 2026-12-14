using UnityEngine;

namespace StationScripts.AddToCupScripts
{
    /// <summary>
    /// Pure rules of «Добавить в чашку» (Docs/Progression.md, idea 2): the cup stands on the latte art spot, the player
    /// brings the recipe's ingredient over it and holds to put a portion in; released inside the green band — the full
    /// plus, outside — less, far outside — a minus.
    /// </summary>
    public static class AddToCupMechanic
    {
        public static CupIngredientDescription Ingredient(AddToCupSettings s, DrinkRecipe recipe) => s.Items[recipe.Ingredient];

        /// <summary>An open recipe of the run puts this ingredient into the cup.</summary>
        public static bool UsesIngredient(RunScripts.RunDescription d, RunScripts.RunState run, int ingredient) =>
            System.Linq.Enumerable.Any(run.Recipes, r => d.Menu[r].Steps.Contains(StationId.AddToCup) && d.Menu[r].Ingredient == ingredient);

        /// <summary>
        /// Portions of the ingredients shown in the close-up: those of the open recipes; 0 hides the rest (an ingredient of
        /// a recipe not open yet only clutters the row).
        /// </summary>
        public static int[] Shown(RunScripts.RunDescription d, RunScripts.RunState run, System.Collections.Generic.IReadOnlyList<int> portions)
        {
            var shown = new int[portions.Count];
            for (var i = 0; i < shown.Length; i++) shown[i] = UsesIngredient(d, run, i) ? portions[i] : 0;
            return shown;
        }

        /// <summary>How far the portion is from the green band, in gauge shares (0 inside).</summary>
        public static float Miss(Vector2 band, float fill) => fill < band.x ? band.x - fill : fill > band.y ? fill - band.y : 0f;

        public static StationResult Evaluate(AddToCupSettings s, CupIngredientDescription ingredient, float fill)
        {
            var miss = Miss(ingredient.Target, fill);
            var share = 1f - miss / s.Falloff;   // 1 inside the band, 0 at Falloff, negative further
            var plus = share >= 0f ? ingredient.Plus * share : Mathf.Max(-s.MaxPenalty, share * s.MaxPenalty);
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"{Capital(ingredient.Name)}: {Verdict(ingredient.Target, fill)}", plus));
            result.Tags.Add(ingredient.Name);
            return result;
        }

        public static string Verdict(Vector2 band, float fill) =>
            fill < band.x ? "маловато" : fill > band.y ? "многовато" : "в самый раз";

        public static string ResultText(CupIngredientDescription ingredient, float fill) =>
            $"{Capital(ingredient.Name)} — {Verdict(ingredient.Target, fill)}";

        private static string Capital(string s) => char.ToUpper(s[0]) + s.Substring(1);
    }
}
