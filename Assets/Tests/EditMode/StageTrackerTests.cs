using System.Collections.Generic;
using System.Linq;
using GameFlowScripts;
using GameScripts;
using NUnit.Framework;
using PointerScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.PantryScripts;
using StationScripts.PortafilterScripts;

namespace Tests.EditMode
{
    public class StageTrackerTests
    {
        [Test]
        public void Stage_SetsCurrentStage()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.StartGame);
            tracker.Stage(GameStates.StartWeek);

            Assert.AreEqual(GameStates.StartWeek, tracker.CurrentStage);
        }

        [Test]
        public void History_RecordsFinishedStagesOnly()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.StartGame);
            tracker.Stage(GameStates.StartWeek);
            tracker.Stage(GameStates.Shift);

            Assert.AreEqual(2, tracker.History.Count);
            Assert.That(new System.Collections.Generic.List<string>(tracker.History)[0], Does.StartWith(nameof(GameStates.StartGame)));
        }

        [Test]
        public void Describe_ContainsCurrentStage()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.Victory);

            StringAssert.Contains(nameof(GameStates.Victory), tracker.Describe());
        }

        // ── audit 2026-12-15 § 4, plan task 12: a stuck Prepare must say what it waits for and why a drop did nothing ──

        private static (FlowNotes notes, List<string> log) Notes()
        {
            var log = new List<string>();
            return (new FlowNotes(log.Add), log);
        }

        [Test]
        public void Waiting_TheCupAndTheIngredient_ReadApart_LoggedOncePerChange()
        {
            var (notes, log) = Notes();
            var drag = PortafilterTests.NewDrag();

            for (var frame = 0; frame < 3; frame++) // the extraction waits for the cup for three frames
            {
                Assert.IsFalse(PortafilterMechanic.TryPlace(drag, DragItemKind.Cup, ControlId.ExtractCup, out _));
                notes.Watch(drag.Component);
            }

            for (var frame = 0; frame < 3; frame++) // the add-to-cup step waits for the ingredient
            {
                PortafilterMechanic.TryPlace(drag, DragItemKind.CupIngredient, ControlId.LattePitcher, out _);
                notes.Watch(drag.Component);
            }

            CollectionAssert.AreEqual(new[] { "[Flow] Waiting: Cup → ExtractCup", "[Flow] Waiting: CupIngredient → LattePitcher" }, log);
            drag.Expect(null); // the flow, after the step
            notes.Watch(drag.Component);
            Assert.IsNull(notes[FlowNote.Waiting]);
            Assert.AreEqual(2, log.Count, "clearing writes nothing");
        }

        [Test]
        public void Refusal_KeptWithItsReason_OncePerChange_ClearedByTheNextAcceptedAction()
        {
            var (notes, log) = Notes();
            var screen = new CarryTests.NoFeedback();
            var feedback = new NotedCounterFeedback(screen, notes);

            feedback.ShowRefusal("Сначала спрессуйте кофе");
            feedback.ShowRefusal("Сначала спрессуйте кофе"); // the same drop again
            Assert.AreEqual("Сначала спрессуйте кофе", notes[FlowNote.Refused]);
            CollectionAssert.AreEqual(new[] { "[Flow] Refused: Сначала спрессуйте кофе" }, log);
            Assert.AreEqual(2, screen.Refusals.Count, "the screen still says it each time");

            feedback.ShowRefusal(null); // an accepted action
            Assert.IsNull(notes[FlowNote.Refused]);
            Assert.AreEqual(1, log.Count);
        }

        [Test]
        public void StockLine_OnlyWhatTheOrderStillNeeds()
        {
            var cup = new AddToCupSettings { Items = { new CupIngredientDescription { Name = "мороженое" } } };
            var stock = new PantryStock();
            stock.Jars.AddRange(new[] { 5, 7 });
            stock.Milks.AddRange(new[] { 0, 0 });
            stock.CupIngredients.Add(3);
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Гляссе", BasePrice = 10, Ingredient = 0,
                Steps = { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.TakeMilk, StationId.AddToCup, StationId.Serve }
            });

            Assert.AreEqual("кофе 12, молоко 0, мороженое 3", PantryMechanic.StockLine(stock, drink, cup));
            drink.Apply(StationId.TakeCoffee, new StationResult());
            Assert.AreEqual("молоко 0, мороженое 3", PantryMechanic.StockLine(stock, drink, cup));
            drink.Apply(StationId.TakeMilk, new StationResult());
            drink.Apply(StationId.AddToCup, new StationResult());
            Assert.IsNull(PantryMechanic.StockLine(stock, drink, cup));
        }

        [Test]
        public void NewStage_ClearsTheNotes_TheCrashReportCarriesThem()
        {
            var (notes, _) = Notes();
            var tracker = new StageTracker(notes);
            tracker.Stage(GameStates.Prepare);
            notes.Set(FlowNote.Station, "Пролить");
            notes.Set(FlowNote.Refused, "Чашка пуста");

            StringAssert.Contains("Station: Пролить", tracker.Describe());
            StringAssert.Contains("Refused: Чашка пуста", tracker.Describe());
            tracker.Stage(GameStates.Serve); // served, refused or a replayed week: nothing stale stays
            CollectionAssert.IsEmpty(notes.Lines().ToList());
        }
    }
}
