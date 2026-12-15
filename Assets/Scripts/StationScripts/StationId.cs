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
        PourMilk,

        /// <summary>The trash bin on the counter: the drop target; the step depends on the item thrown away.</summary>
        Trash,

        /// <summary>The portafilter into the bin: the grounds are lost (take coffee, grind, tamp again).</summary>
        TrashGrounds,

        /// <summary>The cup into the bin: the shot and the milk poured into it are lost.</summary>
        TrashCup,

        /// <summary>The pitcher into the bin: the milk is lost (take milk, steam again).</summary>
        TrashMilk,

        /// <summary>Refuse the guest at the counter: they leave without a drink, the hype drops.</summary>
        Refuse,

        /// <summary>Put the recipe's ingredient into the cup (ice cream for the glace): the cup on the latte art spot.</summary>
        AddToCup,

        /// <summary>The cup with the shot onto the carafe: hot water tops it up (the americano); the shot and the order stay.</summary>
        AddHotWater
    }
}
