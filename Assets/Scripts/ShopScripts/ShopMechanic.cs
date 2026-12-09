using System;
using System.Collections.Generic;
using System.Linq;
using PointerScripts;
using RegularsScripts;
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
        public const int BotAdditiveBelow = 3;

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

        /// <summary>Tonight's price: cards and card file slots get dearer with every one bought over the run.</summary>
        public static int Price(ShopLot lot, RunState run) => lot.Kind switch
        {
            ShopLotKind.GuestCard => lot.Price + lot.PriceStep * run.CardsBought,
            ShopLotKind.CardFileSlot => lot.Price + lot.PriceStep * run.CapBought,
            _ => lot.Price
        };

        /// <summary>A card needs room in the card file; a slot, a card file below RegularsSettings.MaxCap.</summary>
        public static bool HasRoomFor(RunDescription d, RunState run, ShopLot lot) => lot.Kind switch
        {
            ShopLotKind.GuestCard => RegularsMechanic.HasRoom(run),
            ShopLotKind.CardFileSlot => run.RegularsCap < d.Regulars.MaxCap,
            _ => true
        };

        public static bool CanBuy(RunDescription d, RunState run, PlaceState place, ShopOffer offer, int index) =>
            !offer.Bought[index] && place.Wallet >= Price(offer.Lots[index], run) && HasRoomFor(d, run, offer.Lots[index]);

        /// <summary>Pays from the wallet; adds the portions to the stock, a blank card or a card file slot to the run.</summary>
        public static void Buy(RunDescription d, RunState run, PlaceState place, ShopOffer offer, int index)
        {
            if (!CanBuy(d, run, place, offer, index)) throw new InvalidOperationException($"Lot {index} cannot be bought");
            var lot = offer.Lots[index];
            place.Wallet -= Price(lot, run);
            offer.Bought[index] = true;
            var stock = place.Stock;
            switch (lot.Kind)
            {
                case ShopLotKind.CoffeeJar: stock.Jars[lot.Index] += lot.Portions; break;
                case ShopLotKind.MilkCarton: stock.Milks[lot.Index] += lot.Portions; break;
                case ShopLotKind.Cookie: stock.Cookies += lot.Portions; break;
                case ShopLotKind.Chocolate: stock.Chocolates += lot.Portions; break;
                case ShopLotKind.Additive: stock.Additives[lot.Index] += lot.Portions; break;
                case ShopLotKind.GuestCard:
                    run.BlankCards++;
                    run.CardsBought++;
                    break;
                case ShopLotKind.CardFileSlot:
                    run.RegularsCap++;
                    run.CapBought++;
                    break;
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
        /// The bot's next purchase: the cheapest affordable lot of a kind it needs (an ingredient that runs low, a blank card
        /// when it has none, a slot when the card file is full), ingredients first; or Close.
        /// Used by auto-play and the Balance Simulator, so both shop the same way.
        /// </summary>
        public static int BotChoice(RunDescription d, RunState run, PlaceState place, ShopOffer offer)
        {
            var best = Close;
            var bestIngredient = false;
            for (var i = 0; i < offer.Lots.Count; i++)
            {
                var lot = offer.Lots[i];
                if (!CanBuy(d, run, place, offer, i) || !BotNeeds(run, place.Stock, lot)) continue;
                var ingredient = lot.Kind is not (ShopLotKind.GuestCard or ShopLotKind.CardFileSlot);
                if (!ingredient && !BotOnPace(d, place, Price(lot, run))) continue;
                if (best == Close || ingredient && !bestIngredient ||
                    ingredient == bestIngredient && Price(lot, run) < Price(offer.Lots[best], run))
                {
                    best = i;
                    bestIngredient = ingredient;
                }
            }

            return best;
        }

        /// <summary>
        /// The bot buys a card or a card file slot only if the wallet stays on pace for the buyout by the end of the week:
        /// their price grows over the run, and a failed week rolls the card file back, so buying regardless of the pace
        /// spends every retry on the same cards.
        /// </summary>
        public static bool BotOnPace(RunDescription d, PlaceState place, int price) =>
            place.Wallet - price >= (float)place.BuyoutPrice * place.Day / d.DaysPerWeek;

        private static bool BotNeeds(RunState run, PantryStock stock, ShopLot lot) => lot.Kind switch
        {
            ShopLotKind.CoffeeJar => stock.Jars.Sum() < BotCoffeeBelow,
            ShopLotKind.MilkCarton => stock.Milks.Sum() < BotMilkBelow,
            ShopLotKind.Cookie => stock.Cookies < BotCookiesBelow,
            ShopLotKind.Chocolate => stock.Chocolates < BotChocolatesBelow,
            ShopLotKind.Additive => stock.Additives[lot.Index] < BotAdditiveBelow,
            ShopLotKind.GuestCard => run.BlankCards == 0,
            ShopLotKind.CardFileSlot => !RegularsMechanic.HasRoom(run) && run.BlankCards == 0,
            _ => throw new ArgumentOutOfRangeException(nameof(lot.Kind), lot.Kind, null)
        };
    }
}
