using System;
using System.Linq;
using EquipmentScripts;
using NUnit.Framework;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.TrashScripts;

namespace Tests.EditMode
{
    /// <summary>Equipment of the cafe (Docs/GameDesign.md, «Оборудование»): tiers, the step lines, the shop, the bot.</summary>
    public class EquipmentTests
    {
        private RunDescription _d;
        private RunState _state;

        private const int GrinderUsed = 0, GrinderNew = 1, GrinderPro = 2, TamperUsed = 3;

        [SetUp]
        public void SetUp()
        {
            _d = UnityEngine.ScriptableObject.CreateInstance<RunDescription>();
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Кофемолка б/у", Piece = EquipmentPiece.Grinder, Tier = 1, Plus = 2f });
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Кофемолка новая", Piece = EquipmentPiece.Grinder, Tier = 2, Plus = 4f });
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Кофемолка проф.", Piece = EquipmentPiece.Grinder, Tier = 3, Plus = 5f, Multiplier = 1.1f });
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Темпер б/у", Piece = EquipmentPiece.Tamper, Tier = 1, Plus = 2f });
            _state = new RunState { BlankCards = 1 }; // the bot does not want a card
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_d);

        private static PlaceState NewPlace(int wallet = 1000)
        {
            var place = new PlaceState(0, 42, 500) { Wallet = wallet };
            place.Stock.Jars.AddRange(new[] { 20, 20, 20 });
            place.Stock.Milks.AddRange(new[] { 10, 10, 10, 10 });
            place.Stock.Cookies = 10;
            place.Stock.Chocolates = 10;
            return place;
        }

        private static ShopLot Lot(int index, int price) =>
            new() { Name = "lot " + index, Kind = ShopLotKind.Equipment, Index = index, Price = price };

        private static ShopOffer Offer(params ShopLot[] lots) => new(lots.ToList());

        [Test]
        public void AddTo_InstalledPiece_AddsItsPlusToItsStepOnly()
        {
            var place = NewPlace();
            EquipmentMechanic.Install(_d.Equipment, place, GrinderUsed);

            var grind = new StationResult();
            EquipmentMechanic.AddTo(grind, _d.Equipment, place, StationId.Grind);
            var tamp = new StationResult();
            EquipmentMechanic.AddTo(tamp, _d.Equipment, place, StationId.Tamp);

            Assert.AreEqual(1, grind.Lines.Count);
            Assert.AreEqual("Кофемолка б/у", grind.Lines[0].Label);
            Assert.AreEqual(2f, grind.Lines[0].Plus);
            Assert.IsEmpty(tamp.Lines, "the tamper step has the cafe's own tamper");
        }

        [Test]
        public void AddTo_NothingBought_NoLines()
        {
            var result = new StationResult();

            foreach (StationId step in Enum.GetValues(typeof(StationId)))
                EquipmentMechanic.AddTo(result, _d.Equipment, NewPlace(), step);

            Assert.IsEmpty(result.Lines);
        }

        [Test]
        public void AddTo_ProTier_AddsThePlusAndTheMultiplier()
        {
            var place = NewPlace();
            EquipmentMechanic.Install(_d.Equipment, place, GrinderPro);
            var result = new StationResult();

            EquipmentMechanic.AddTo(result, _d.Equipment, place, StationId.Grind);

            Assert.AreEqual(5f, result.Lines.Sum(l => l.Plus));
            Assert.AreEqual(1.1f, result.Lines.Aggregate(1f, (m, l) => m * l.Multiplier), 1e-5f);
        }

        [Test]
        public void StepOf_EveryPieceServesAnEspressoOrMilkStep()
        {
            Assert.AreEqual(StationId.Grind, EquipmentMechanic.StepOf(EquipmentPiece.Grinder));
            Assert.AreEqual(StationId.Extract, EquipmentMechanic.StepOf(EquipmentPiece.Machine));
            Assert.AreEqual(StationId.Tamp, EquipmentMechanic.StepOf(EquipmentPiece.Tamper));
            Assert.AreEqual(StationId.Steam, EquipmentMechanic.StepOf(EquipmentPiece.Pitcher));
        }

        [Test]
        public void Install_OnlyAHigherTierReplacesThePiece()
        {
            var place = NewPlace();

            EquipmentMechanic.Install(_d.Equipment, place, GrinderNew);

            Assert.AreEqual(2, EquipmentMechanic.Tier(_d.Equipment, place, EquipmentPiece.Grinder));
            Assert.IsFalse(EquipmentMechanic.IsUpgrade(_d.Equipment, place, GrinderUsed));
            Assert.IsFalse(EquipmentMechanic.IsUpgrade(_d.Equipment, place, GrinderNew));
            Assert.IsTrue(EquipmentMechanic.IsUpgrade(_d.Equipment, place, GrinderPro));
            Assert.IsTrue(EquipmentMechanic.IsUpgrade(_d.Equipment, place, TamperUsed), "another piece");
            Assert.Throws<InvalidOperationException>(() => EquipmentMechanic.Install(_d.Equipment, place, GrinderUsed));

            EquipmentMechanic.Install(_d.Equipment, place, GrinderPro);
            Assert.AreEqual(GrinderPro, EquipmentMechanic.Installed(place, EquipmentPiece.Grinder));
        }

        [Test]
        public void NewWeek_StartsWithTheCafesOwnEquipment()
        {
            var place = NewPlace();
            EquipmentMechanic.Install(_d.Equipment, place, GrinderUsed);

            var nextWeek = new PlaceState(0, 43, 500); // a retry or the next cafe: a new PlaceState

            Assert.AreEqual(EquipmentMechanic.None, EquipmentMechanic.Installed(nextWeek, EquipmentPiece.Grinder));
        }

        [Test]
        public void Trash_TheGrounds_TakesTheGrinderLineAway()
        {
            var place = NewPlace();
            EquipmentMechanic.Install(_d.Equipment, place, GrinderUsed);
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Эспрессо", BasePrice = 20,
                Steps = { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.Serve }
            });
            var take = new StationResult();
            take.Values[DrinkValues.GrindTarget] = 0.5f;
            drink.Apply(StationId.TakeCoffee, take);
            var grind = new StationResult();
            grind.Lines.Add(ReceiptLine.Add("Смолоть", 3f));
            EquipmentMechanic.AddTo(grind, _d.Equipment, place, StationId.Grind);
            drink.Apply(StationId.Grind, grind);
            Assert.IsTrue(drink.Receipt.Lines.Any(l => l.Label == "Кофемолка б/у"));

            drink.Apply(StationId.TrashGrounds, TrashMechanic.Throw(StationId.TrashGrounds, drink, 1));

            Assert.IsFalse(drink.Receipt.Lines.Any(l => l.Label == "Кофемолка б/у"));
        }

        [Test]
        public void Shop_Buy_InstallsThePiece_TheSameTierThenIsNotForSale()
        {
            var place = NewPlace(500);
            var offer = Offer(Lot(GrinderNew, 140), Lot(GrinderUsed, 60), Lot(GrinderPro, 280));

            ShopMechanic.Buy(_d, _state, place, offer, 0);

            Assert.AreEqual(360, place.Wallet);
            Assert.AreEqual(GrinderNew, EquipmentMechanic.Installed(place, EquipmentPiece.Grinder));
            Assert.IsFalse(ShopMechanic.CanBuy(_d, _state, place, offer, 1), "a lower tier is not an upgrade");
            Assert.IsFalse(ShopMechanic.HasRoomFor(_d, _state, place, offer.Lots[1]));
            Assert.AreEqual("уже есть", ShopMechanic.NoRoomText(offer.Lots[1]));
            Assert.IsTrue(ShopMechanic.CanBuy(_d, _state, place, offer, 2));
        }

        [Test]
        public void BotChoice_BuysAnUpgradeOnPace_NotWhenEquipmentIsOff()
        {
            var place = NewPlace(100);
            var offer = Offer(Lot(GrinderUsed, 60), Lot(TamperUsed, 40));

            Assert.AreEqual(1, ShopMechanic.BotChoice(_d, _state, place, offer), "the cheapest upgrade");
            Assert.AreEqual(ShopMechanic.Close, ShopMechanic.BotChoice(_d, _state, place, offer, buysEquipment: false));
        }

        [Test]
        public void BotChoice_EquipmentThatBreaksTheBuyoutPace_Skipped()
        {
            var place = NewPlace(300);
            place.Day = 3; // pace: 500 * 3 / 5 = 300 in the wallet already
            var offer = Offer(Lot(TamperUsed, 40));

            Assert.AreEqual(ShopMechanic.Close, ShopMechanic.BotChoice(_d, _state, place, offer));
        }

        [Test]
        public void Describe_StarsByTier_InPieceOrder()
        {
            var place = NewPlace();
            EquipmentMechanic.Install(_d.Equipment, place, TamperUsed);
            EquipmentMechanic.Install(_d.Equipment, place, GrinderNew);

            Assert.AreEqual("кофемолка ★★ · темпер ★", EquipmentMechanic.Describe(_d.Equipment, place));
            Assert.AreEqual("", EquipmentMechanic.Describe(_d.Equipment, NewPlace()));
        }
    }
}
