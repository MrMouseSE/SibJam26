using System;
using System.Collections.Generic;
using System.Linq;
using PointerScripts;
using RunScripts;
using StationScripts.PantryScripts;

namespace ShopScripts
{
    /// <summary>
    /// The evening shop: tonight's offer from the week random, buying with the buyout wallet, refilling the stock.
    /// Pure logic; the screen is ShopViewMechanic, the choice is IShopInput.
    /// </summary>
    public static class ShopMechanic
    {
        /// <summary>Lot slots on the shop screen (CounterSceneBuilder builds this many).</summary>
        public const int MaxLots = 6;

        /// <summary>The choice "close the shop, open the next shift".</summary>
        public const int Close = -1;

        // The bot (auto-play, Balance Simulator) restocks a kind when its portions fall below these.
        public const int BotCoffeeBelow = 12;
        public const int BotMilkBelow = 8;
        public const int BotCookiesBelow = 4;
        public const int BotChocolatesBelow = 2;

        /// <summary>
        /// The shop opens in the evening only when the cafe was not bought out and the week goes on: money spent on the
        /// day of the buyout or after the last day would be lost with the cafe.
        /// </summary>
        public static bool IsOpenTonight(bool boughtOut, bool weekOver) => !boughtOut && !weekOver;

        /// <summary>LotsPerEvening different lots drawn from the catalog by weight.</summary>
        public static ShopOffer Offer(ShopSettings settings, IRandom random)
        {
            var pool = new List<ShopLot>(settings.Catalog);
            var lots = new List<ShopLot>();
            for (var n = 0; n < settings.LotsPerEvening; n++)
            {
                var r = random.Value() * pool.Sum(l => l.Weight);
                var pick = pool[pool.Count - 1];
                foreach (var lot in pool)
                {
                    if (r < lot.Weight)
                    {
                        pick = lot;
                        break;
                    }

                    r -= lot.Weight;
                }

                pool.Remove(pick);
                lots.Add(pick);
            }

            return new ShopOffer(lots);
        }

        public static bool CanBuy(PlaceState place, ShopOffer offer, int index) =>
            !offer.Bought[index] && place.Wallet >= offer.Lots[index].Price;

        /// <summary>Pays from the wallet and adds the portions to the stock.</summary>
        public static void Buy(PlaceState place, ShopOffer offer, int index)
        {
            if (!CanBuy(place, offer, index)) throw new InvalidOperationException($"Lot {index} cannot be bought");
            var lot = offer.Lots[index];
            place.Wallet -= lot.Price;
            offer.Bought[index] = true;
            var stock = place.Stock;
            switch (lot.Kind)
            {
                case ShopLotKind.CoffeeJar: stock.Jars[lot.Index] += lot.Portions; break;
                case ShopLotKind.MilkCarton: stock.Milks[lot.Index] += lot.Portions; break;
                case ShopLotKind.Cookie: stock.Cookies += lot.Portions; break;
                case ShopLotKind.Chocolate: stock.Chocolates += lot.Portions; break;
                default: throw new ArgumentOutOfRangeException(nameof(lot.Kind), lot.Kind, null);
            }
        }

        /// <summary>The control of a lot slot on the shop screen.</summary>
        public static ControlId LotControl(int index) => ControlId.ShopLot0 + index;

        /// <summary>Lot index of a clicked control, or -1 when it is not a lot slot.</summary>
        public static int LotIndex(ControlId control)
        {
            var index = control - ControlId.ShopLot0;
            return index >= 0 && index < MaxLots ? index : -1;
        }

        /// <summary>
        /// The bot's next purchase: the cheapest affordable lot of a kind that runs low (BotCoffeeBelow…), or Close.
        /// Used by auto-play and the Balance Simulator, so both shop the same way.
        /// </summary>
        public static int BotChoice(PlaceState place, ShopOffer offer)
        {
            var best = Close;
            for (var i = 0; i < offer.Lots.Count; i++)
            {
                if (!CanBuy(place, offer, i) || !RunsLow(place.Stock, offer.Lots[i].Kind)) continue;
                if (best == Close || offer.Lots[i].Price < offer.Lots[best].Price) best = i;
            }

            return best;
        }

        private static bool RunsLow(PantryStock stock, ShopLotKind kind) => kind switch
        {
            ShopLotKind.CoffeeJar => stock.Jars.Sum() < BotCoffeeBelow,
            ShopLotKind.MilkCarton => stock.Milks.Sum() < BotMilkBelow,
            ShopLotKind.Cookie => stock.Cookies < BotCookiesBelow,
            ShopLotKind.Chocolate => stock.Chocolates < BotChocolatesBelow,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };
    }
}
