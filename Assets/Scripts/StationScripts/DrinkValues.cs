namespace StationScripts
{
    /// <summary>Keys of the numbers stations pass to each other through DrinkInProgress.Values.</summary>
    public static class DrinkValues
    {
        /// <summary>0..1, written by TakeCoffee: the grinder setting the roast needs.</summary>
        public const string GrindTarget = "GrindTarget";

        /// <summary>0..1, written by Grind, read by Extract.</summary>
        public const string GrindAccuracy = "GrindAccuracy";

        /// <summary>0..1, written by Tamp, read by Extract.</summary>
        public const string TampAccuracy = "TampAccuracy";

        /// <summary>0..1, written by Steam, read by LatteArt and PourMilk later.</summary>
        public const string MilkTexture = "MilkTexture";

        private static readonly (string Key, StationId Writer)[] None = new (string, StationId)[0];

        /// <summary>
        /// The values a step reads from DrinkInProgress.Values and the step that writes each: a recipe with the reader
        /// must have the writer before it (Data Validator; a test compares this with the stations' sources).
        /// </summary>
        public static System.Collections.Generic.IReadOnlyList<(string Key, StationId Writer)> ReadBy(StationId step) => step switch
        {
            StationId.Grind => new[] { (GrindTarget, StationId.TakeCoffee) },
            StationId.Extract => new[] { (GrindAccuracy, StationId.Grind), (TampAccuracy, StationId.Tamp) },
            StationId.LatteArt or StationId.PourMilk => new[] { (MilkTexture, StationId.Steam) },
            _ => None
        };
    }
}
