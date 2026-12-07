using System.Collections.Generic;

namespace ShopScripts
{
    /// <summary>Tonight's lots; each lot is sold once.</summary>
    public class ShopOffer
    {
        public readonly List<ShopLot> Lots;
        public readonly List<bool> Bought = new();

        public ShopOffer(List<ShopLot> lots)
        {
            Lots = lots;
            foreach (var _ in lots) Bought.Add(false);
        }
    }
}
