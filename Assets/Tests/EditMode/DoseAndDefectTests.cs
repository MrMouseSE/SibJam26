using System.Linq;
using NUnit.Framework;
using StationScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.PantryScripts;
using StationScripts.ServeScripts;
using StationScripts.SteamScripts;
using StationScripts.TampScripts;

namespace Tests.EditMode
{
    /// <summary>
    /// Audit 2026-12-15 § 3, plan task 13. Baseline (espresso, base 40, medium roast, exact dial, even tamp, centered cup
    /// with a spoon, expectation 9, hype ×1, settings of RunDescription.asset), reproduced with these functions before
    /// the change: 18 g in the green — quality 26, paid 96; 0.1 g in the green — 22, 91; 18 g burnt — 18, 41; all three
    /// guests satisfied. After: the dose narrows the window, a tiny dose is an empty shot, a defect never satisfies.
    /// </summary>
    public class DoseAndDefectTests
    {
        // RunDescription.asset values (the defaults differ in PerfectMultiplier)
        private static GrindSettings Grind() => new() { PerfectMultiplier = 1.1f };
        private static ExtractSettings Extract() => new();

        private static DrinkInProgress Espresso(float dose, float gauge)
        {
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Эспрессо", BasePrice = 40,
                Steps = { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.Serve }
            });
            drink.Apply(StationId.TakeCoffee, PantryMechanic.TakeCoffee(new CoffeeJarDescription { Name = "средняя обжарка", GrindTarget = 0.5f, Plus = 3f }));
            drink.Apply(StationId.Grind, GrindMechanic.Evaluate(Grind(), 0.5f, 0.5f, dose));
            var tamp = new TampSettings();
            drink.Apply(StationId.Tamp, TampMechanic.Evaluate(tamp, (tamp.GreenStart + tamp.GreenEnd) / 2f, 0f));
            var e = Extract();
            var share = ExtractMechanic.WindowShare(e, drink.Values[DrinkValues.GrindAccuracy], drink.Values[DrinkValues.TampAccuracy],
                drink.Values[DrinkValues.DoseAccuracy]);
            drink.Apply(StationId.Extract, ExtractMechanic.Shot(e, gauge, share, drink.Values[DrinkValues.Dose]));
            drink.Apply(StationId.Serve, PresentationMechanic.Evaluate(new ServeSettings(), 1f, true, Compliment.None));
            return drink;
        }

        private static float Center => (Extract().PeakStart + Extract().PeakEnd) / 2f;

        [Test]
        public void Baseline_FullDose_InTheGreen_IsStillTheSame()
        {
            var drink = Espresso(18f, Center);

            Assert.IsFalse(drink.HasDefect);
            Assert.AreEqual(26f, drink.Receipt.Lines.Sum(l => l.Plus), 1e-3f, "quality as in the audit table");
        }

        [TestCase(0f)]
        [TestCase(0.1f)]
        [TestCase(8.9f)]
        public void ATinyDose_IsAnEmptyShot_WhateverTheGauge(float dose)
        {
            var drink = Espresso(dose, Center);

            CollectionAssert.AreEqual(new[] { DrinkDefect.EmptyShot }, drink.Defects);
            Assert.IsTrue(drink.Receipt.Lines.Any(l => l.Label == "Пролить: пустой шот"));
        }

        [Test]
        public void ABurntShot_IsADefect_NotReadFromTheReceiptText()
        {
            var drink = Espresso(18f, 1f);

            CollectionAssert.AreEqual(new[] { DrinkDefect.BurntShot }, drink.Defects);
            Assert.AreEqual("пролив сгорел", DrinkDefects.Text(drink.Defects[0]));
        }

        [TestCase(18f, 1f)]    // the target
        [TestCase(19f, 1f)]    // within DosePerfect
        [TestCase(17f, 1f)]
        [TestCase(21f, 0.5f)]  // half way to DoseWorst
        [TestCase(13f, 0f)]    // at DoseWorst
        [TestCase(26f, 0f)]    // over the top
        public void DoseAccuracy_FullWithinTolerance_ZeroAtTheWorst(float dose, float accuracy)
        {
            Assert.AreEqual(accuracy, GrindMechanic.DoseAccuracy(Grind(), dose), 1e-4f);
            Assert.AreEqual(accuracy, GrindMechanic.Evaluate(Grind(), 0.5f, 0.5f, dose).Values[DrinkValues.DoseAccuracy], 1e-4f);
            Assert.AreEqual(dose, GrindMechanic.Evaluate(Grind(), 0.5f, 0.5f, dose).Values[DrinkValues.Dose], 1e-4f);
        }

        [Test]
        public void AMissedDose_NarrowsTheWindow_AShotThatFitBeforeNowMisses()
        {
            var e = Extract();
            var full = ExtractMechanic.Zones(e, ExtractMechanic.WindowShare(e, 1f, 1f, 1f));
            var missed = ExtractMechanic.Zones(e, ExtractMechanic.WindowShare(e, 1f, 1f, GrindMechanic.DoseAccuracy(Grind(), 13f)));
            var nearEdge = full.PeakStart + 0.005f;

            Assert.Less(missed.PeakEnd - missed.PeakStart, full.PeakEnd - full.PeakStart);
            Assert.IsTrue(ExtractMechanic.Shot(e, nearEdge, ExtractMechanic.WindowShare(e, 1f, 1f, 1f), 18f).Tags.Contains(ExtractMechanic.PeakTag));
            Assert.IsFalse(ExtractMechanic.Shot(e, nearEdge, ExtractMechanic.WindowShare(e, 1f, 1f, 0f), 13f).Tags.Contains(ExtractMechanic.PeakTag));
        }

        [TestCase(0f, true)]
        [TestCase(0.1f, true)]
        [TestCase(15.9f, true)]   // below the good band (2 × DosePerfect)
        [TestCase(16f, false)]    // the edge of the good band
        [TestCase(18f, false)]
        [TestCase(22f, false)]    // over: cannot be taken back
        public void TopUp_OnlyWhenThereIsTooLittle(float dose, bool canTopUp)
        {
            Assert.AreEqual(canTopUp, GrindMechanic.CanTopUp(Grind(), dose));
            StringAssert.Contains(canTopUp ? "досыпать" : "Доза", GrindMechanic.ResultText(Grind(), 0.5f, 0.5f, dose));
            if (!canTopUp) StringAssert.DoesNotContain("досыпать", GrindMechanic.ResultText(Grind(), 0.5f, 0.5f, dose));
        }

        [Test]
        public void CurdledMilk_IsADefect()
        {
            var s = new SteamSettings();
            var result = SteamMechanic.Evaluate(s, s.CurdleTemp + 1f, s.FoamTarget);

            Assert.AreEqual(DrinkDefect.CurdledMilk, result.Defect);
        }

        [Test]
        public void TheBin_TakesTheDefectWithItsStep_ARedoIsClean_WaterPoursItOut()
        {
            var drink = Espresso(18f, 1f);
            Assert.IsTrue(drink.HasDefect);

            var trash = new StationResult();
            trash.Discard.AddRange(new[] { StationId.Grind, StationId.Tamp, StationId.Extract, StationId.Serve });
            drink.Apply(StationId.TrashGrounds, trash);
            Assert.IsFalse(drink.HasDefect, "thrown away with the shot");

            drink.Apply(StationId.Grind, GrindMechanic.Evaluate(Grind(), 0.5f, 0.5f, 18f));
            drink.Apply(StationId.Extract, ExtractMechanic.Shot(Extract(), Center, 1f, 18f));
            Assert.IsFalse(drink.HasDefect, "the redo is fine");

            var burnt = Espresso(18f, 1f);
            burnt.Apply(StationId.Water, new StationResult { SwitchTo = new DrinkRecipe { Name = "Вода", Steps = { StationId.Water } } });
            Assert.IsFalse(burnt.HasDefect, "water replaces the drink");
        }
    }
}
