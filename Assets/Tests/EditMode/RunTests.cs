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

        /// <summary>Audit 2026-12-15 § 8: closing the game on the buyout screen or the map replayed the won week.</summary>
        [Test]
        public void ClosedAfterTheBuyout_ReopensOnTheMap_TheWonWeekCountedOnce()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            mechanic.Run.CardsBought++;                         // progress of the week
            mechanic.AddToWallet(150f);
            Assert.IsTrue(mechanic.EndDay());

            var onTheMap = NewMechanic();                       // closed on the buyout screen
            Assert.IsTrue(onTheMap.IsChoosingNextPlace);
            Assert.AreEqual(1, onTheMap.Run.BoughtOut);
            Assert.AreEqual(1, onTheMap.Run.TotalDays);
            Assert.AreEqual(1, onTheMap.Run.CardsBought);
            CollectionAssert.AreEqual(new[] { 0 }, onTheMap.Run.Path);

            var again = NewMechanic();                          // closed on the map: still the map, nothing doubled
            Assert.IsTrue(again.IsChoosingNextPlace);
            Assert.AreEqual(1, again.Run.BoughtOut);

            var next = MapScripts.MapMechanic.Next(again.Run)[0];
            again.Choose(next);
            again.StartWeek();                                  // the new week is saved before the first action
            var newWeek = NewMechanic();
            Assert.IsFalse(newWeek.IsChoosingNextPlace);
            CollectionAssert.AreEqual(new[] { 0, next }, newWeek.Run.Path);
            Assert.AreEqual(1, newWeek.Run.BoughtOut);
            Assert.AreEqual(1, newWeek.Run.TotalDays);

            newWeek.StartWeek();                                // closed mid-week: back to its start
            newWeek.AddToWallet(10f);
            Assert.IsFalse(newWeek.EndDay());
            var midWeek = NewMechanic();
            CollectionAssert.AreEqual(new[] { 0, next }, midWeek.Run.Path);
            Assert.AreEqual(1, midWeek.Run.TotalDays);
            Assert.IsFalse(midWeek.IsChoosingNextPlace);
        }

        [Test]
        public void Choose_OnlyAfterABuyout_AndOnlyARoadForward()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            Assert.Throws<InvalidOperationException>(() => mechanic.Choose(1), "the week is not won");

            mechanic.AddToWallet(150f);
            mechanic.EndDay();
            Assert.Throws<ArgumentOutOfRangeException>(() => mechanic.Choose(0), "the current cafe is not a road forward");
            mechanic.Choose(MapScripts.MapMechanic.Next(mechanic.Run)[0]);
            Assert.IsFalse(mechanic.IsChoosingNextPlace);
        }

        [Test]
        public void FailedWeek_RolledBack_IsNotAChoice()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            mechanic.AddToWallet(50f);
            mechanic.EndDay();
            mechanic.RollbackWeek();
            Assert.IsFalse(mechanic.IsChoosingNextPlace);
            Assert.IsFalse(NewMechanic().IsChoosingNextPlace, "the save is the week start");
        }

        [Test]
        public void LastBuyout_IsTheVictory_NotAChoice()
        {
            var mechanic = NewMechanic();
            mechanic.StartWeek();
            mechanic.AddToWallet(150f);
            mechanic.EndDay();
            mechanic.Choose(MapScripts.MapMechanic.Next(mechanic.Run)[0]);   // the final cafe of a two-cafe map
            mechanic.StartWeek();
            mechanic.AddToWallet(250f);
            Assert.IsTrue(mechanic.EndDay());

            var reopened = NewMechanic();                       // closed between the last buyout and the victory screen
            Assert.IsTrue(reopened.IsRunComplete);
            Assert.IsFalse(reopened.IsChoosingNextPlace);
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
