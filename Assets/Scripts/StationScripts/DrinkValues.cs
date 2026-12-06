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

        /// <summary>0..1, written by Steam, read by LatteArt later.</summary>
        public const string MilkTexture = "MilkTexture";
    }
}
