using System.Linq;
using System;
using System.Collections.Generic;
using HypeScripts;
using NUnit.Framework;
using QueueScripts;
using RunScripts;
using StationScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class QueueModelTests
    {
        private RunDescription _run;
        private HypeMechanic _hype;
        private QueueMechanic _queue;
        private ServeMechanic _serving;

        [SetUp]
        public void SetUp()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            _run.Hype.Bands.Add(new HypeBand { Name = "Норма", MinHype = 0f, PayMultiplier = 1f, ArrivalsPerTick = 0f, StartExpectation = 10f });
            _run.Hype.Bands.Add(new HypeBand { Name = "Ажиотаж", MinHype = 90f, PayMultiplier = 2f, ArrivalsPerTick = 0f, StartExpectation = 20f, LeaveCrashes = true });
            _run.Guests.Add(new GuestTypeInfo { Name = "Тест", Patience = 3, Sprites = { "A", "B", "C" } });
            _run.Menu.Add(new DrinkRecipe { Name = "Espresso", BasePrice = 10, Steps = { StationId.Serve } });
            Rebuild();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_run);
        }

        private void Rebuild()
        {
            _hype = new HypeMechanic(_run.Hype);
            _queue = new QueueMechanic(_run, _hype, () => _state);
            _serving = new ServeMechanic(_run, _hype);
        }

        private RunState _state = new() { Recipes = { 0 } };

        private static PlaceState NewPlace(int seed = 1) => new PlaceState(0, seed, 100);

        [Test]
        public void Tick_GuestLosesPatienceAndLeaves_HypeDrops()
        {
            var day = new DayState(40);
            var place = NewPlace();
            var guest = _queue.Arrive(day, place);

            Assert.AreEqual(0, _queue.Tick(day, place).Count);
            Assert.AreEqual(0, _queue.Tick(day, place).Count);
            var left = _queue.Tick(day, place);

            Assert.AreEqual(0, day.Queue.Count);
            Assert.AreEqual(1, left.Count);
            Assert.AreSame(guest, left[0]);
            Assert.Less(place.Hype, 50f);
        }

        [Test]
        public void Tick_ExpectationGrowsWhileWaiting()
        {
            var day = new DayState(40);
            var place = NewPlace();
            var guest = _queue.Arrive(day, place);
            var before = guest.Expectation;

            _queue.Tick(day, place);

            Assert.AreEqual(before + _run.Queue.ExpectationPerTick, guest.Expectation, 1e-4f);
        }

        [Test]
        public void Arrivals_FollowBandRate_AndRespectMaxLength()
        {
            _run.Hype.Bands[0].ArrivalsPerTick = 1f;
            _run.Queue.MaxLength = 2;
            _run.Guests[0].Patience = 100;
            var day = new DayState(40);
            var place = NewPlace();

            for (var i = 0; i < 5; i++) _queue.Tick(day, place);

            Assert.AreEqual(2, day.Queue.Count);
        }

        [Test]
        public void Frenzy_GuestLeaving_CrashesHype()
        {
            _run.Guests[0].Patience = 1;
            var day = new DayState(40);
            var place = NewPlace();
            place.Hype = 95f;
            _queue.Arrive(day, place);

            _queue.Tick(day, place);

            Assert.LessOrEqual(place.Hype, _run.Hype.CrashTo);
        }

        private DrinkInProgress DrinkWithQuality(float quality)
        {
            var drink = new DrinkInProgress(_run.Menu[0]);
            drink.Receipt.Lines.Add(ReceiptLine.Add("станция", quality));
            return drink;
        }

        [Test]
        public void Settle_QualityBelowExpectation_NoTipAndHypeDown()
        {
            var place = NewPlace();
            var guest = new Guest(_run.Guests[0], _run.Menu[0], "A", 3, 50f);
            var drink = DrinkWithQuality(5f);

            var satisfied = _serving.Settle(guest, drink, place);

            Assert.IsFalse(satisfied);
            Assert.AreEqual(50f + _run.Hype.Disappointed, place.Hype, 1e-4f);
            Assert.AreEqual(2, drink.Receipt.Lines.Count, "the station line and the hype multiplier, no tip");
        }

        [Test]
        public void Settle_Satisfied_TipAndBandMultiplier()
        {
            _run.Hype.Bands[0].PayMultiplier = 1.5f;
            var place = NewPlace();
            var guest = new Guest(_run.Guests[0], _run.Menu[0], "A", 3, 4f);
            var drink = DrinkWithQuality(8f);

            var satisfied = _serving.Settle(guest, drink, place);

            Assert.IsTrue(satisfied);
            var tip = Mathf.Round(8f * _run.Queue.TipShare);
            Assert.AreEqual((10f + 8f + tip) * 1.5f, drink.Receipt.Total, 1e-4f);
            Assert.AreEqual(50f + _run.Hype.Satisfied, place.Hype, 1e-4f);
        }

        [TestCase(DrinkDefect.BurntShot)]
        [TestCase(DrinkDefect.EmptyShot)]
        [TestCase(DrinkDefect.CurdledMilk)]
        public void Settle_ADefectLeftInTheCup_NeverSatisfies_HowEverGood(DrinkDefect defect)
        {
            var place = NewPlace();
            var guest = new Guest(_run.Guests[0], _run.Menu[0], "A", 3, 4f);
            var drink = DrinkWithQuality(80f); // expensive equipment, a great receipt
            var step = new StationResult { Defect = defect };
            drink.Apply(StationId.Extract, step);

            var satisfied = _serving.Settle(guest, drink, place);

            Assert.IsFalse(satisfied);
            Assert.IsFalse(drink.Receipt.Lines.Any(l => l.Label == "Чаевые"), "no tip");
            Assert.AreEqual(1, drink.Receipt.Lines.Count(l => l.Label == "Брак: " + DrinkDefects.Text(defect)), "the reason, once");
            Assert.AreEqual(50f + _run.Hype.Disappointed, place.Hype, 1e-4f);
        }

        [Test]
        public void TakeToCounter_GuestNotInLine_Throws()
        {
            var day = new DayState(40);
            var stranger = new Guest(_run.Guests[0], _run.Menu[0], "A", 3, 1f);

            Assert.Throws<InvalidOperationException>(() => _queue.TakeToCounter(day, stranger));
        }

        /// <summary>Audit 2026-12-15 § 6: the person at the counter came into the line again and got a second card.</summary>
        [Test]
        public void Arrive_OnePersonIsNeverInTheCafeTwice_WaitsWhenNobodyIsFree()
        {
            _run.Guests[0].Sprites = new List<string> { "A" };
            _run.Guests[0].Patience = 100;
            _run.Queue.MaxLength = 5;
            var day = new DayState(40);
            var place = NewPlace();

            var first = _queue.Arrive(day, place);
            Assert.AreEqual("A", first.Sprite);
            Assert.IsNull(_queue.Arrive(day, place), "A is in the line");
            Assert.AreEqual(1, day.Queue.Count);

            _queue.TakeToCounter(day, first);
            Assert.IsNull(_queue.Arrive(day, place), "A is at the counter");
            _run.Hype.Bands[0].ArrivalsPerTick = 1f;
            _queue.Tick(day, place);                            // the arrival of the tick waits too
            Assert.AreEqual(0, day.Queue.Count);

            _queue.LeaveCounter(day);
            Assert.AreEqual("A", _queue.Arrive(day, place).Sprite, "gone: may come again");
        }

        [Test]
        public void SameSeed_SameArrivals()
        {
            _run.Hype.Bands[0].ArrivalsPerTick = 0.5f;
            _run.Guests[0].Patience = 100;
            var dayA = new DayState(40);
            var dayB = new DayState(40);
            var placeA = NewPlace(7);
            var placeB = NewPlace(7);

            for (var i = 0; i < 20; i++)
            {
                _queue.Tick(dayA, placeA);
                _queue.Tick(dayB, placeB);
                Assert.AreEqual(dayA.Queue.Count, dayB.Queue.Count);
            }

            for (var i = 0; i < dayA.Queue.Count; i++)
                Assert.AreSame(dayA.Queue[i].Order, dayB.Queue[i].Order);
        }

        // Follow-up audit 2026-12-15 § 22: a cappuccino taken on the last tick, a guest with patience 2 in line. The steps
        // after closing time kept ticking the line: the guest left at −1 (hype penalty), a new guest came at −3 who could
        // never be served, the HUD said 0 ticks all along.
        [Test]
        public void AfterClosingTime_TheLineStandsStill_ThenGoesHomeWithoutAPenalty()
        {
            _run.Hype.Bands[0].ArrivalsPerTick = 0.95f;
            Rebuild();
            var clock = new ActionClock();
            clock.StartShift(1);
            var place = NewPlace(0);
            place.Hype = 50f;
            var waiting = _queue.Arrive(clock.Day, place);
            waiting.Patience = 2;
            var atCounter = _queue.Arrive(clock.Day, place);
            _queue.TakeToCounter(clock.Day, atCounter);

            Assert.IsTrue(_queue.PassTick(clock, place, out _), "the order is taken on the last tick");
            Assert.IsTrue(clock.IsShiftOver);
            var hype = place.Hype;
            var line = clock.Day.Queue.Count;
            var patience = waiting.Patience;
            for (var i = 0; i < 6; i++) // the steps of the cappuccino, a redo, an invitation
                Assert.IsFalse(_queue.PassTick(clock, place, out var left) || left > 0);

            Assert.AreEqual(0, clock.Day.TicksLeft, "the clock stops at closing time");
            Assert.AreEqual(line, clock.Day.Queue.Count, "nobody arrives or leaves");
            Assert.AreEqual(patience, waiting.Patience);
            Assert.AreEqual(hype, place.Hype, 1e-4f, "the hype stays");
            Assert.AreEqual(0, clock.Day.GuestsLeft);

            Assert.AreEqual(line, _queue.Close(clock.Day));
            Assert.AreEqual(0, clock.Day.Queue.Count);
            Assert.AreEqual(line, clock.Day.SentHome);
            Assert.AreEqual(0, clock.Day.GuestsLeft, "sent home is not leaving");
            Assert.AreEqual(hype, place.Hype, 1e-4f, "no penalty for the guests sent home");
        }

        [Test]
        public void BeforeClosingTime_PassTick_IsTheLineTick()
        {
            var clock = new ActionClock();
            clock.StartShift(3);
            var place = NewPlace();
            _queue.Arrive(clock.Day, place).Patience = 1;

            Assert.IsTrue(_queue.PassTick(clock, place, out var left));
            Assert.AreEqual(1, left);
            Assert.AreEqual(1, clock.Day.GuestsLeft);
            Assert.AreEqual(2, clock.Day.TicksLeft);
        }

        // Follow-up audit 2026-12-15 § 24: the ticket showed the receipt so far; the milk penalty known since the carton was
        // poured and a regular's plus entered only at the serve — the forecast and the judgement differed.
        [Test]
        public void TheForecast_IsWhatTheGuestJudges_TheMilkPenaltyOnce()
        {
            var latte = new DrinkRecipe { Name = "Латте", BasePrice = 10, Steps = { StationId.TakeMilk, StationId.Serve } };
            var guest = new Guest(_run.Guests[0], latte, "A", 3, 0f) { Milk = 1 };
            var drink = new DrinkInProgress(latte, guest.Additive, guest.Milk);
            var step = new StationResult();
            step.Lines.Add(ReceiptLine.Add("Кофе", 18f));
            drink.Apply(StationId.Serve, step);
            drink.Apply(StationId.TakeMilk, StationScripts.PantryScripts.PantryMechanic.TakeMilk(_run.Pantry.Milks[0], 0)); // not the oat

            var forecast = ServeMechanic.Forecast(_run, guest, drink);
            Assert.AreEqual(ServeMechanic.Quality(drink) - _run.Pantry.WrongMilkPenalty, forecast, 1e-4f, "the penalty is known before the serve");
            Assert.AreEqual(forecast, ServeMechanic.Forecast(_run, guest, drink), 1e-4f, "the forecast spends nothing");

            guest.Expectation = forecast + 0.5f; // just short: the guest judges the forecast, not more
            Assert.IsFalse(_serving.Settle(guest, drink, NewPlace()));
            Assert.AreEqual(1, drink.Receipt.Lines.Count(l => l.Plus == -_run.Pantry.WrongMilkPenalty), "the penalty once");
            Assert.AreEqual(forecast, ServeMechanic.Quality(drink), 1e-4f);
        }
    }
}
