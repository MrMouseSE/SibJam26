using UnityEngine;

namespace StationScripts.PantryScripts
{
    /// <summary>The grinder hopper and the steam pitcher as the pantry stations fill them.</summary>
    public interface IPantryView
    {
        /// <summary>Where the jar tilts over the grinder hopper (world).</summary>
        Vector3 HopperPourPoint { get; }

        /// <summary>Where the carton tilts over the pitcher (world).</summary>
        Vector3 PitcherPourPoint { get; }

        /// <summary>Hopper full iff TakeCoffee is done and not served; pitcher likewise; null drink: both empty.</summary>
        void ShowDrink(DrinkInProgress drink);

        void FillHopper();

        void FillPitcher();

        /// <summary>"×N" under every jar and carton; an empty one is dimmed and cannot be grabbed.</summary>
        void ShowStock(PantryStock stock);
    }
}
