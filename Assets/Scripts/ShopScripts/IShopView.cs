using RunScripts;

namespace ShopScripts
{
    /// <summary>What the evening needs from the screen.</summary>
    public interface IShopView
    {
        /// <summary>Show the evening panel: the day report, the wallet against the buyout, tonight's lots.</summary>
        void Open(ShopOffer offer, DayReport report, PlaceState place);

        /// <summary>Refresh after a purchase: bought lots, lots too dear, the wallet.</summary>
        void Show(ShopOffer offer, PlaceState place);

        void Close();
    }
}
