using System;
using System.Collections.Generic;
using System.Linq;
using PointerScripts;

namespace StationScripts.TrashScripts
{
    /// <summary>
    /// Pure rules of the trash bin: an item thrown away loses what is in it. The portions spent on it are gone;
    /// the lost steps are done again (and spend the stock again).
    /// </summary>
    public static class TrashMechanic
    {
        private static readonly StationId[] Grounds = { StationId.TakeCoffee, StationId.Grind, StationId.Tamp };
        private static readonly StationId[] Shot =
            { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.AddToCup, StationId.AddHotWater };
        private static readonly StationId[] Milk = { StationId.TakeMilk, StationId.Steam };
        private static readonly StationId[] MilkInCup = { StationId.TakeMilk, StationId.Steam, StationId.LatteArt, StationId.PourMilk };

        /// <summary>The step an item dropped into the bin performs, or null (only the portafilter, the cup and the pitcher go there).</summary>
        public static StationId? StepFor(DragItemKind item) => item switch
        {
            DragItemKind.Portafilter => StationId.TrashGrounds,
            DragItemKind.Cup => StationId.TrashCup,
            DragItemKind.Pitcher => StationId.TrashMilk,
            _ => null
        };

        /// <summary>The item has something in it, the drink is the order and still at the counter.</summary>
        public static bool CanThrow(StationId step, DrinkInProgress drink)
        {
            if (drink.IsFinished || !drink.IsAsOrdered) return false;
            var done = drink.Done;
            return step switch
            {
                StationId.TrashGrounds => done.Contains(StationId.Grind) && !done.Contains(StationId.Extract),
                StationId.TrashCup => done.Contains(StationId.Extract),
                StationId.TrashMilk => done.Contains(StationId.TakeMilk) && !MilkPoured(drink),
                _ => throw new ArgumentOutOfRangeException(nameof(step), step, "Not a trash step")
            };
        }

        /// <summary>
        /// Steps undone. The grounds: coffee, grind, tamp. The cup: the shot with its grounds (the portafilter is emptied
        /// by the shot), what was added to the cup and the milk if it was poured in. The pitcher: the milk and its steaming.
        /// </summary>
        public static IReadOnlyList<StationId> Lost(StationId step, DrinkInProgress drink) => step switch
        {
            StationId.TrashGrounds => Grounds,
            StationId.TrashCup => MilkPoured(drink) ? Shot.Concat(MilkInCup).ToArray() : Shot,
            StationId.TrashMilk => Milk,
            _ => throw new ArgumentOutOfRangeException(nameof(step), step, "Not a trash step")
        };

        public static StationResult Throw(StationId step, DrinkInProgress drink, int ticks)
        {
            if (!CanThrow(step, drink)) throw new InvalidOperationException($"Nothing to throw away: {step}");
            var result = new StationResult { Ticks = ticks };
            result.Discard.AddRange(Lost(step, drink));
            return result;
        }

        private static bool MilkPoured(DrinkInProgress drink) =>
            drink.Done.Contains(StationId.LatteArt) || drink.Done.Contains(StationId.PourMilk);
    }
}
