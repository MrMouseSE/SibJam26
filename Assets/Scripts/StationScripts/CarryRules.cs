using PointerScripts;

namespace StationScripts
{
    /// <summary>Which carried item starts which step when dropped on a counter station.</summary>
    public static class CarryRules
    {
        /// <summary>The step that an item dropped on a counter station starts, or null.</summary>
        public static StationId? StepFor(DragItemKind item, StationId target)
        {
            if (item == DragItemKind.CoffeeJar && target == StationId.Grind) return StationId.TakeCoffee;
            if (item == DragItemKind.MilkCarton && target == StationId.Steam) return StationId.TakeMilk;
            if (item == DragItemKind.Pitcher && target == StationId.Steam) return StationId.Steam;
            if (item == DragItemKind.Portafilter && target == StationId.Grind) return StationId.Grind;
            if (item == DragItemKind.Portafilter && target == StationId.Tamp) return StationId.Tamp;
            if (item == DragItemKind.Portafilter && target == StationId.Extract) return StationId.Extract;
            if (item == DragItemKind.Cup && target == StationId.LatteArt) return StationId.LatteArt;
            if (item == DragItemKind.Cup && target == StationId.Serve) return StationId.Serve;
            if (target == StationId.Trash) return TrashScripts.TrashMechanic.StepFor(item);
            return null;
        }

        /// <summary>Like the 2-arg one, but a cup on the latte art spot does the step of that spot for the recipe (LatteSpotStep).</summary>
        public static StationId? StepFor(DragItemKind item, StationId target, DrinkInProgress drink)
        {
            var step = StepFor(item, target);
            return step == StationId.LatteArt ? LatteSpotStep(drink) : step;
        }

        /// <summary>
        /// What the cup on the latte art spot does: first the ingredient into the cup (AddToCup) if the recipe has it,
        /// then the milk — the plain pour (PourMilk) or the latte art.
        /// </summary>
        public static StationId LatteSpotStep(DrinkInProgress drink)
        {
            var steps = drink.Recipe.Steps;
            var milk = steps.Contains(StationId.PourMilk) ? StationId.PourMilk : StationId.LatteArt;
            if (steps.Contains(StationId.AddToCup) && (!drink.Done.Contains(StationId.AddToCup) || !steps.Contains(milk)))
                return StationId.AddToCup;
            return milk;
        }

        /// <summary>Steps that start only when their item is dropped on the station; a click does nothing (serving a water drink still starts by a click).</summary>
        public static bool StartsByDrop(StationId id, DrinkInProgress drink)
        {
            if (id is StationId.Grind or StationId.Tamp or StationId.Extract or StationId.LatteArt or StationId.Steam
                or StationId.Trash or StationId.AddToCup) return true;
            return id == StationId.Serve && !drink.Recipe.Steps.Contains(StationId.Water);
        }
    }
}
