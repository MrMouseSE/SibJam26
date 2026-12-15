using System.Linq;
using DifficultyScripts;
using EquipmentScripts;
using HypeScripts;
using NUnit.Framework;
using QueueScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using UnityEngine;

namespace Tests.EditMode
{
    /// <summary>The difficulty curve: the overall curve, offsets, lever values and how the cafe uses them.</summary>
    public class DifficultyTests
    {
        private RunDescription _run;

        [SetUp]
        public void SetUp()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            for (var i = 0; i < 20; i++) _run.Places.Add(new PlaceInfo { Name = $"P{i}", BuyoutPrice = 545 + 62 * i });
            _run.Difficulty.Overall = AnimationCurve.Linear(1f, 0f, 20f, 1f);
            _run.Hype.Bands.Add(new HypeBand { Name = "Норма", MinHype = 0f, PayMultiplier = 1f, ArrivalsPerTick = 0f, StartExpectation = 10f });
            _run.Guests.Add(new GuestTypeInfo { Name = "Тест", Patience = 10, Sprites = { "A" } });
            _run.Menu.Add(new DrinkRecipe { Name = "Espresso", BasePrice = 10, Steps = { StationId.Serve } });
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_run);

        private DifficultyLeverSettings Lever(DifficultyLever lever, float easy, float hard)
        {
            var l = new DifficultyLeverSettings { Lever = lever, Easy = easy, Hard = hard };
            _run.Difficulty.Levers.Add(l);
            return l;
        }

        [Test]
        public void Overall_RunsAlongTheCafes_FirstIsZeroLastIsOne()
        {
            Assert.AreEqual(0f, DifficultyMechanic.Overall(_run.Difficulty, 0), 1e-4f);
            Assert.AreEqual(1f, DifficultyMechanic.Overall(_run.Difficulty, 19), 1e-4f);
            Assert.AreEqual(9f / 19f, DifficultyMechanic.Overall(_run.Difficulty, 9), 1e-4f);
        }

        [Test]
        public void Offset_AddsToTheOverallCurve_AndTheLevelStaysIn01()
        {
            var l = Lever(DifficultyLever.Patience, 1f, 0.5f);
            l.Offset = AnimationCurve.Constant(1f, 20f, 0.3f);

            Assert.AreEqual(0.3f, DifficultyMechanic.Level(_run.Difficulty, l, 0), 1e-4f);
            Assert.AreEqual(1f, DifficultyMechanic.Level(_run.Difficulty, l, 19), 1e-4f, "0.3 above 1 is clamped");
            l.Offset = AnimationCurve.Constant(1f, 20f, -0.5f);
            Assert.AreEqual(0f, DifficultyMechanic.Level(_run.Difficulty, l, 0), 1e-4f, "below 0 is clamped");
        }

        [Test]
        public void NoOffsetKeys_FollowsTheOverallCurve()
        {
            var l = Lever(DifficultyLever.GuestFlow, 1f, 2f);
            Assert.AreEqual(DifficultyMechanic.Overall(_run.Difficulty, 9), DifficultyMechanic.Level(_run.Difficulty, l, 9), 1e-5f);
            Assert.AreEqual(1f + 9f / 19f, DifficultyMechanic.Value(_run.Difficulty, l, 9), 1e-4f);
        }

        [Test]
        public void BuyoutLever_OnALinearCurve_RepeatsTheOldPrices()
        {
            Lever(DifficultyLever.BuyoutPrice, 545f, 1723f);
            for (var i = 0; i < 20; i++)
                Assert.AreEqual(545 + 62 * i, DifficultyMechanic.For(_run, i).BuyoutPrice, $"cafe {i + 1}");
        }

        [Test]
        public void DisabledOrMissingLever_KeepsTheBaseData()
        {
            var l = Lever(DifficultyLever.BuyoutPrice, 100f, 200f);
            l.Enabled = false;
            var d = DifficultyMechanic.For(_run, 5);

            Assert.AreEqual(545 + 62 * 5, d.BuyoutPrice);
            Assert.AreEqual(1f, d.GuestFlow);
            Assert.AreEqual(1f, d.Patience);
            Assert.AreEqual(0f, d.WindowEase);
            Assert.IsNull(d.TopTierEquipmentWeight);
        }

        [Test]
        public void WeekStart_TakesTheBuyoutAndTheLeversOfTheCafe()
        {
            Lever(DifficultyLever.BuyoutPrice, 500f, 1900f);
            Lever(DifficultyLever.Patience, 1.2f, 0.8f);
            var store = new RunSaveStore(System.IO.Path.Combine(Application.temporaryCachePath, "difficulty_test_run.json"));
            store.Delete(); // a leftover copy (.bak) of an earlier run would load instead of a new run
            var mech = new RunMechanic(_run, store, new FixedSeeds());
            mech.LoadOrNew();
            mech.Run.PlaceIndex = 19;
            mech.StartWeek();
            store.Delete();

            Assert.AreEqual(1900, mech.Place.BuyoutPrice);
            Assert.AreEqual(0.8f, mech.Place.Difficulty.Patience, 1e-4f);
        }

        [Test]
        public void Queue_GuestsOfAHardCafe_AreLessPatientAndExpectMore()
        {
            var hype = new HypeMechanic(_run.Hype);
            var queue = new QueueMechanic(_run, hype, () => new RunState { Recipes = { 0 } });
            var place = new PlaceState(0, 1, 100)
            {
                Difficulty = new PlaceDifficulty { Patience = 0.75f, Expectation = 1.5f }
            };
            var guest = queue.Arrive(new DayState(40), place);

            Assert.AreEqual(8, guest.Patience, "10 × 0.75 = 7.5 rounds to 8");
            Assert.AreEqual(15f, guest.Expectation, 1e-4f);
        }

        [Test]
        public void Queue_GuestFlow_MultipliesArrivals()
        {
            _run.Hype.Bands[0].ArrivalsPerTick = 1f;
            _run.Guests[0].Sprites.Add("B"); // two people: one person is never in the cafe twice (audit 2026-12-15 § 6)
            var queue = new QueueMechanic(_run, new HypeMechanic(_run.Hype), () => new RunState { Recipes = { 0 } });
            var place = new PlaceState(0, 1, 100) { Difficulty = new PlaceDifficulty { GuestFlow = 2f } };
            var day = new DayState(40);
            queue.Tick(day, place);
            Assert.AreEqual(2, day.Queue.Count, "1 per tick × 2");
        }

        [Test]
        public void ShopWeight_TopTierLever_ReplacesOnlyTheTopTierWeight()
        {
            var equipment = new EquipmentSettings();
            equipment.Items.Add(new EquipmentDescription { Name = "б/у", Tier = 1 });
            equipment.Items.Add(new EquipmentDescription { Name = "проф.", Tier = 3 });
            var used = new ShopLot { Kind = ShopLotKind.Equipment, Index = 0, Weight = 0.1f };
            var pro = new ShopLot { Kind = ShopLotKind.Equipment, Index = 1, Weight = 0.1f };
            var jar = new ShopLot { Kind = ShopLotKind.CoffeeJar, Weight = 1f };
            var hard = new PlaceDifficulty { TopTierEquipmentWeight = 0.02f };

            Assert.AreEqual(0.02f, ShopMechanic.Weight(pro, equipment, hard), 1e-6f);
            Assert.AreEqual(0.1f, ShopMechanic.Weight(used, equipment, hard), 1e-6f);
            Assert.AreEqual(1f, ShopMechanic.Weight(jar, equipment, hard), 1e-6f);
            Assert.AreEqual(0.1f, ShopMechanic.Weight(pro, equipment, new PlaceDifficulty()), 1e-6f, "lever off: the catalog weight");
        }

        [Test]
        public void ShopOffer_ZeroTopTierWeight_NeverOffersIt()
        {
            var equipment = new EquipmentSettings();
            equipment.Items.Add(new EquipmentDescription { Name = "б/у", Tier = 1 });
            equipment.Items.Add(new EquipmentDescription { Name = "проф.", Tier = 3 });
            var settings = new ShopSettings { LotsPerEvening = 1 };
            settings.Catalog.Clear();
            settings.Catalog.Add(new ShopLot { Name = "б/у", Kind = ShopLotKind.Equipment, Index = 0, Weight = 1f });
            settings.Catalog.Add(new ShopLot { Name = "проф.", Kind = ShopLotKind.Equipment, Index = 1, Weight = 1f });
            var hard = new PlaceDifficulty { TopTierEquipmentWeight = 0f };

            for (var seed = 1; seed < 50; seed++)
                Assert.AreEqual("б/у", ShopMechanic.Offer(settings, equipment, hard, new SeededRandom(seed)).Lots.Single().Name);
        }

        [Test]
        public void RealRunDescription_BuyoutGrowsAlongTheRun()
        {
            var run = UnityEditor.AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");
            var prices = Enumerable.Range(0, run.Places.Count).Select(i => DifficultyMechanic.For(run, i).BuyoutPrice).ToList();
            for (var i = 1; i < prices.Count; i++)
                Assert.GreaterOrEqual(prices[i], prices[i - 1], $"cafe {i + 1}: {string.Join(", ", prices)}");
        }

        private class FixedSeeds : ISeedSource
        {
            public int NextSeed() => 7;
        }
    }
}
