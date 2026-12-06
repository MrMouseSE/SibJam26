namespace StationScripts
{
    /// <summary>Shared rules of the counter.</summary>
    public static class StationRules
    {
        /// <summary>A step of the recipe not done yet; other steps go in any order, serving goes last.</summary>
        public static bool CanDo(DrinkInProgress drink, StationId id) =>
            drink.Recipe.Steps.Contains(id) && !drink.Done.Contains(id) &&
            (id != StationId.Serve || drink.IsReadyToServe);
    }
}
