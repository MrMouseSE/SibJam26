using System.Collections.Generic;
using System.Linq;

namespace StationScripts
{
    /// <summary>The drink being made: recipe, receipt, finished steps.</summary>
    public class DrinkInProgress
    {
        /// <summary>What the guest ordered.</summary>
        public readonly DrinkRecipe Order;

        /// <summary>What is being made: the order, or water when the order cannot be made.</summary>
        public DrinkRecipe Recipe { get; private set; }

        public readonly Receipt Receipt = new();
        public readonly HashSet<StationId> Done = new();
        public readonly List<string> Tags = new();
        public readonly Dictionary<string, float> Values = new();

        public bool IsServed => Done.Contains(StationId.Serve);

        public bool IsAsOrdered => Recipe == Order;

        /// <summary>Every recipe step except serving and optional steps is done: the cup can go to the guest.</summary>
        public bool IsReadyToServe => Recipe.Steps.All(step => step == StationId.Serve || StationRules.IsOptional(step) || Done.Contains(step));

        public DrinkInProgress(DrinkRecipe recipe)
        {
            Order = recipe;
            Recipe = recipe;
            Receipt.Base = recipe.BasePrice;
        }

        public void Apply(StationId id, StationResult result)
        {
            if (result.SwitchTo != null)
            {
                Recipe = result.SwitchTo;
                Receipt.Base = Recipe.BasePrice;
                Done.Clear();
                Receipt.Lines.Clear();
                Tags.Clear();
                Values.Clear();
            }

            Done.Add(id);
            Receipt.Lines.AddRange(result.Lines);
            Tags.AddRange(result.Tags);
            foreach (var pair in result.Values) Values[pair.Key] = pair.Value;
        }
    }
}
