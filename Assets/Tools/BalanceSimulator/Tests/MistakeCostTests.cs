using System.Collections.Generic;
using NUnit.Framework;
using RunScripts;
using StationScripts;
using StationScripts.PantryScripts;

namespace BalanceSimulator.Tests
{
    /// <summary>
    /// Audit 2026-12-15, plan task 18: the report counted only the days of the buyout weeks, one water per reason and
    /// nothing of the spread. The summary counts every played day, one water per guest with the combination of reasons,
    /// the income spread by run, the cards' progress and the top hype stretches.
    /// </summary>
    public class MistakeCostTests
    {
        private static SimRunResult LostFiveThenWonThree()
        {
            var stats = new PlaceStats { PlaceIndex = 0, WeeksPlayed = 2, DaysPlayed = 8, DaysInSuccessfulWeek = 3 };
            stats.IncomePerDay.AddRange(new[] { 10, 10, 10, 10, 10, 30, 30, 30 });
            var result = new SimRunResult { Completed = true, TotalIncome = 140, TotalDays = 3 };
            result.Places.Add(stats);
            return result;
        }

        [Test]
        public void ALostFiveDayWeekAndAWonThreeDayWeek_EightPlayedThreeCounted()
        {
            var s = BalanceSim.Summarize(new[] { LostFiveThenWonThree() });

            Assert.AreEqual(8f, s.DaysPlayed);
            Assert.AreEqual(3f, s.DaysCounted);
            Assert.AreEqual(140f / 8f, s.IncomeMean, 1e-4f, "income per played day: the failed week counts");
            StringAssert.Contains($"days played {8f:F1} per run (counted, buyout weeks only: {3f:F1})", BalanceSim.SummaryText(s)); // the report's culture
        }

        [Test]
        public void TwoShortagesForOneGuest_OneWater()
        {
            var cappuccino = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Капучино",
                Steps = new List<StationId> { StationId.TakeCoffee, StationId.TakeMilk, StationId.Serve }
            });
            var stock = new PantryStock();
            stock.Jars.AddRange(new[] { 0, 0, 0 });
            stock.Milks.AddRange(new[] { 0, 0, 0, 0 });
            var stats = new PlaceStats();

            stats.RecordWater(BalanceSim.ShortageOf(stock, cappuccino));

            Assert.AreEqual(1, stats.Water);
            Assert.AreEqual(1, stats.WaterBy[Shortage.Coffee | Shortage.Milk]);
            Assert.AreEqual("кофе+молоко", BalanceSim.ShortageName(Shortage.Coffee | Shortage.Milk));
            var result = LostFiveThenWonThree();
            result.Places[0].RecordWater(Shortage.Coffee | Shortage.Milk);
            StringAssert.Contains("Water 1 (one per guest) — ran out of: кофе+молоко 1", BalanceSim.SummaryText(BalanceSim.Summarize(new[] { result })));
        }

        [Test]
        public void IncomeSpread_ByRun_MedianAndPercentiles()
        {
            Assert.AreEqual(2.5f, BalanceSim.Percentile(new[] { 1f, 2f, 3f, 4f }, 0.5f), 1e-5f);
            Assert.AreEqual(1.3f, BalanceSim.Percentile(new[] { 4f, 1f, 3f, 2f }, 0.1f), 1e-5f);
            Assert.AreEqual(3.7f, BalanceSim.Percentile(new[] { 1f, 2f, 3f, 4f }, 0.9f), 1e-5f);
            Assert.AreEqual(0f, BalanceSim.Percentile(new float[0], 0.5f));
        }

        [Test]
        public void TopHypeStretches_EndWithTheBandOrTheShift()
        {
            var stats = new PlaceStats();
            foreach (var top in new[] { true, true, true, false, true, false, false })
                stats.HypeTick(top);
            stats.HypeTick(true);
            stats.HypeTick(true);
            stats.EndStreak(); // the shift is over

            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, stats.TopHypeStreaks);
        }
    }
}
