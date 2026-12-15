using System.Linq;
using NUnit.Framework;
using PointerScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.HotWaterScripts;
using StationScripts.PantryScripts;
using StationScripts.TrashScripts;
using StationScripts.WaterScripts;

namespace Tests.EditMode
{
    /// <summary>
    /// Audit 2026-12-15, plan task 14: espresso, ristretto, lungo, doppio and americano were made by the same five steps
    /// with the same gauge and dose. Now: the shot moves on the gauge (ristretto, lungo), the doppio doses more, the
    /// americano is topped up with hot water on the carafe (a click on the carafe stays the emergency water).
    /// </summary>
    public class BlackDrinksTests
    {
        private static System.Collections.Generic.List<StationId> Espresso =>
            new() { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.Serve };

        private static DrinkRecipe Americano()
        {
            var steps = Espresso;
            steps.Insert(steps.IndexOf(StationId.Serve), StationId.AddHotWater);
            return new DrinkRecipe { Name = "Американо", BasePrice = 30, Steps = steps };
        }

        private static CarryCheck Check(DragItemKind? item, StationId target, DrinkInProgress drink) =>
            CarryRules.Check(item, target, drink,
                step => step == StationId.Water ? WaterMechanic.CanPour(drink)
                    : step == StationId.TrashCup ? TrashMechanic.CanThrow(step, drink)
                    : StationRules.CanDo(drink, step),
                new PantryStock(), new AddToCupSettings());

        private static void Shot(DrinkInProgress drink)
        {
            foreach (var step in new[] { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract })
                drink.Apply(step, new StationResult());
        }

        [Test]
        public void Americano_TheCupOnTheCarafe_TopsUp_AClickIsTheEmergencyWater()
        {
            var drink = new DrinkInProgress(Americano());

            Assert.AreEqual("Сначала пролейте эспрессо", Check(DragItemKind.Cup, StationId.Water, drink).Refusal);
            Shot(drink);
            Assert.AreEqual(StationId.AddHotWater, Check(DragItemKind.Cup, StationId.Water, drink).Step);
            Assert.IsTrue(Check(DragItemKind.Cup, StationId.Water, drink).Accepted);
            Assert.AreEqual(StationId.Water, Check(null, StationId.Water, drink).Step, "a click: water instead of the order");
        }

        [Test]
        public void Americano_NotServedWithoutTheTopUp_NotToppedUpTwice()
        {
            var drink = new DrinkInProgress(Americano());
            Shot(drink);

            Assert.AreEqual("Сначала долейте горячую воду к шоту", Check(DragItemKind.Cup, StationId.Serve, drink).Refusal);
            drink.Apply(StationId.AddHotWater, AddHotWaterMechanic.Pour());
            Assert.IsTrue(Check(DragItemKind.Cup, StationId.Serve, drink).Accepted);
            Assert.AreEqual("Уже сделано: «Долить воду»", Check(DragItemKind.Cup, StationId.Water, drink).Refusal);
            Assert.IsTrue(drink.IsAsOrdered, "the top-up keeps the order");
            Assert.IsTrue(drink.Receipt.Lines.Any(l => l.Label == "Долить воду"));
        }

        [Test]
        public void Americano_TheBinPoursOutTheTopUpWithTheShot()
        {
            var drink = new DrinkInProgress(Americano());
            Shot(drink);
            drink.Apply(StationId.AddHotWater, AddHotWaterMechanic.Pour());

            drink.Apply(StationId.TrashCup, TrashMechanic.Throw(StationId.TrashCup, drink, 1));

            Assert.IsFalse(drink.Done.Contains(StationId.AddHotWater));
            Assert.IsFalse(drink.Done.Contains(StationId.Extract));
            Assert.IsFalse(drink.Receipt.Lines.Any(l => l.Label == "Долить воду"));
        }

        [Test]
        public void Espresso_TheCupOnTheCarafe_SaysTheOrderHasNoTopUp()
        {
            var drink = new DrinkInProgress(new DrinkRecipe { Name = "Эспрессо", Steps = Espresso });
            Shot(drink);

            Assert.AreEqual("В заказе «Эспрессо» нет шага «Долить воду»", Check(DragItemKind.Cup, StationId.Water, drink).Refusal);
        }

        [Test]
        public void RistrettoAndLungo_TheGreenZoneSitsElsewhere_OnTheSameGauge()
        {
            var s = new ExtractSettings();
            var espresso = ExtractMechanic.Zones(ExtractMechanic.ForRecipe(s, new DrinkRecipe()), 1f);
            var ristretto = ExtractMechanic.Zones(ExtractMechanic.ForRecipe(s, new DrinkRecipe { ShotShift = -0.2f }), 1f);
            var lungo = ExtractMechanic.Zones(ExtractMechanic.ForRecipe(s, new DrinkRecipe { ShotShift = 0.1f }), 1f);

            Assert.Less(ristretto.PeakEnd, espresso.PeakStart, "the ristretto stops before the espresso's zone starts");
            Assert.Greater(lungo.PeakEnd, espresso.PeakEnd);
            var espressoCenter = (espresso.PeakStart + espresso.PeakEnd) / 2f;
            Assert.IsFalse(ExtractMechanic.Evaluate(ExtractMechanic.ForRecipe(s, new DrinkRecipe { ShotShift = -0.2f }), espressoCenter, 1f)
                .Tags.Contains(ExtractMechanic.PeakTag), "an espresso-length shot is not a ristretto");
            Assert.AreEqual(0.62f, s.PeakStart, 1e-6f, "the data stays as it is");
        }

        [Test]
        public void Doppio_AimsAtItsOwnDose()
        {
            var g = new GrindSettings();
            var doppio = GrindMechanic.ForRecipe(g, new DrinkRecipe { Dose = 22f });

            Assert.AreEqual(22f, doppio.TargetDose);
            Assert.AreSame(g, GrindMechanic.ForRecipe(g, new DrinkRecipe()), "no dose: the grinder's own");
            Assert.AreEqual(1f, GrindMechanic.DoseAccuracy(doppio, 22f));
            Assert.Less(GrindMechanic.DoseAccuracy(doppio, 18f), 1f, "an espresso dose is short for a doppio");
            Assert.IsTrue(GrindMechanic.CanTopUp(doppio, 18f), "and can be topped up");
        }

        [Test]
        public void EveryShot_ReachableAtAnyEquipmentLevel()
        {
            var e = new ExtractSettings();
            var g = new GrindSettings();
            foreach (var shift in new[] { -0.2f, 0f, 0.1f })
            {
                for (var ease = 0f; ease <= 1f; ease += 0.25f)
                {
                    var z = ExtractMechanic.Zones(ExtractMechanic.Eased(ExtractMechanic.ForRecipe(e, new DrinkRecipe { ShotShift = shift }), ease), 0.4f);
                    Assert.Greater(z.PeakStart, 0f);
                    Assert.Less(z.PeakEnd, e.WarningStart, $"shift {shift}, ease {ease}");
                }
            }

            var doppio = GrindMechanic.ForRecipe(g, new DrinkRecipe { Dose = 22f });
            Assert.LessOrEqual(doppio.TargetDose + doppio.DosePerfect, g.MaxDose, "the grinder stops above the doppio's band");
        }
    }
}
