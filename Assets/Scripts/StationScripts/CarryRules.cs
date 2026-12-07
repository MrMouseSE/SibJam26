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
            if (item == DragItemKind.Portafilter && target == StationId.Grind) return StationId.Grind;
            if (item == DragItemKind.Portafilter && target == StationId.Tamp) return StationId.Tamp;
            if (item == DragItemKind.Portafilter && target == StationId.Extract) return StationId.Extract;
            return null;
        }

        /// <summary>Steps that start only when their item is dropped on the station; a click does nothing.</summary>
        public static bool StartsByDrop(StationId id) => id is StationId.Grind or StationId.Tamp or StationId.Extract;
    }
}
