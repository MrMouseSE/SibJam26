using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using QueueScripts;
using RunScripts;
using StationScripts;

namespace BalanceSimulator.Tests
{
    /// <summary>
    /// Audit 2026-12-15, plan task 17: Fast and Greedy chose by the hidden orders of strangers, which the player never sees
    /// before the counter. Now they choose by GuestInfo — what the queue slot shows.
    /// </summary>
    public class BotChoiceTests
    {
        private static readonly GuestTypeInfo Type = new() { Name = "Студент" };

        private static DrinkRecipe Recipe(string name, int price, int steps) =>
            new() { Name = name, BasePrice = price, Steps = Enumerable.Repeat(StationId.Serve, steps).ToList() };

        private static readonly DrinkRecipe Espresso = Recipe("Эспрессо", 25, 5);
        private static readonly DrinkRecipe Latte = Recipe("Латте", 60, 9);

        private static Guest Stranger(DrinkRecipe order, int patience) => new(Type, order, "s", patience, 20f);

        private static Guest Regular(DrinkRecipe order, int patience, int level = 1) =>
            new(Type, order, "r", patience, 20f, new GuestCardState { Name = "Ника", Level = level });

        private static int Choose(BotStrategy bot, IEnumerable<Guest> line) =>
            BalanceSim.Choose(bot, line.Select(GuestInfo.Of).ToList(), 3f);

        [TestCase(BotStrategy.Fast)]
        [TestCase(BotStrategy.Greedy)]
        [TestCase(BotStrategy.Fifo)]
        public void SwappingTheHiddenOrdersOfTwoStrangers_DoesNotChangeTheChoice(BotStrategy bot)
        {
            var a = new[] { Stranger(Espresso, 6), Stranger(Latte, 4), Stranger(Espresso, 4) };
            var b = new[] { Stranger(Latte, 6), Stranger(Espresso, 4), Stranger(Espresso, 4) };

            Assert.AreEqual(Choose(bot, a), Choose(bot, b));
        }

        [Test]
        public void NothingKnown_TheLeastPatient_TiesInLineOrder()
        {
            var line = new[] { Stranger(Espresso, 6), Stranger(Latte, 4), Stranger(Espresso, 4) };

            Assert.AreEqual(1, Choose(BotStrategy.Fast, line));
            Assert.AreEqual(1, Choose(BotStrategy.Greedy, line));
            Assert.AreEqual(0, Choose(BotStrategy.Fifo, line));
        }

        [Test]
        public void Regulars_First_ByTheOrderOnTheCard()
        {
            var line = new[] { Stranger(Espresso, 1), Regular(Latte, 9), Regular(Espresso, 9, 3) };

            Assert.AreEqual(2, Choose(BotStrategy.Fast, line), "the shortest known order");
            Assert.AreEqual(1, Choose(BotStrategy.Greedy, line), "the dearest known order");
            Assert.AreEqual(1, Choose(BotStrategy.Fifo, line), "the first regular");
        }

        [Test]
        public void TheOracle_SeesTheHiddenOrders_ForTheReportOnly()
        {
            var line = new[] { Stranger(Espresso, 4), Stranger(Latte, 6) };

            Assert.AreEqual(1, BalanceSim.Choose(BotStrategy.GreedyOracle, line.Select(GuestInfo.Oracle).ToList(), 3f));
            Assert.AreEqual(0, Choose(BotStrategy.Greedy, line));
        }
    }
}
