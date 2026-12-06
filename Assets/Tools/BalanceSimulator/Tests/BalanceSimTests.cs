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
        }

        [Test]
        public void RunOne_Completes_OrStopsWhenStuck()
        {
            var result = BalanceSim.RunOne(Load(), BotStrategy.Greedy, 7);
            Assert.IsTrue(result.Completed || result.Stuck);
        }
    }
}
