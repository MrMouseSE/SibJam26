using System;
using System.Linq;
using DifficultyScripts;
using EquipmentScripts;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using ShopScripts;

namespace Tests.EditMode
{
    /// <summary>The evening shop: the offer from the week random, buying, the bot's choice, when the shop opens.</summary>
    public class ShopTests
    {
        private RunDescription _d;
        private RunState _state;

        [SetUp]
        public void SetUp()
        {
            _d = UnityEngine.ScriptableObject.CreateInstance<RunDescription>();
            _state = new RunState { BlankCards = 1 }; // the bot does not want a card: tests of ingredients stay as they were
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_d);

        private static PlaceState NewPlace(int wallet = 100)
        {
            var place = new PlaceState(0, 42, 500) { Wallet = wallet };
            place.Stock.Jars.AddRange(new[] { 0, 0, 0 });
            place.Stock.Milks.AddRange(new[] { 0, 0, 0, 0 });
            return place;
        }

        [Test]
        public void Offer_SameSeed_SameDistinctLots()
        {
            var settings = new ShopSettings();

            var a = ShopMechanic.Offer(settings, new EquipmentSettings(), new PlaceDifficulty(), new SeededRandom(7));
            var b = ShopMechanic.Offer(settings, new EquipmentSettings(), new PlaceDifficulty(), new SeededRandom(7));

            Assert.AreEqual(settings.LotsPerEvening, a.Lots.Count);
            CollectionAssert.AreEqual(a.Lots, b.Lots);
            Assert.AreEqual(a.Lots.Count, a.Lots.Distinct().Count());
            Assert.IsTrue(a.Bought.All(x => !x));
        }

        [Test]
        public void Offer_WholeCatalog_TakesEveryLotOnce()
        {
            var settings = new ShopSettings();
            settings.LotsPerEvening = settings.Catalog.Count;

            var offer = ShopMechanic.Offer(settings, new EquipmentSettings(), new PlaceDifficulty(), new SeededRandom(3));

            CollectionAssert.AreEquivalent(settings.Catalog, offer.Lots);
        }

        [Test]
        public void Buy_PaysAndAddsPortionsToThatItem()
        {
            var place = NewPlace(100);
            var milk = new ShopLot { Kind = ShopLotKind.MilkCarton, Index = 2, Portions = 4, Price = 36 };
            var offer = new ShopOffer(new[] { milk }.ToList());

            ShopMechanic.Buy(_d, _state, place, offer, 0);

            Assert.AreEqual(64, place.Wallet);
            CollectionAssert.AreEqual(new[] { 0, 0, 4, 0 }, place.Stock.Milks);
            Assert.IsTrue(offer.Bought[0]);
            Assert.IsFalse(ShopMechanic.CanBuy(_d, _state, place, offer, 0), "a lot is sold once per evening");
        }

        [Test]
        public void Buy_TooDearOrSold_Throws()
        {
            var place = NewPlace(10);
            var offer = new ShopOffer(new[] { new ShopLot { Kind = ShopLotKind.Cookie, Portions = 6, Price = 15 } }.ToList());

            Assert.IsFalse(ShopMechanic.CanBuy(_d, _state, place, offer, 0));
            Assert.Throws<InvalidOperationException>(() => ShopMechanic.Buy(_d, _state, place, offer, 0));
            Assert.AreEqual(10, place.Wallet);
            Assert.AreEqual(0, place.Stock.Cookies);
        }

        [Test]
        public void BotChoice_CheapestLotOfWhatRunsLow_ThenClose()
        {
            var place = NewPlace(100);
            place.Stock.Jars[0] = ShopMechanic.BotCoffeeBelow; // coffee is enough
            var offer = new ShopOffer(new[]
            {
                new ShopLot { Kind = ShopLotKind.CoffeeJar, Index = 0, Portions = 6, Price = 10 },
                new ShopLot { Kind = ShopLotKind.MilkCarton, Index = 0, Portions = 4, Price = 30 },
                new ShopLot { Kind = ShopLotKind.MilkCarton, Index = 1, Portions = 4, Price = 24 },
            }.ToList());

            Assert.AreEqual(2, ShopMechanic.BotChoice(_d, _state, place, offer));
            ShopMechanic.Buy(_d, _state, place, offer, 2);
            Assert.AreEqual(1, ShopMechanic.BotChoice(_d, _state, place, offer), "4 milk portions are still below the threshold");
            ShopMechanic.Buy(_d, _state, place, offer, 1);
            Assert.AreEqual(ShopMechanic.Close, ShopMechanic.BotChoice(_d, _state, place, offer));
        }

        [Test]
        public void BotChoice_NothingAffordable_Closes()
        {
            var place = NewPlace(5);
            var offer = new ShopOffer(new[] { new ShopLot { Kind = ShopLotKind.CoffeeJar, Portions = 6, Price = 40 } }.ToList());

            Assert.AreEqual(ShopMechanic.Close, ShopMechanic.BotChoice(_d, _state, place, offer));
        }

        [Test]
        public void IsOpenTonight_OnlyWhenNotBoughtOutAndWeekGoesOn()
        {
            Assert.IsTrue(ShopMechanic.IsOpenTonight(false, false));
            Assert.IsFalse(ShopMechanic.IsOpenTonight(true, false));
            Assert.IsFalse(ShopMechanic.IsOpenTonight(false, true));
        }

        [Test]
        public void LotControl_RoundTripsAndOtherControlsAreNotLots()
        {
            for (var i = 0; i < ShopMechanic.MaxLots; i++)
                Assert.AreEqual(i, ShopMechanic.LotIndex(ShopMechanic.LotControl(i)));
            Assert.AreEqual(-1, ShopMechanic.LotIndex(ControlId.ShopClose));
            Assert.AreEqual(-1, ShopMechanic.LotIndex(ControlId.GrindButton));
        }
    }
}
