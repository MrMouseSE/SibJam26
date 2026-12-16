using System;
using System.Collections.Generic;
using System.Linq;
using DifficultyScripts;
using EquipmentScripts;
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
        /// <summary>Slots of the drawn lots on the shop screen (CounterSceneBuilder builds this many).</summary>
        public const int MaxLots = 6;

        /// <summary>Slots of the base shelf on the shop screen (CounterSceneBuilder builds this many).</summary>
        public const int MaxShelf = 8;

        /// <summary>The choice "close the shop, open the next shift".</summary>
        public const int Close = -1;

        // The bot (auto-play, Balance Simulator) restocks a kind when its portions fall below these.
        public const int BotCoffeeBelow = 12;
        public const int BotMilkBelow = 8;
        public const int BotCookiesBelow = 4;
        public const int BotChocolatesBelow = 2;
        public const int BotAdditiveBelow = 3;
        public const int BotCupIngredientBelow = 4;

        /// <summary>
        /// The shop opens in the evening only when the cafe was not bought out and the week goes on: money spent on the
        /// day of the buyout or after the last day would be lost with the cafe.
        /// </summary>
        public static bool IsOpenTonight(bool boughtOut, bool weekOver) => !boughtOut && !weekOver;

        /// <summary>A lot's chance in the evening offer: the catalog weight; top-tier equipment — the difficulty lever's, if on.</summary>
        public static float Weight(ShopLot lot, EquipmentSettings equipment, PlaceDifficulty difficulty)
        {
            if (lot.Kind != ShopLotKind.Equipment || difficulty.TopTierEquipmentWeight == null) return lot.Weight;
            var top = equipment.Items.Max(i => i.Tier);
            return equipment.Items[lot.Index].Tier == top ? difficulty.TopTierEquipmentWeight.Value : lot.Weight;
        }

        /// <summary>
        /// LotsPerEvening different lots drawn by weight from the catalog off the shelf (Weight: the cafe's difficulty may
        /// change it), then the whole base shelf; onSale, if given, keeps only the lots that may be sold tonight (OnSale).
        /// </summary>
        public static ShopOffer Offer(ShopSettings settings, EquipmentSettings equipment, PlaceDifficulty difficulty, IRandom random,
            Func<ShopLot, bool> onSale = null)
        {
            var pool = settings.Catalog.Where(l => !l.Shelf && (onSale == null || onSale(l))).ToList();
            var lots = new List<ShopLot>();
            for (var n = 0; n < settings.LotsPerEvening; n++)
            {
                var r = random.Value() * pool.Sum(l => Weight(l, equipment, difficulty));
                var pick = pool[pool.Count - 1];
                foreach (var lot in pool)
                {
                    var weight = Weight(lot, equipment, difficulty);
                    if (r < weight)
                    {
                        pick = lot;
                        break;
                    }

                    r -= weight;
                }

                pool.Remove(pick);
                lots.Add(pick);
            }

            return new ShopOffer(lots, settings.Catalog.Where(l => l.Shelf && (onSale == null || onSale(l))).ToList());
        }

        /// <summary>
        /// A cup ingredient is sold only while an open recipe of the run uses it: the stock is new every week, so ice cream
        /// bought before the glace opens would only be lost. The rest is always on sale.
        /// </summary>
        public static Func<ShopLot, bool> OnSale(RunDescription d, RunState run) => lot =>
            lot.Kind != ShopLotKind.CupIngredient || UsesIngredient(d, run, lot.Index);

        private static bool UsesIngredient(RunDescription d, RunState run, int ingredient) =>
            StationScripts.AddToCupScripts.AddToCupMechanic.UsesIngredient(d, run, ingredient);

        /// <summary>Tonight's price: cards and card file slots get dearer with every one bought over the run.</summary>
        public static int Price(ShopLot lot, RunState run) => lot.Kind switch
        {
            ShopLotKind.GuestCard => lot.Price + lot.PriceStep * run.CardsBought,
            ShopLotKind.CardFileSlot => lot.Price + lot.PriceStep * run.CapBought,
            _ => lot.Price
        };

        /// <summary>
        /// A card needs room in the card file; a slot, a card file below RegularsSettings.MaxCap; equipment, a higher tier
        /// than the cafe has.
        /// </summary>
        public static bool HasRoomFor(RunDescription d, RunState run, PlaceState place, ShopLot lot) => lot.Kind switch
        {
            ShopLotKind.GuestCard => RegularsMechanic.HasRoom(run),
            ShopLotKind.CardFileSlot => run.RegularsCap < d.Regulars.MaxCap,
            ShopLotKind.Equipment => EquipmentMechanic.IsUpgrade(d.Equipment, place, lot.Index),
            _ => true
        };

        /// <summary>Why a lot cannot be bought though there is money: the shop slot shows it instead of the price.</summary>
        public static string NoRoomText(ShopLot lot) => lot.Kind == ShopLotKind.Equipment ? "уже есть" : "нет места";

        public static bool CanBuy(RunDescription d, RunState run, PlaceState place, ShopOffer offer, int index) =>
            (offer.IsShelf(index) || !offer.Bought[index]) && place.Wallet >= Price(offer.Lots[index], run) && HasRoomFor(d, run, place, offer.Lots[index]);

        /// <summary>Pays from the wallet; adds the portions to the stock, a blank card or a card file slot to the run.</summary>
        public static void Buy(RunDescription d, RunState run, PlaceState place, ShopOffer offer, int index)
        {
            if (!CanBuy(d, run, place, offer, index)) throw new InvalidOperationException($"Lot {index} cannot be bought");
            var lot = offer.Lots[index];
            place.Wallet -= Price(lot, run);
            if (!offer.IsShelf(index)) offer.Bought[index] = true;
            var stock = place.Stock;
            switch (lot.Kind)
            {
                case ShopLotKind.CoffeeJar: stock.Jars[lot.Index] += lot.Portions; break;
                case ShopLotKind.MilkCarton: stock.Milks[lot.Index] += lot.Portions; break;
                case ShopLotKind.Cookie: stock.Cookies += lot.Portions; break;
                case ShopLotKind.Chocolate: stock.Chocolates += lot.Portions; break;
                case ShopLotKind.Additive: stock.Additives[lot.Index] += lot.Portions; break;
                case ShopLotKind.CupIngredient: stock.CupIngredients[lot.Index] += lot.Portions; break;
                case ShopLotKind.GuestCard:
                    run.BlankCards++;
                    run.CardsBought++;
                    break;
                case ShopLotKind.CardFileSlot:
                    run.RegularsCap++;
                    run.CapBought++;
                    break;
                case ShopLotKind.Equipment: EquipmentMechanic.Install(d.Equipment, place, lot.Index); break;
                default: throw new ArgumentOutOfRangeException(nameof(lot.Kind), lot.Kind, null);
            }
        }

        /// <summary>Portions for the stock (coffee, milk, compliments, additives), not a card, a slot or equipment.</summary>
        public static bool IsIngredient(ShopLot lot) =>
            lot.Kind is not (ShopLotKind.GuestCard or ShopLotKind.CardFileSlot or ShopLotKind.Equipment);

        /// <summary>The control of a slot of the drawn lots on the shop screen.</summary>
        public static ControlId LotControl(int slot) => ControlId.ShopLot0 + slot;

        /// <summary>The control of a slot of the base shelf on the shop screen.</summary>
        public static ControlId ShelfControl(int slot) => ControlId.ShopShelf0 + slot;

        /// <summary>Tonight's lot index of a clicked control, or -1 when it is not a slot of a lot on sale tonight.</summary>
        public static int LotIndex(ShopOffer offer, ControlId control)
        {
            var lot = control - ControlId.ShopLot0;
            if (lot >= 0 && lot < MaxLots) return lot < offer.Drawn ? lot : -1;
            var shelf = control - ControlId.ShopShelf0;
            return shelf >= 0 && shelf < MaxShelf && shelf < offer.ShelfCount ? offer.Drawn + shelf : -1;
        }

        /// <summary>
        /// The bot's next purchase: the cheapest affordable lot of a kind it needs (an ingredient that runs low, a blank card
        /// when it has none, a slot when the card file is full, an upgrade of equipment), ingredients first; or Close.
        /// Used by auto-play and the Balance Simulator, so both shop the same way; the simulator turns equipment off to
        /// compare (buysEquipment).
        /// </summary>
        public static int BotChoice(RunDescription d, RunState run, PlaceState place, ShopOffer offer, bool buysEquipment = true)
        {
            var best = Close;
            var bestIngredient = false;
            for (var i = 0; i < offer.Lots.Count; i++)
            {
                var lot = offer.Lots[i];
                if (!CanBuy(d, run, place, offer, i) || !BotNeeds(d, run, place.Stock, lot)) continue;
                if (lot.Kind == ShopLotKind.Equipment && !buysEquipment) continue;
                var ingredient = IsIngredient(lot);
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
        /// The bot buys a card, a card file slot or equipment only if the wallet stays on pace for the buyout by the end of
        /// the week: card prices grow over the run, a failed week rolls the card file back and takes the equipment away,
        /// so buying regardless of the pace spends every retry on the same things.
        /// </summary>
        public static bool BotOnPace(RunDescription d, PlaceState place, int price) =>
            place.Wallet - price >= (float)place.BuyoutPrice * place.Day / d.DaysPerWeek;

        private static bool BotNeeds(RunDescription d, RunState run, PantryStock stock, ShopLot lot) => lot.Kind switch
        {
            ShopLotKind.CoffeeJar => stock.Jars.Sum() < BotCoffeeBelow,
            ShopLotKind.MilkCarton => stock.Milks.Sum() < BotMilkBelow,
            ShopLotKind.Cookie => stock.Cookies < BotCookiesBelow,
            ShopLotKind.Chocolate => stock.Chocolates < BotChocolatesBelow,
            ShopLotKind.Additive => stock.Additives[lot.Index] < BotAdditiveBelow,
            ShopLotKind.CupIngredient => stock.CupIngredients[lot.Index] < BotCupIngredientBelow && UsesIngredient(d, run, lot.Index),
            ShopLotKind.GuestCard => run.BlankCards == 0,
            ShopLotKind.CardFileSlot => !RegularsMechanic.HasRoom(run) && run.BlankCards == 0,
            ShopLotKind.Equipment => true, // CanBuy: only an upgrade
            _ => throw new ArgumentOutOfRangeException(nameof(lot.Kind), lot.Kind, null)
        };
    }
}
