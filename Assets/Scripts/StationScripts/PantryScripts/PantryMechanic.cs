using PointerScripts;

namespace StationScripts.PantryScripts
{
    /// <summary>Pure results of taking coffee and milk.</summary>
    public static class PantryMechanic
    {
        public static bool IsPantry(DragItemKind kind) => kind is DragItemKind.CoffeeJar or DragItemKind.MilkCarton;

        public static StationResult TakeCoffee(CoffeeJarDescription jar)
        {
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"Взять кофе: {jar.Name}", jar.Plus));
            result.Tags.Add(jar.Tag);
            result.Values[DrinkValues.GrindTarget] = jar.GrindTarget;
            return result;
        }

        public static StationResult TakeMilk(MilkDescription milk)
        {
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"Взять молоко: {milk.Name}", milk.Plus));
            result.Tags.Add(milk.Tag);
            return result;
        }

        /// <summary>The recipe step a dropped item performs.</summary>
        public static StationId StepFor(DragItemKind kind) =>
            kind == DragItemKind.CoffeeJar ? StationId.TakeCoffee : StationId.TakeMilk;

        /// <summary>The counter station the item must be dropped on.</summary>
        public static StationId TargetFor(DragItemKind kind) =>
            kind == DragItemKind.CoffeeJar ? StationId.Grind : StationId.Steam;
    }
}
