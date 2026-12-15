using System;
using System.IO;
using NUnit.Framework;
using RunScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class RunTests
    {
        private class SequenceSeeds : ISeedSource
        {
            private int _next;

            public int NextSeed() => ++_next;
        }

        private string _path;
        private RunDescription _description;

        [SetUp]
        public void SetUp()
        {
            _path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            _description = ScriptableObject.CreateInstance<RunDescription>();
            _description.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            _description.Places.Add(new PlaceInfo { Name = "B", BuyoutPrice = 200 });
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_path)) File.Delete(_path);
            UnityEngine.Object.DestroyImmediate(_description);
        }

        private RunMechanic NewMechanic()
        {
            var mechanic = new RunMechanic(_description, new RunSaveStore(_path), new SequenceSeeds());
            mechanic.LoadOrNew();
            return mechanic;
        }

        [Test]
        public void SeededRandom_SameSeed_SameSequence()
        {
            var a = new SeededRandom(42);
            var b = new SeededRandom(42);
            for (var i = 0; i < 10; i++) Assert.AreEqual(a.Range(0, 1000), b.Range(0, 1000));
        }

        [Test]
        public void RunState_Clone_IsDeepCopy()
        {
            var state = new RunState();
            var clone = state.Clone();
            clone.Cards.Add(new GuestCardState { Sprite = "x" });
            Assert.AreEqual(0, state.Cards.Count);
            Assert.AreEqual(1, clone.Cards.Count);
        }

        [Test]
        public void RunSaveStore_SaveThenLoad_RoundTrip()
        {
            var store = new RunSaveStore(_path);
            var state = new RunState { PlaceIndex = 1, CardsBought = 2 };
            state.Cards.Add(new GuestCardState { Sprite = "x", Level = 3 });
            store.Save(state);

            Assert.IsTrue(store.TryLoad(out var loaded));
            Assert.AreEqual(JsonUtility.ToJson(state), JsonUtility.ToJson(loaded));
        }

        [Test]
        public void RunSaveStore_NoFile_TryLoadReturnsFalse()
        {
            Assert.IsFalse(new RunSaveStore(_path).TryLoad(out _));
        }

        [Test]
        public void LoadOrNew_WithoutSave_StartsAtFirstPlace()
        {
            var mechanic = NewMechanic();
            Assert.AreEqual(0, mechanic.Run.PlaceIndex);
            Assert.IsFalse(mechanic.IsRunComplete);
        }

        [Test]
        public void StartWeek_SavesRunAndUsesNewSeedEveryWeek()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            var firstSeed = mechanic.Place.WeekSeed;

            Assert.IsTrue(new RunSaveStore(_path).TryLoad(out var saved));
            Assert.AreEqual(JsonUtility.ToJson(mechanic.Run), JsonUtility.ToJson(saved));

            mechanic.StartWeek();
            Assert.AreNotEqual(firstSeed, mechanic.Place.WeekSeed);
        }

        [Test]
        public void StartWeek_StampsStayOnTheCard()
        {
            var mechanic = NewMechanic();
            mechanic.Run.Cards.Add(new GuestCardState { Sprite = "x", Orders = { 0, 0, 0 }, Stamps = 2 });

            mechanic.StartWeek();

            Assert.AreEqual(2, mechanic.Run.Cards[0].Stamps, "stamps carry over between weeks (owner, 2026-12-08)");
        }

        [Test]
        public void RollbackWeek_RestoresWeekStart()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            var before = JsonUtility.ToJson(mechanic.Run);

            mechanic.Run.CardsBought++;
            mechanic.Run.Cards.Add(new GuestCardState { Sprite = "x" });
            mechanic.EndDay();
            mechanic.RollbackWeek();

            Assert.AreEqual(before, JsonUtility.ToJson(mechanic.Run));
        }

        [Test]
        public void EndDay_WalletCoversBuyout_CountsItAndWaitsForTheMap()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            mechanic.AddToWallet(150f);

            Assert.IsTrue(mechanic.EndDay());
            Assert.AreEqual(1, mechanic.Run.BoughtOut);
            Assert.AreEqual(0, mechanic.Run.PlaceIndex, "the next cafe is picked on the map");

            var next = MapScripts.MapMechanic.Next(mechanic.Run)[0];
            mechanic.Choose(next);
            Assert.AreEqual(mechanic.Run.Map[next].Place, mechanic.Run.PlaceIndex);
            CollectionAssert.AreEqual(new[] { 0, next }, mechanic.Run.Path);
        }

        [Test]
        public void EndDay_WalletShort_StaysAndCountsDay()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            mechanic.AddToWallet(50f);

            Assert.IsFalse(mechanic.EndDay());
            Assert.AreEqual(1, mechanic.Place.Day);
            Assert.AreEqual(0, mechanic.Run.PlaceIndex);
        }
    }
}
