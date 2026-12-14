using System.Collections.Generic;
using System.Linq;
using RunScripts;
using StationScripts;

namespace RecipeScripts
{
    /// <summary>
    /// The recipe progression (Docs/Progression.md, stage 1): RunDescription.Menu is the catalog, a run starts with the
    /// starter recipes; every cafe brings its signature recipe, opened as soon as the cafe is chosen (its week is played
    /// with it) and kept to the end of the run. Guests and regular cards order only open recipes; the signature one is
    /// ordered more often in its own cafe.
    /// </summary>
    public static class RecipeMechanic
    {
        /// <summary>A new run: the starter recipes of the catalog.</summary>
        public static void NewRun(RunDescription d, RunState run)
        {
            run.Recipes.Clear();
            for (var i = 0; i < d.Menu.Count; i++)
                if (d.Menu[i].Starter) run.Recipes.Add(i);
        }

        /// <summary>The cafe's signature recipe, an index into the menu; -1 when the cafe brings none.</summary>
        public static int Signature(RunDescription d, int placeIndex)
        {
            var name = d.Places[placeIndex].Recipe;
            return string.IsNullOrEmpty(name) ? -1 : d.Menu.FindIndex(m => m.Name == name);
        }

        /// <summary>The recipe the cafe opens when chosen; -1 when it brings none or it is open already.</summary>
        public static int New(RunDescription d, RunState run, int placeIndex)
        {
            var signature = Signature(d, placeIndex);
            return signature < 0 || run.Recipes.Contains(signature) ? -1 : signature;
        }

        /// <summary>The cafe is chosen: its signature recipe joins the menu (before the week start is saved). Returns it or -1.</summary>
        public static int Open(RunDescription d, RunState run, int placeIndex)
        {
            var recipe = New(d, run, placeIndex);
            if (recipe >= 0) run.Recipes.Add(recipe);
            return recipe;
        }

        /// <summary>How often the recipe is ordered in the cafe: its weight, times the signature weight in its own cafe.</summary>
        public static float Weight(RunDescription d, int recipe, int placeIndex) =>
            d.Menu[recipe].Weight * (recipe == Signature(d, placeIndex) ? d.SignatureRecipeWeight : 1f);

        /// <summary>A stranger's order: an open recipe by weight in this cafe.</summary>
        public static DrinkRecipe Order(RunDescription d, RunState run, int placeIndex, IRandom random)
        {
            var sum = run.Recipes.Sum(r => Weight(d, r, placeIndex));
            var x = random.Value() * sum;
            foreach (var r in run.Recipes)
            {
                x -= Weight(d, r, placeIndex);
                if (x < 0f) return d.Menu[r];
            }
            return d.Menu[run.Recipes[^1]];
        }

        /// <summary>A regular card's order: any open recipe, as the menu index (cards keep indices).</summary>
        public static int CardOrder(RunState run, IRandom random) => run.Recipes[random.Range(0, run.Recipes.Count)];

        public static IEnumerable<DrinkRecipe> Open(RunDescription d, RunState run) => run.Recipes.Select(r => d.Menu[r]);

        /// <summary>How many recipes are open in the cafe when the cafes are played in order (the run is linear until the map).</summary>
        public static int OpenInOrder(RunDescription d, int placeIndex)
        {
            var run = new RunState();
            NewRun(d, run);
            for (var p = 0; p <= placeIndex; p++) Open(d, run, p);
            return run.Recipes.Count;
        }
    }
}
