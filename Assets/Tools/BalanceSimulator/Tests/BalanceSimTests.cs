using System.Linq;
using NUnit.Framework;
using RunScripts;
using UnityEditor;

namespace BalanceSimulator.Tests
{
    public class BalanceSimTests
    {
        private static RunDescription Load() =>
            AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");

        [Test]
        public void SameSeed_SameResult()
        {
            var a = BalanceSim.RunOne(Load(), BotStrategy.Fifo, 42);
            var b = BalanceSim.RunOne(Load(), BotStrategy.Fifo, 42);
            CollectionAssert.AreEqual(a.Places.Select(p => p.DaysInSuccessfulWeek), b.Places.Select(p => p.DaysInSuccessfulWeek));
            Assert.AreEqual(a.TotalIncome, b.TotalIncome);
            Assert.AreEqual(BalanceSim.SummaryText(BalanceSim.Summarize(new[] { a })), BalanceSim.SummaryText(BalanceSim.Summarize(new[] { b })),
                "plan task 18: every new number repeats with the seed");
        }

        [Test]
        public void TheHandsMissMore_TheRoadStaysTheSame()
        {
            var control = BalanceSim.RunOne(Load(), BotStrategy.Fifo, 42);
            BalanceSim.GrindSpread = BalanceSim.NoviceGrindSpread;
            BalanceSim.SaucerSpread = BalanceSim.NoviceSaucerSpread;
            var novice = BalanceSim.RunOne(Load(), BotStrategy.Fifo, 42);
            BalanceSim.GrindSpread = 0f;
            BalanceSim.SaucerSpread = 0f;

            var common = System.Math.Min(control.Places.Count, novice.Places.Count);
            CollectionAssert.AreEqual(control.Places.Take(common).Select(p => p.PlaceIndex), novice.Places.Take(common).Select(p => p.PlaceIndex),
                "the road random is apart from the hands");
        }

        [Test]
        public void RunOne_Completes_OrStopsWhenStuck()
        {
            var result = BalanceSim.RunOne(Load(), BotStrategy.Greedy, 7);
            Assert.IsTrue(result.Completed || result.Stuck);
        }
    }
}
