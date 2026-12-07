namespace StationScripts.WaterScripts
{
    /// <summary>Pure result of pouring water instead of the order.</summary>
    public static class WaterMechanic
    {
        /// <summary>The drink becomes water: no plus, the guest will not be satisfied (ServeMechanic: not what was ordered).</summary>
        public static StationResult Pour(DrinkRecipe water)
        {
            var result = new StationResult { SwitchTo = water };
            result.Lines.Add(ReceiptLine.Add(water.Name, 0f));
            result.Tags.Add(water.Name);
            return result;
        }

        /// <summary>Water is at hand any time before serving, unless the cup is water already.</summary>
        public static bool CanPour(DrinkInProgress drink) => !drink.IsServed && !drink.Done.Contains(StationId.Water);
    }
}
