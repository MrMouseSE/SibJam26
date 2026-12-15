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
        public bool IsReadyToServe => Recipe.Steps.All(step => step == StationId.Serve || Done.Contains(step));

        /// <summary>The additive the guest asked for (index in AdditiveSettings.Items), -1 for none.</summary>
        public readonly int OrderedAdditive;

        /// <summary>The guest was refused: the drink is over without serving.</summary>
        public bool IsRefused => Done.Contains(StationId.Refuse);

        /// <summary>Served or refused: the guest leaves the counter.</summary>
        public bool IsFinished => IsServed || IsRefused;

        /// <summary>Every step applied so far with its result, in order: a discard rebuilds the drink from the rest.</summary>
        private readonly List<(StationId Id, StationResult Result)> _steps = new();

        /// <summary>The milk the guest asked for (PantrySettings.Milks index), -1 — any (PantryMechanic.AnyMilk).</summary>
        public readonly int OrderedMilk;

        public DrinkInProgress(DrinkRecipe recipe, int orderedAdditive = -1, int orderedMilk = -1)
        {
            Order = recipe;
            Recipe = recipe;
            OrderedAdditive = orderedAdditive;
            OrderedMilk = orderedMilk;
            Receipt.Base = recipe.BasePrice;
        }

        /// <summary>The defects of the steps that are left (a step thrown away takes its defect with it).</summary>
        public readonly List<DrinkDefect> Defects = new();

        public bool HasDefect => Defects.Count > 0;

        public void Apply(StationId id, StationResult result)
        {
            if (result.SwitchTo != null)
            {
                Recipe = result.SwitchTo;
                Receipt.Base = Recipe.BasePrice;
                _steps.Clear();
                Rebuild();
            }

            if (result.Discard.Count > 0)
            {
                _steps.RemoveAll(s => result.Discard.Contains(s.Id));
                Rebuild();
            }

            _steps.Add((id, result));
            Done.Add(id);
            if (result.Defect != DrinkDefect.None) Defects.Add(result.Defect);
            Receipt.Lines.AddRange(result.Lines);
            Tags.AddRange(result.Tags);
            foreach (var pair in result.Values) Values[pair.Key] = pair.Value;
        }

        /// <summary>Done, receipt lines, tags and values again from the steps that are left.</summary>
        private void Rebuild()
        {
            Done.Clear();
            Defects.Clear();
            Receipt.Lines.Clear();
            Tags.Clear();
            Values.Clear();
            foreach (var (id, result) in _steps)
            {
                Done.Add(id);
                if (result.Defect != DrinkDefect.None) Defects.Add(result.Defect);
                Receipt.Lines.AddRange(result.Lines);
                Tags.AddRange(result.Tags);
                foreach (var pair in result.Values) Values[pair.Key] = pair.Value;
            }
        }
    }
}
