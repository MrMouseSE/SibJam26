using NUnit.Framework;
using RunScreenScripts;
using RunScripts;
using ShopScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class RunScreenTests
    {
        private RunDescription _d;

        [SetUp]
        public void SetUp()
        {
            _d = ScriptableObject.CreateInstance<RunDescription>();
            _d.DaysPerWeek = 5;
            _d.Places.Add(new PlaceInfo { Name = "Первая чашка", BuyoutPrice = 545 });
            _d.Places.Add(new PlaceInfo { Name = "Подвал", BuyoutPrice = 607 });
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_d);

        [TestCase(1, "1 день")]
        [TestCase(3, "3 дня")]
        [TestCase(5, "5 дней")]
        [TestCase(11, "11 дней")]
        [TestCase(21, "21 день")]
        [TestCase(64, "64 дня")]
        [TestCase(112, "112 дней")]
        public void Days_RussianPlural(int n, string expected) => Assert.AreEqual(expected, RunScreenMechanic.Days(n));

        [TestCase(1, "1 кофейня")]
        [TestCase(2, "2 кофейни")]
        [TestCase(11, "11 кофеен")]
        [TestCase(12, "12 кофеен")]
        public void Cafes_RussianPlural(int n, string expected) => Assert.AreEqual(expected, RunScreenMechanic.Cafes(n));

        [Test]
        public void BoughtOut_NamesTheWonCafeAndSendsToTheMap()
        {
            var place = new PlaceState(0, 1, 545) { Day = 3, Wallet = 600 };
            var run = RunMechanic.NewRun(_d, 1);   // a path of two cafes
            run.BoughtOut = 1;
            run.TotalDays = 3;
            var s = RunScreenMechanic.BoughtOut(_d, run, place, new DayReport(9, 7, 0, 1, 210));

            Assert.AreEqual(RunScreenKind.BoughtOut, s.Kind);
            StringAssert.Contains("«Первая чашка» выкуплена", s.Title);
            StringAssert.Contains("за 3 дня", s.Body);
            StringAssert.Contains("касса 600 при выкупе 545", s.Body);
            StringAssert.Contains("Кофейня 1 из 2 выкуплена", s.Body);
            StringAssert.Contains("выберите на карте города следующую кофейню", s.Body);
            StringAssert.Contains("выручка 210", s.Body);
            Assert.AreEqual("К карте", s.Button);
        }

        [Test]
        public void BoughtOut_OnTheFirstDay_SaysSo()
        {
            var place = new PlaceState(0, 1, 545) { Day = 1, Wallet = 560 };
            var s = RunScreenMechanic.BoughtOut(_d, new RunState { PlaceIndex = 1, TotalDays = 1 }, place, default);
            StringAssert.Contains("в первый же день", s.Body);
        }

        [Test]
        public void BoughtOut_ListsTheRegularsByLevel()
        {
            var run = new RunState { PlaceIndex = 1 };
            run.Cards.Add(new GuestCardState { Level = 1 });
            run.Cards.Add(new GuestCardState { Level = 3 });
            run.Cards.Add(new GuestCardState { Level = 1 });
            var s = RunScreenMechanic.BoughtOut(_d, run, new PlaceState(0, 1, 545) { Day = 2 }, default);
            StringAssert.Contains("Постоянных гостей: 3 (ур. 1 — 2, ур. 3 — 1)", s.Body);
        }

        [Test]
        public void Retry_SaysHowMuchWasMissing()
        {
            var place = new PlaceState(1, 1, 607) { Day = 5, Wallet = 500 };
            var s = RunScreenMechanic.Retry(_d, place, new DayReport(8, 6, 1, 2, 120));

            Assert.AreEqual(RunScreenKind.Retry, s.Kind);
            StringAssert.Contains("«Подвал»: за 5 дней в кассе 500 из 607, не хватило 107", s.Body);
            Assert.AreEqual("Ещё раз", s.Button);
        }

        [Test]
        public void Victory_CountsTheDaysAndTheCafes()
        {
            var run = RunMechanic.NewRun(_d, 1);
            run.TotalDays = 7;
            var s = RunScreenMechanic.Victory(_d, run);

            Assert.AreEqual(RunScreenKind.Victory, s.Kind);
            StringAssert.Contains("2 кофейни Саввы выкуплены", s.Title);
            StringAssert.Contains("Забег за 7 дней", s.Body);
            Assert.AreEqual("В меню", s.Button);
        }
    }
}
