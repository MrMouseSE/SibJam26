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
            _description.Menu.Add(new StationScripts.DrinkRecipe { Name = "Эспрессо", Starter = true });
            _description.Menu.Add(new StationScripts.DrinkRecipe { Name = "Латте" });
            _description.Guests.Add(new QueueScripts.GuestTypeInfo { Name = "Тест", Patience = 10, Sprites = { "A" } });
        }

        [TearDown]
        public void TearDown()
        {
            new RunSaveStore(_path).Delete();
            if (File.Exists(_path + ".broken")) File.Delete(_path + ".broken");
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

        // Audit 2026-12-15 (damaged save), plan task 05: every case in a temporary path, never the player's run.json.

        /// <summary>A valid run of this description saved twice: the main file is the second, the copy the first.</summary>
        private (RunSaveStore store, RunState first, RunState second) TwoSaves()
        {
            var store = new RunSaveStore(_path);
            var first = RunMechanic.NewRun(_description, 1);
            var second = first.Clone();
            second.CardsBought = 7;
            store.Save(first);
            store.Save(second);
            return (store, first, second);
        }

        private string Problem(RunState s) => RunMechanic.SaveProblem(_description, s);

        [Test]
        public void Save_FirstWriteHasNoCopy_TheNextKeepsThePreviousAsTheCopy()
        {
            var store = new RunSaveStore(_path);
            store.Save(RunMechanic.NewRun(_description, 1));
            Assert.IsTrue(File.Exists(_path));
            Assert.IsFalse(File.Exists(store.BackupPath), "the first save");
            Assert.IsFalse(File.Exists(_path + ".tmp"));

            var (_, first, _) = TwoSaves();
            Assert.IsTrue(File.Exists(store.BackupPath));
            Assert.AreEqual(JsonUtility.ToJson(first, true), File.ReadAllText(store.BackupPath));
        }

        [Test]
        public void WriteCutBeforeTheReplace_TheMainFileStillLoads()
        {
            var (store, _, second) = TwoSaves();
            File.WriteAllText(_path + ".tmp", "{\"Format\": 3, \"Pa");   // the process died while writing the next save

            Assert.IsTrue(store.TryLoad(Problem, out var loaded));
            Assert.AreEqual(second.CardsBought, loaded.CardsBought);
            Assert.IsNull(store.LastLoadNote);
            store.Save(loaded);                                         // the next save goes through
            Assert.IsTrue(store.TryLoad(Problem, out _));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("{\"Format\": 3, \"PlaceIndex\": 0, \"Pa")]          // cut JSON
        [TestCase("not json at all")]
        public void BrokenMainFile_TheCopyLoads_TheFileIsKeptAndThePlayerTold(string broken)
        {
            var (store, first, _) = TwoSaves();
            File.WriteAllText(_path, broken);

            Assert.IsTrue(store.TryLoad(Problem, out var loaded));
            Assert.AreEqual(first.CardsBought, loaded.CardsBought, "the last good copy");
            Assert.IsNotNull(store.LastLoadNote);
            Assert.AreEqual(broken, File.ReadAllText(store.BrokenPath), "kept for diagnostics");

            store.Save(loaded);                                         // goes on from the copy; the copy stays good
            Assert.IsTrue(store.TryLoad(Problem, out _));
            Assert.IsNull(store.LastLoadNote);
        }

        [Test]
        public void MainFileWithABadIndex_IsNotLoaded()
        {
            var (store, first, second) = TwoSaves();
            second.Path.Add(second.Map.Count + 5);
            File.WriteAllText(_path, JsonUtility.ToJson(second, true));

            Assert.IsTrue(store.TryLoad(Problem, out var loaded));
            Assert.AreEqual(first.CardsBought, loaded.CardsBought);
            StringAssert.Contains("путь", store.LastLoadNote);
        }

        [Test]
        public void SaveProblem_ChecksTheRunInvariants()
        {
            var ok = RunMechanic.NewRun(_description, 1);
            Assert.IsNull(Problem(ok));

            var s = ok.Clone(); s.Format = 2;
            StringAssert.Contains("формат", Problem(s));
            s = ok.Clone(); s.PlaceIndex = 1;
            StringAssert.Contains("текущая кофейня", Problem(s));
            s = ok.Clone(); s.BoughtOut = 3;
            StringAssert.Contains("выкуплено", Problem(s));
            s = ok.Clone(); s.Path.Add(0);
            StringAssert.Contains("разорван", Problem(s));
            s = ok.Clone(); s.Recipes.Add(99);
            StringAssert.Contains("рецепт", Problem(s));
            s = ok.Clone(); s.BoughtOut = 1;
            Assert.IsNull(Problem(s), "bought out, waiting for the road");
        }

        [Test]
        public void BothFilesBroken_ANewRun_NothingDeletedSilently()
        {
            var (store, _, _) = TwoSaves();
            File.WriteAllText(_path, "{");
            File.WriteAllText(store.BackupPath, "");

            var mechanic = NewMechanic();
            Assert.AreEqual(0, mechanic.Run.CardsBought, "a new run");
            Assert.IsNotNull(mechanic.LoadNote);
            Assert.AreEqual("{", File.ReadAllText(store.BrokenPath));
        }

        [Test]
        public void IncompatibleFormat_ANewRun_TheOldFileKept()
        {
            var store = new RunSaveStore(_path);
            store.Save(new RunState { Format = 2, PlaceIndex = 1 });

            var mechanic = NewMechanic();
            Assert.AreEqual(RunState.CurrentFormat, mechanic.Run.Format);
            StringAssert.Contains("формат 2", mechanic.LoadNote);
            Assert.IsTrue(File.Exists(store.BrokenPath));
        }

        [Test]
        public void AfterTheVictory_TheCopyDoesNotBringTheRunBack()
        {
            var (store, _, _) = TwoSaves();
            store.Delete();
            Assert.IsFalse(store.TryLoad(Problem, out _));
            Assert.IsNull(store.LastLoadNote);
            Assert.AreEqual(0, NewMechanic().Run.CardsBought);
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

        // Audit 2026-12-15, the editor run: File.Replace failed now and then on Windows («cannot remove the replaced
        // file») while another process held the file — 80 of 3000 rapid saves; the save crashed the game.
        [Test]
        public void Retry_AFileHeldForAMoment_SucceedsOnALaterAttempt()
        {
            var calls = 0;
            var waits = new System.Collections.Generic.List<int>();
            RunSaveStore.Retry(() =>
            {
                if (++calls < 3) throw new IOException("held by another process");
            }, RunSaveStore.SwapAttempts, waits.Add);

            Assert.AreEqual(3, calls);
            CollectionAssert.AreEqual(new[] { 1, 2 }, waits);
        }

        [Test]
        public void Retry_AFileHeldTooLong_GoesOnToTheCrashHandler_OtherErrorsAtOnce()
        {
            var calls = 0;
            Assert.Throws<UnauthorizedAccessException>(() => RunSaveStore.Retry(() =>
            {
                calls++;
                throw new UnauthorizedAccessException("held");
            }, 4, _ => { }));
            Assert.AreEqual(4, calls, "every attempt, then the last error is rethrown");

            calls = 0;
            Assert.Throws<InvalidOperationException>(() => RunSaveStore.Retry(() =>
            {
                calls++;
                throw new InvalidOperationException("a bug");
            }, 4, _ => { }));
            Assert.AreEqual(1, calls, "a logic error is not retried");
        }

        [Test]
        public void Save_ManyTimesInARow_NeverFails_TheLastOneIsLoaded()
        {
            var store = new RunSaveStore(_path);
            var state = new RunState();
            for (var i = 0; i < 500; i++)
            {
                state.Seed = i;
                store.Save(state); // rapid saves, like the balance simulator's days
            }

            Assert.IsTrue(store.TryLoad(out var loaded));
            Assert.AreEqual(499, loaded.Seed);
        }

        // Follow-up audit 2026-12-15 § 21: these saves passed SaveProblem, loaded and crashed at the first guest (an empty
        // recipe list, a card ordering at index -1) or left the player without a road after the buyout.
        [TestCase("recipes", "нет открытых рецептов")]
        [TestCase("starter", "стартовый рецепт")]
        [TestCase("road", "нет дороги дальше")]
        [TestCase("skip", "не на следующий этап")]
        [TestCase("stamps", "штампов -1")]
        [TestCase("level", "уровень 7")]
        public void ABrokenSaveThatParses_LoadsTheCopy_AndTheGuestIsServed(string broken, string note)
        {
            var good = RunWithACard();
            var store = new RunSaveStore(_path);
            store.Save(good);
            store.Save(good); // the copy (.bak) is good
            File.WriteAllText(_path, JsonUtility.ToJson(Break(good.Clone(), broken), true));

            var mechanic = NewMechanic();
            StringAssert.Contains(note, mechanic.LoadNote);
            StringAssert.Contains("последняя исправная копия", mechanic.LoadNote);
            Assert.IsTrue(File.Exists(store.BrokenPath));

            var random = new SeededRandom(3);
            Assert.AreEqual("Эспрессо", RecipeScripts.RecipeMechanic.Order(_description, mechanic.Run, mechanic.Run.PlaceIndex, random).Name);
            Assert.AreEqual("Эспрессо", RegularsScripts.RegularsMechanic.NextOrder(_description, mechanic.Run, mechanic.Run.Cards[0], random).Name);
            Assert.AreEqual(1, MapScripts.MapMechanic.Next(new RunState { Map = mechanic.Run.Map, Path = { 0 } }).Count, "a road after the buyout");
        }

        [Test]
        public void ABrokenSaveThatParses_WithoutACopy_StartsANewRun()
        {
            var store = new RunSaveStore(_path);
            store.Save(Break(RunWithACard(), "recipes")); // the first save: no copy

            var mechanic = NewMechanic();
            StringAssert.Contains("Начинается новый забег", mechanic.LoadNote);
            CollectionAssert.AreEqual(new[] { 0 }, mechanic.Run.Recipes, "the starters of a new run");
            Assert.AreEqual(0, mechanic.Run.Cards.Count);
        }

        [Test]
        public void ANewRun_AndACardAtEveryLevel_PassTheCheck()
        {
            var run = RunWithACard();
            Assert.IsNull(Problem(run));
            run.Cards[0].Stamps = 1; // full: the player is choosing
            Assert.IsNull(Problem(run));
            run.Cards[0].Level = _description.Regulars.MaxLevel; // the last level orders anything open
            run.Cards[0].Orders.Clear();
            run.Cards[0].Stamps = 0;
            Assert.IsNull(Problem(run));
        }

        private RunState RunWithACard()
        {
            var run = RunMechanic.NewRun(_description, 1);
            run.Cards.Add(new GuestCardState { Type = 0, Sprite = "A", Name = "Аня", Level = 1, Orders = { 0 } });
            return run;
        }

        private static RunState Break(RunState s, string how)
        {
            switch (how)
            {
                case "recipes": s.Recipes.Clear(); break;
                case "starter": s.Recipes[0] = 1; break;
                case "road": s.Map[0].Next.Clear(); break;
                case "skip": s.Map[0].Next[0] = 0; break;
                case "stamps": s.Cards[0].Stamps = -1; break;
                case "level": s.Cards[0].Level = 7; break;
                default: throw new ArgumentOutOfRangeException(nameof(how), how, null);
            }
            return s;
        }
    }
}
