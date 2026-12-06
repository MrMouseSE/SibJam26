using System.Collections.Generic;

namespace StationScripts
{
    /// <summary>The drink being made: recipe, receipt, finished steps.</summary>
    public class DrinkInProgress
    {
        public readonly DrinkRecipe Recipe;
        public readonly Receipt Receipt = new();
        public readonly HashSet<StationId> Done = new();
        public readonly List<string> Tags = new();

        public bool IsServed => Done.Contains(StationId.Serve);

        public DrinkInProgress(DrinkRecipe recipe)
        {
            Recipe = recipe;
            Receipt.Base = recipe.BasePrice;
        }

        public void Apply(StationId id, StationResult result)
        {
            Done.Add(id);
            Receipt.Lines.AddRange(result.Lines);
            Tags.AddRange(result.Tags);
        }
    }
}
