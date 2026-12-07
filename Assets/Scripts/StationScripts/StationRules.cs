using System.Collections.Generic;

namespace StationScripts
{
    /// <summary>Shared rules of the counter.</summary>
    public static class StationRules
    {
        private static readonly Dictionary<StationId, StationId[]> PrerequisiteTable = new()
        {
            { StationId.Grind, new[] { StationId.TakeCoffee } },
            { StationId.Tamp, new[] { StationId.Grind } },
            { StationId.Extract, new[] { StationId.Tamp } },
            { StationId.Steam, new[] { StationId.TakeMilk } },
            { StationId.LatteArt, new[] { StationId.Extract, StationId.Steam } },
            { StationId.PourMilk, new[] { StationId.Extract, StationId.Steam } }
        };

        private static readonly StationId[] None = new StationId[0];

        /// <summary>Steps that must be done before this one, when they are in the recipe.</summary>
        public static IReadOnlyList<StationId> Prerequisites(StationId id) =>
            PrerequisiteTable.TryGetValue(id, out var list) ? list : None;

        /// <summary>Optional steps may be skipped: the drink can be served without them.</summary>
        public static bool IsOptional(StationId id) => id == StationId.LatteArt;

        /// <summary>A recipe step not done yet, all its recipe prerequisites done; serving goes last.</summary>
        public static bool CanDo(DrinkInProgress drink, StationId id)
        {
            if (!drink.Recipe.Steps.Contains(id) || drink.Done.Contains(id)) return false;
            foreach (var need in Prerequisites(id))
                if (drink.Recipe.Steps.Contains(need) && !drink.Done.Contains(need)) return false;
            return id != StationId.Serve || drink.IsReadyToServe;
        }
    }
}
