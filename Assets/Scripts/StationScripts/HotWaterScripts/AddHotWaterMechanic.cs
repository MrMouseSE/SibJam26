namespace StationScripts.HotWaterScripts
{
    /// <summary>
    /// The americano's top-up (audit 2026-12-15, plan task 14): the cup with the shot onto the carafe adds hot water.
    /// The shot, the order and the receipt stay; the emergency water (a click on the carafe) replaces the whole drink.
    /// </summary>
    public static class AddHotWaterMechanic
    {
        /// <summary>The result of the top-up: a receipt line without a plus, one tick. The game and the simulator use it.</summary>
        public static StationResult Pour()
        {
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add("Долить воду", 0f));
            return result;
        }
    }
}
