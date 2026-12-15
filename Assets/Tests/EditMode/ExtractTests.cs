using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using StationScripts;
using StationScripts.ExtractScripts;

namespace Tests.EditMode
{
    public class ExtractTests
    {
        private class FakeExtractView : IExtractView
        {
            public readonly List<string> Calls = new();
            public ExtractSettings OpenedWith;
            public ExtractZones Zones;

            public void Open(ExtractSettings settings, ExtractZones zones)
            {
                OpenedWith = settings;
                Zones = zones;
                Calls.Add("Open");
            }
            public void ShowFill(float v) => Calls.Add("ShowFill");
            public void ShowResult(string text) => Calls.Add("ShowResult:" + text);
            public void PlacePortafilter(DragItem item) => Calls.Add("Place");
            public void EmptyPortafilter() => Calls.Add("Empty");
            public void ShowHint(string text) => Calls.Add("Hint:" + text);
            public void PlaceCup(DragItem cup) => Calls.Add("PlaceCup");
            public void FillCup(UnityEngine.Sprite sprite) => Calls.Add("FillCup");
            public void ReleaseCup() => Calls.Add("ReleaseCup");
            public void Close() => Calls.Add("Close");
        }

        private class ZeroRandom : IRandom
        {
            public int Range(int minInclusive, int maxExclusive) => minInclusive;
            public float Value() => 0f;
        }

        private readonly List<UnityEngine.Object> _created = new();
        private DragMechanic _placeDrag;
        private CounterSoundTests.RecordingSounds _sounds;

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created) UnityEngine.Object.DestroyImmediate(created);
            _created.Clear();
        }

        private (ExtractStation station, PointerComponent pointer, FrameClock clock, FakeExtractView view,
            ExtractSettings settings) Build(float ease = 0f)
        {
            var settings = new ExtractSettings { FillSpeedMin = 1f, FillSpeedMax = 1f, ResultSeconds = 0.1f };
            var pointer = new PointerComponent { Held = true }; // the opening click
            var clock = new FrameClock();
            var view = new FakeExtractView();
            _placeDrag = PortafilterTests.NewDrag();
            var pfGo = new UnityEngine.GameObject("portafilter");
            _created.Add(pfGo);
            var pf = pfGo.AddComponent<DragItem>();
            pf.Kind = DragItemKind.Portafilter;
            pf.Renderer = pfGo.AddComponent<UnityEngine.SpriteRenderer>();
            _placeDrag.Component.Claimed = pf; // claimed by ClickCounterInput before the station starts
            var station = new ExtractStation(pointer, _placeDrag, clock, settings, () => new ZeroRandom(), view, new FocusTests.NoFocus(), () => ease, _sounds = new CounterSoundTests.RecordingSounds());
            return (station, pointer, clock, view, settings);
        }

        /// <summary>The player drops the cup on the drip tray slot; the station places it and waits for the gauge phases.</summary>
        private void DropCup(FrameClock clock)
        {
            PortafilterTests.SetDrop(_placeDrag, DragItemKind.Cup, ControlId.ExtractCup, _created);
            clock.Tick(0.016f);
        }

        private static DrinkInProgress NewDrink()
        {
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Test", BasePrice = 10, Steps = { StationId.Extract, StationId.Serve }
            });
            drink.Values[DrinkValues.GrindAccuracy] = 1f;
            drink.Values[DrinkValues.TampAccuracy] = 1f;
            drink.Values[DrinkValues.Dose] = 18f;
            drink.Values[DrinkValues.DoseAccuracy] = 1f;
            return drink;
        }

        [Test]
        public void Evaluate_Peak_NeutralTag()
        {
            var s = new ExtractSettings();
            var result = ExtractMechanic.Evaluate(s, (s.PeakStart + s.PeakEnd) / 2f, 1f);

            CollectionAssert.Contains(result.Tags, ExtractMechanic.PeakTag);
            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
        }

        [Test]
        public void Evaluate_LowWindowShare_NarrowsGreenZone()
        {
            var s = new ExtractSettings();
            var v = s.PeakStart + 0.01f;

            CollectionAssert.Contains(ExtractMechanic.Evaluate(s, v, 1f).Tags, ExtractMechanic.PeakTag);
            CollectionAssert.DoesNotContain(ExtractMechanic.Evaluate(s, v, 0.4f).Tags, ExtractMechanic.PeakTag);
        }

        [Test]
        public void Evaluate_Under_LessThanPeak()
        {
            var s = new ExtractSettings();
            var result = ExtractMechanic.Evaluate(s, s.PeakStart * 0.5f, 1f);

            Assert.Less(result.Lines[0].Plus, s.MaxPlus);
            Assert.IsEmpty(result.Tags);
        }

        [Test]
        public void Evaluate_Over_LessThanPeakMoreThanZero()
        {
            var s = new ExtractSettings();
            var result = ExtractMechanic.Evaluate(s, 0.9f, 1f);

            Assert.Less(result.Lines[0].Plus, s.MaxPlus);
            Assert.Greater(result.Lines[0].Plus, 0f);
        }

        [Test]
        public void Evaluate_Burnt_HalvesTotalAndTagged()
        {
            var s = new ExtractSettings();
            var result = ExtractMechanic.Evaluate(s, 1f, 1f);
            var receipt = new Receipt { Base = 10f };
            receipt.Lines.AddRange(result.Lines);

            CollectionAssert.Contains(result.Tags, ExtractMechanic.BurntTag);
            Assert.AreEqual(10f * s.BurntMultiplier, receipt.Total, 1e-4f);
        }

        [Test]
        public void Station_HoldAndReleaseOnPeak_InTheGreen()
        {
            var (station, pointer, clock, view, _) = Build();
            var drink = NewDrink();

            var task = station.Use(drink, CancellationToken.None);
            clock.Tick(0.016f); // no cup yet: the station waits for it
            CollectionAssert.DoesNotContain(view.Calls, "PlaceCup");
            DropCup(clock);
            CollectionAssert.Contains(view.Calls, "PlaceCup");
            for (var i = 0; i < 3; i++) clock.Tick(0.016f);
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);

            pointer.Held = false;
            clock.Tick(0.016f); // phase 1 done
            pointer.Held = true;
            clock.Tick(0.016f); // phase 2 done
            for (var i = 0; i < 6; i++) clock.Tick(0.1f); // v = 0.6, still held
            pointer.Held = false;
            clock.Tick(0.05f); // v = 0.65: inside the peak (0.62..0.74)
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
            clock.Tick(0.2f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            CollectionAssert.Contains(task.GetAwaiter().GetResult().Tags, ExtractMechanic.PeakTag);
            Assert.AreEqual("Open", view.Calls[0]);
            Assert.IsTrue(view.Calls.Exists(c => c.StartsWith("ShowResult")));
            CollectionAssert.Contains(view.Calls, "Place");
            CollectionAssert.Contains(view.Calls, "Empty");
            CollectionAssert.Contains(view.Calls, "FillCup");
            CollectionAssert.Contains(view.Calls, "ReleaseCup");
            Assert.AreEqual("Close", view.Calls[view.Calls.Count - 1]);
            CollectionAssert.AreEqual(new[] { CounterSound.PortafilterLock }, _sounds.Played, "the portafilter locks in once");
        }

        [Test]
        public void Station_Equipment_OpensTheViewWithTheEasedGauge_DataUnchanged()
        {
            var (station, _, _, view, settings) = Build(ease: 0.5f);

            station.Use(NewDrink(), CancellationToken.None);

            Assert.AreEqual((settings.PeakEnd - settings.PeakStart) * 1.5f, view.OpenedWith.PeakEnd - view.OpenedWith.PeakStart, 1e-5f,
                "the player sees the wider green zone");
            Assert.AreEqual(0.75f, view.OpenedWith.FillSpeedMax, 1e-5f, "the needle is slower");
            Assert.AreEqual(1f, settings.FillSpeedMax, "the run data stays as it is");
            Assert.AreEqual(new ExtractSettings().PeakStart, settings.PeakStart);
        }

        [Test]
        public void Station_HeldTooLong_BurntAutoStop()
        {
            var (station, pointer, clock, _, _) = Build();
            var drink = NewDrink();

            var task = station.Use(drink, CancellationToken.None);
            DropCup(clock); // placed; the opening click is still held
            pointer.Held = false;
            clock.Tick(0.016f);
            pointer.Held = true;
            clock.Tick(0.016f);
            for (var i = 0; i < 12; i++) clock.Tick(0.1f); // held the whole time
            clock.Tick(0.2f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            CollectionAssert.Contains(task.GetAwaiter().GetResult().Tags, ExtractMechanic.BurntTag);
        }

        // ── audit 2026-12-15 § 4: the gauge drew the burnt zone from 0.95, the evaluation burnt only at 1.00 ──

        private static string Category(StationResult r) =>
            r.Tags.Contains(ExtractMechanic.BurntTag) ? "burnt"
            : r.Tags.Contains(ExtractMechanic.PeakTag) ? "peak"
            : r.Lines[0].Label.Contains("недо") ? "under" : "over";

        [TestCase(0.949f, ExtractZone.Over, "over")]
        [TestCase(0.95f, ExtractZone.Warning, "over")]
        [TestCase(0.96f, ExtractZone.Warning, "over")]
        [TestCase(0.999f, ExtractZone.Warning, "over")]
        [TestCase(1f, ExtractZone.Burnt, "burnt")]
        [TestCase(1.07f, ExtractZone.Burnt, "burnt")] // one long frame jumps past the top
        public void Gauge_TheWarningIsNotYetBurnt_TheTopIs(float v, ExtractZone zone, string category)
        {
            var s = new ExtractSettings();
            var z = ExtractMechanic.Zones(s, 1f);

            Assert.AreEqual(zone, ExtractMechanic.ZoneOf(z, v), "what the gauge shows");
            var result = ExtractMechanic.Evaluate(s, v, 1f);
            Assert.AreEqual(category, Category(result), "how the shot is judged");
            if (category == "over") Assert.Greater(result.Lines[0].Plus, 0f, "the warning still pays a little");
        }

        [TestCase(1f, 0f)]
        [TestCase(0.4f, 0f)]
        [TestCase(1f, 0.5f)]
        [TestCase(0.55f, 0.35f)]
        public void Gauge_BothGreenEdges_DrawnWhereTheyAreJudged(float windowShare, float ease)
        {
            var s = ExtractMechanic.Eased(new ExtractSettings(), ease);
            var z = ExtractMechanic.Zones(s, windowShare);
            const float d = 0.0005f;

            Assert.AreEqual("under", Category(ExtractMechanic.Evaluate(s, z.PeakStart - d, windowShare)));
            Assert.AreEqual("peak", Category(ExtractMechanic.Evaluate(s, z.PeakStart, windowShare)));
            Assert.AreEqual("peak", Category(ExtractMechanic.Evaluate(s, z.PeakEnd, windowShare)));
            Assert.AreEqual("over", Category(ExtractMechanic.Evaluate(s, z.PeakEnd + d, windowShare)));
            for (var v = 0f; v <= 1.05f; v += 0.001f)
            {
                var drawn = ExtractMechanic.ZoneOf(z, v);
                var judged = Category(ExtractMechanic.Evaluate(s, v, windowShare));
                var expected = drawn == ExtractZone.Under ? "under" : drawn == ExtractZone.Peak ? "peak"
                    : drawn == ExtractZone.Burnt ? "burnt" : "over";
                Assert.AreEqual(expected, judged, $"v = {v}");
            }
        }

        [Test]
        public void ResultText_IsTheReceiptLine_NeutralForEveryRecipe()
        {
            var s = new ExtractSettings();
            var peak = ExtractMechanic.Evaluate(s, (s.PeakStart + s.PeakEnd) / 2f, 1f);
            var burnt = ExtractMechanic.Evaluate(s, 1f, 1f);
            var under = ExtractMechanic.Evaluate(s, s.PeakStart / 2f, 1f);

            Assert.AreEqual("Пролив: в норме +8", ExtractMechanic.ResultText(peak));
            Assert.AreEqual("Пролив: брак ×0.5", ExtractMechanic.ResultText(burnt));
            Assert.AreEqual("Пролив: недоэкстракция +2", ExtractMechanic.ResultText(under));
            Assert.AreEqual("Пролить: в норме", peak.Lines[0].Label, "the receipt line says the same");
            StringAssert.DoesNotContain("истретто", ExtractMechanic.ResultText(peak));
        }

        [Test]
        public void Station_OpensTheGauge_WithTheBoundsItJudgesBy()
        {
            var (station, _, _, view, settings) = Build(ease: 0.3f);
            var drink = NewDrink();
            drink.Values[DrinkValues.GrindAccuracy] = 0.5f;

            station.Use(drink, CancellationToken.None);

            var eased = ExtractMechanic.Eased(settings, 0.3f);
            var expected = ExtractMechanic.Zones(eased, ExtractMechanic.WindowShare(eased, 0.5f, 1f, 1f));
            Assert.AreEqual(expected.PeakStart, view.Zones.PeakStart, 1e-6f);
            Assert.AreEqual(expected.PeakEnd, view.Zones.PeakEnd, 1e-6f);
            Assert.AreEqual(settings.WarningStart, view.Zones.WarningStart, 1e-6f);
        }

        [Test]
        public void Pointer_InjectHold_OverridesMouse()
        {
            var pointer = new PointerMechanic(new PointerComponent(), null);

            pointer.InjectHold(true);
            pointer.Tick();
            Assert.IsTrue(pointer.Component.Held);

            pointer.InjectHold(false);
            pointer.Tick();
            Assert.IsFalse(pointer.Component.Held);
        }
    }
}
