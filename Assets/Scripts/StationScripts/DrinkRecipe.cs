using System;
using System.Collections.Generic;

namespace StationScripts
{
    /// <summary>Steps are the preparation steps after the order, the last one is Serve.</summary>
    [Serializable]
    public class DrinkRecipe
    {
        public string Name;
        public int BasePrice;
        public List<StationId> Steps = new();
    }
}
