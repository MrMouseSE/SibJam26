using System;
using System.Linq;
using EquipmentScripts;
using NUnit.Framework;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.PantryScripts;
using StationScripts.SteamScripts;
using StationScripts.TampScripts;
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
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Кофемолка б/у", Piece = EquipmentPiece.Grinder, Tier = 1, Plus = 2f, Ease = 0.2f });
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Кофемолка новая", Piece = EquipmentPiece.Grinder, Tier = 2, Plus = 4f, Ease = 0.35f });
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Кофемолка проф.", Piece = EquipmentPiece.Grinder, Tier = 3, Plus = 5f, Multiplier = 1.1f, Ease = 0.5f });
            _d.Equipment.Items.Add(new EquipmentDescription { Name = "Темпер б/у", Piece = EquipmentPiece.Tamper, Tier = 1, Plus = 2f, Ease = 0.2f });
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
        public void Ease_OfTheInstalledPieceForItsStep_ZeroElsewhere()
        {
            var place = NewPlace();
            EquipmentMechanic.Install(_d.Equipment, place, GrinderNew);

            Assert.AreEqual(0.35f, EquipmentMechanic.Ease(_d.Equipment, place, StationId.Grind));
            Assert.AreEqual(0f, EquipmentMechanic.Ease(_d.Equipment, place, StationId.Tamp));
            Assert.AreEqual(0f, EquipmentMechanic.Ease(_d.Equipment, NewPlace(), StationId.Grind));
        }

        [Test]
        public void Eased_ZeroEase_SameNumbers_AndTheDataIsNotChanged()
        {
            var grind = new GrindSettings();
            var eased = GrindMechanic.Eased(grind, 0f);
            Assert.AreNotSame(grind, eased);
            Assert.AreEqual(grind.DosePerfect, eased.DosePerfect);
            Assert.AreEqual(grind.DoseRate, eased.DoseRate);

            GrindMechanic.Eased(grind, 0.5f);
            Assert.AreEqual(new GrindSettings().DosePerfect, grind.DosePerfect);
        }

        [Test]
        public void Grinder_ADoseALittleOff_GetsTheFullPlusOnlyWithIt()
        {
            var s = new GrindSettings();
            var dose = s.TargetDose + s.DosePerfect * 1.3f;

            var plain = GrindMechanic.Evaluate(s, 0.5f, 0.5f, dose).Lines[0].Plus;
            var eased = GrindMechanic.Evaluate(GrindMechanic.Eased(s, 0.35f), 0.5f, 0.5f, dose).Lines[0].Plus;

            Assert.Less(plain, s.MaxPlus);
            Assert.AreEqual(s.MaxPlus, eased, 1e-4f);
            Assert.Less(GrindMechanic.Eased(s, 0.35f).DoseRate, s.DoseRate, "the dose pours slower");
        }

        [Test]
        public void Tamper_ATiltThatChannels_DoesNotWithIt_SwingSlower()
        {
            var s = new TampSettings();
            var tilt = 1f - s.ChannelEvenness + 0.05f; // evenness just under ChannelEvenness

            Assert.IsTrue(TampMechanic.IsChannel(s, tilt));
            Assert.IsFalse(TampMechanic.IsChannel(TampMechanic.Eased(s, 0.35f), tilt));
            Assert.Greater(TampMechanic.Eased(s, 0.35f).SwingPeriod, s.SwingPeriod);
            Assert.AreEqual(s.GreenStart, TampMechanic.Eased(s, 0.35f).GreenStart, "the green zone is drawn on the gauge art");
        }

        [Test]
        public void Machine_AShotJustPastThePeak_IsInTheGreenWithIt()
        {
            var s = new ExtractSettings();
            var v = s.PeakEnd + 0.01f;

            CollectionAssert.DoesNotContain(ExtractMechanic.Evaluate(s, v, 1f).Tags, ExtractMechanic.PeakTag);
            CollectionAssert.Contains(ExtractMechanic.Evaluate(ExtractMechanic.Eased(s, 0.35f), v, 1f).Tags, ExtractMechanic.PeakTag);
            Assert.Greater(ExtractMechanic.Eased(s, 0.35f).MinWindowShare, s.MinWindowShare, "a bad grind narrows the zone less");
        }

        [Test]
        public void Pitcher_MilkADegreeUnderPerfect_IsPerfectWithIt_HeatsSlower()
        {
            var s = new SteamSettings();
            var temp = s.PerfectMin - 1f;

            Assert.Less(SteamMechanic.TempScore(s, temp), 1f);
            Assert.AreEqual(1f, SteamMechanic.TempScore(SteamMechanic.Eased(s, 0.5f), temp));
            Assert.Less(SteamMechanic.Eased(s, 0.5f).HeatRateMax, s.HeatRateMax);
        }

        [Test]
        public void Tooltip_Equipment_SaysThePlusTheEaseAndWhatStands()
        {
            var place = NewPlace();
            var lot = Lot(GrinderNew, 80);

            var text = ShopTooltip.Text(_d, _state, place, lot);
            StringAssert.Contains("Кофемолка новая", text);
            StringAssert.Contains("+4 к «Смолоть»", text);
            StringAssert.Contains("легче на 35%", text);
            StringAssert.DoesNotContain("Сейчас:", text);

            EquipmentMechanic.Install(_d.Equipment, place, GrinderUsed);
            StringAssert.Contains("Сейчас: Кофемолка б/у", ShopTooltip.Text(_d, _state, place, lot));
        }

        [Test]
        public void Tooltip_Ingredient_SaysPortionsAndStock()
        {
            _d.Pantry.Jars.Add(new CoffeeJarDescription { Name = "средняя обжарка", Plus = 3f });
            var place = NewPlace();
            var lot = new ShopLot { Name = "средняя", Kind = ShopLotKind.CoffeeJar, Index = 0, Portions = 6, Price = 70 };

            var text = ShopTooltip.Text(_d, _state, place, lot);

            StringAssert.Contains("6 порций", text);
            StringAssert.Contains("+3 к чеку", text);
            StringAssert.Contains("В запасе: 20", text);
        }

        [Test]
        public void Tooltip_EveryLotKindHasAText()
        {
            _d.Pantry.Jars.Add(new CoffeeJarDescription { Name = "j" });
            _d.Pantry.Milks.Add(new MilkDescription { Name = "m" });
            _d.Additives.Items.Add(new StationScripts.AdditiveScripts.AdditiveDescription { Name = "a", Plus = 2f });
            _d.AddToCup.Items.Add(new StationScripts.AddToCupScripts.CupIngredientDescription { Name = "c", Plus = 2f });
            var place = NewPlace();
            place.Stock.Additives.Add(3);
            place.Stock.CupIngredients.Add(2);

            foreach (ShopLotKind kind in Enum.GetValues(typeof(ShopLotKind)))
                Assert.IsNotEmpty(ShopTooltip.Text(_d, _state, place, new ShopLot { Name = "x", Kind = kind, Portions = 1 }), kind.ToString());
        }

        [Test]
        public void Unfolded_FromZeroToOne_WithASlightOvershoot()
        {
            Assert.AreEqual(0f, ShopViewMechanic.Unfolded(0f), 1e-5f);
            Assert.AreEqual(1f, ShopViewMechanic.Unfolded(1f), 1e-5f);
            Assert.Greater(Enumerable.Range(1, 99).Max(i => ShopViewMechanic.Unfolded(i / 100f)), 1f);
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
