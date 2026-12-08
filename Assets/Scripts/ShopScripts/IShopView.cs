using RunScripts;

namespace ShopScripts
{
    /// <summary>What the evening needs from the screen.</summary>
    public interface IShopView
    {
        /// <summary>Show the evening panel: the day report, the wallet against the buyout, tonight's lots.</summary>
        void Open(ShopOffer offer, DayReport report, RunState run, PlaceState place);

        /// <summary>Refresh after a purchase: bought lots, lots too dear or without room, the wallet, the card file.</summary>
        void Show(ShopOffer offer, RunState run, PlaceState place);

        void Close();
    }
}
