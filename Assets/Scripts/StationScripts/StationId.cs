namespace StationScripts
{
    public enum StationId
    {
        Order,
        TakeCoffee,
        Grind,
        Tamp,
        Extract,
        TakeMilk,
        Steam,
        LatteArt,
        Serve,

        /// <summary>The emergency drink: water instead of the order (always at hand, the cup is poured out).</summary>
        Water,

        /// <summary>Pour the steamed milk into the cup by hand (cappuccino, macchiato).</summary>
        PourMilk
    }
}
