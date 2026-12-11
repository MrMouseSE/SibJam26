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
        public void SimulatedDays_OneRun_GivesEveryCafeItsDays()
        {
            var run = Real;
            var progress = 0f;
            var days = DifficultyPreview.SimulatedDays(run, 1, 1, p => progress = p);

            Assert.AreEqual(1f, progress);
            Assert.AreEqual(run.Places.Count, days.Length);
            Assert.IsTrue(days.All(d => d >= 1f && d <= run.DaysPerWeek), string.Join(", ", days));
        }
    }
}
