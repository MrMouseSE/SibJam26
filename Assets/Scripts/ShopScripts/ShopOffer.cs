using System.Collections.Generic;
using System.Linq;

namespace ShopScripts
{
    /// <summary>
    /// Tonight's lots: first the drawn ones (each sold once), then the base shelf (ShopLot.Shelf: sold any number of times).
    /// </summary>
    public class ShopOffer
    {
        public readonly List<ShopLot> Lots;
        public readonly List<bool> Bought = new();

        /// <summary>The drawn lots, Lots[0 .. Drawn); the shelf follows them.</summary>
        public readonly int Drawn;

        public ShopOffer(List<ShopLot> lots, List<ShopLot> shelf = null)
        {
            Drawn = lots.Count;
            Lots = shelf == null ? lots : lots.Concat(shelf).ToList();
            foreach (var _ in Lots) Bought.Add(false);
        }

        public int ShelfCount => Lots.Count - Drawn;

        public bool IsShelf(int index) => index >= Drawn;
    }
}
