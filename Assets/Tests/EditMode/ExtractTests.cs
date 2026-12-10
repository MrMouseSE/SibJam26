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

            public void Open(ExtractSettings settings, float windowShare)
            {
                OpenedWith = settings;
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
            var station = new ExtractStation(pointer, _placeDrag, clock, settings, () => new ZeroRandom(), view, new FocusTests.NoFocus(), () => ease);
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
            return drink;
        }

        [Test]
        public void Evaluate_Peak_RistrettoTag()
        {
            var s = new ExtractSettings();
            var result = ExtractMechanic.Evaluate(s, (s.PeakStart + s.PeakEnd) / 2f, 1f);

            CollectionAssert.Contains(result.Tags, "Ристретто");
            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
        }

        [Test]
        public void Evaluate_LowWindowShare_NarrowsGreenZone()
        {
            var s = new ExtractSettings();
            var v = s.PeakStart + 0.01f;

            CollectionAssert.Contains(ExtractMechanic.Evaluate(s, v, 1f).Tags, "Ристретто");
            CollectionAssert.DoesNotContain(ExtractMechanic.Evaluate(s, v, 0.4f).Tags, "Ристретто");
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

            CollectionAssert.Contains(result.Tags, "Брак");
            Assert.AreEqual(10f * s.BurntMultiplier, receipt.Total, 1e-4f);
        }

        [Test]
        public void Station_HoldAndReleaseOnPeak_Ristretto()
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
            CollectionAssert.Contains(task.GetAwaiter().GetResult().Tags, "Ристретто");
            Assert.AreEqual("Open", view.Calls[0]);
            Assert.IsTrue(view.Calls.Exists(c => c.StartsWith("ShowResult")));
            CollectionAssert.Contains(view.Calls, "Place");
            CollectionAssert.Contains(view.Calls, "Empty");
            CollectionAssert.Contains(view.Calls, "FillCup");
            CollectionAssert.Contains(view.Calls, "ReleaseCup");
            Assert.AreEqual("Close", view.Calls[view.Calls.Count - 1]);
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
            CollectionAssert.Contains(task.GetAwaiter().GetResult().Tags, "Брак");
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
