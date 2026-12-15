using System.Linq;
using DifficultyCurve;
using DifficultyScripts;
using NUnit.Framework;
using RunScripts;
using UnityEditor;
using UnityEngine;

namespace DifficultyCurveTests
{
    public class DifficultyCurveTests
    {
        private static RunDescription Real =>
            AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");

        [Test]
        public void Table_HasACafeRow_WithEveryEnabledLever()
        {
            var run = Real;
            var rows = DifficultyPreview.Table(run);

            Assert.AreEqual(run.Places.Count, rows.Count);
            var enabled = run.Difficulty.Levers.Count(l => l.Enabled);
            Assert.IsTrue(rows.All(r => r.Levers.Count == enabled));
            var last = rows.Last();
            foreach (var cell in last.Levers)
                Assert.AreEqual(DifficultyMechanic.Value(run.Difficulty, cell.Lever, last.Index), cell.Value, 1e-5f);
        }

        [Test]
        public void Table_DisabledLever_IsNotAColumn()
        {
            var run = ScriptableObject.CreateInstance<RunDescription>();
            run.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            run.Difficulty.Levers.Add(new DifficultyLeverSettings { Lever = DifficultyLever.Patience, Easy = 1.1f, Hard = 0.9f });
            run.Difficulty.Levers.Add(new DifficultyLeverSettings { Lever = DifficultyLever.GuestFlow, Easy = 1f, Hard = 2f, Enabled = false });

            var cells = DifficultyPreview.Table(run).Single().Levers;
            Object.DestroyImmediate(run);

            Assert.AreEqual(DifficultyLever.Patience, cells.Single().Lever.Lever);
        }

        [Test]
        public void NeverFalling_AveragesADipWithItsNeighbors()
        {
            CollectionAssert.AreEqual(new[] { 1f, 2.5f, 2.5f, 4f }, DifficultyPreview.NeverFalling(new[] { 1f, 3f, 2f, 4f }));
            CollectionAssert.AreEqual(new[] { 2f, 2f, 2f }, DifficultyPreview.NeverFalling(new[] { 3f, 2f, 1f }));
        }

        [Test]
        public void SetBuyout_TheLeverRepeatsThePrices()
        {
            var run = Object.Instantiate(Real);
            var prices = Enumerable.Range(0, run.Places.Count).Select(i => 1500f + (i % 3 == 0 ? 0f : 40f * i)).ToArray();
            prices = DifficultyPreview.NeverFalling(prices);
            DifficultyPreview.SetBuyout(run, prices);

            for (var i = 0; i < prices.Length; i++)
                Assert.AreEqual(prices[i], DifficultyMechanic.For(run, i).BuyoutPrice, 1f, $"cafe {i + 1}");
            Object.DestroyImmediate(run);
        }

        [Test]
        public void FitBuyout_CheapCafes_GetDearerTowardTheTarget()
        {
            var run = Object.Instantiate(Real);
            DifficultyPreview.SetBuyout(run, Enumerable.Repeat(600f, run.Places.Count).ToArray());
            var before = Played(DifficultyPreview.Measure(run, 5, 1, _ => { }).Days);

            DifficultyPreview.FitBuyout(run, 4.5f, 0.1f, 5, 2, _ => { });
            var after = Played(DifficultyPreview.Measure(run, 5, 1, _ => { }).Days);
            Object.DestroyImmediate(run);

            Assert.Greater(after, before);
            Assert.LessOrEqual(after, 5f);
        }

        /// <summary>The average over the cafes some run came to: a run walks one path of the city map.</summary>
        private static float Played(float[] days) => days.Where(d => !float.IsNaN(d)).Average();

        [Test]
        public void SimulatedDays_OneRun_GivesTheCafesOfItsPathTheirDays()
        {
            var run = Real;
            var progress = 0f;
            var days = DifficultyPreview.SimulatedDays(run, 1, 1, p => progress = p);

            Assert.AreEqual(1f, progress);
            Assert.AreEqual(run.Places.Count, days.Length);
            var played = days.Where(d => !float.IsNaN(d)).ToList();   // a run walks one path of the city map
            Assert.GreaterOrEqual(played.Count, run.Map.MinPath, string.Join(", ", days));
            Assert.IsTrue(played.All(d => d >= 1f && d <= run.DaysPerWeek), string.Join(", ", days));
        }

        [Test]
        public void Window_SimulatedDays_SurviveNoDomainReload()
        {
            // a recompile with the window open turned the null "not simulated" into an empty array: the chart threw
            var field = typeof(DifficultyCurveWindow).GetField("_days",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Assert.IsNotNull(field);
            Assert.IsTrue(field.IsNotSerialized, "_days must be [NonSerialized]: null means not simulated");
        }
    }
}
