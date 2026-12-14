using System.Collections.Generic;

namespace StationScripts.PantryScripts
{
    /// <summary>
    /// Portions left in the cafe this week: coffee jars, milk cartons, compliments.
    /// Lives in PlaceState: a new cafe or a replayed week starts from the start stock.
    /// </summary>
    public class PantryStock
    {
        /// <summary>Portions per jar, parallel to PantrySettings.Jars.</summary>
        public readonly List<int> Jars = new();

        /// <summary>Portions per carton, parallel to PantrySettings.Milks.</summary>
        public readonly List<int> Milks = new();

        public int Cookies;
        public int Chocolates;

        /// <summary>Portions per additive, parallel to AdditiveSettings.Items.</summary>
        public readonly List<int> Additives = new();

        /// <summary>Portions per ingredient of «Добавить в чашку», parallel to AddToCupSettings.Items.</summary>
        public readonly List<int> CupIngredients = new();
    }
}
