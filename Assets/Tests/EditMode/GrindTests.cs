using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using StationScripts;
using StationScripts.GrindScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class GrindTests
    {
        private class FakeGrindView : IGrindView
        {
            public readonly List<string> Calls = new();
            public void Open(GrindSettings settings, float setting, float target) => Calls.Add("Open");
            public void ShowSetting(float setting) => Calls.Add("ShowSetting");
            public void ShowDose(float dose) => Calls.Add("ShowDose");
            public void ShowResult(string text) => Calls.Add("ShowResult:" + text);
            public Vector2 DialPoint(Vector2 viewport) => Vector2.up;
            public void Tick(float dt) { }
            public void PlacePortafilter(DragItem item) => Calls.Add("Place");
            public void ShowHint(string text) => Calls.Add("Hint:" + text);
            public void Close() => Calls.Add("Close");
        }

        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private ClickTarget NewControl(ControlId control)
        {
            var go = new GameObject("control");
            _created.Add(go);
            var target = go.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Control;
            target.Control = control;
            return target;
        }

        private static DrinkInProgress NewDrink() => new(new DrinkRecipe
        {
            Name = "Test", BasePrice = 10, Steps = { StationId.Grind, StationId.Serve },
        }) { Values = { [DrinkValues.GrindTarget] = 0.5f } };

        [Test]
        public void Evaluate_PerfectGrindAndDose_MultiplierAndFullPlus()
        {
            var s = new GrindSettings();
            var result = GrindMechanic.Evaluate(s, 0.5f, 0.5f, s.TargetDose);

            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
            Assert.AreEqual(s.PerfectMultiplier, result.Lines[result.Lines.Count - 1].Multiplier, 1e-4f);
            CollectionAssert.Contains(result.Tags, "Идеальный помол");
            Assert.AreEqual(1f, result.Values[DrinkValues.GrindAccuracy], 1e-4f);
        }

        [Test]
        public void Evaluate_DoseOff_LessPlus()
        {
            var s = new GrindSettings();
            var result = GrindMechanic.Evaluate(s, 0.5f, 0.5f, s.TargetDose - 3f);

            Assert.Less(result.Lines[0].Plus, s.MaxPlus);
            Assert.GreaterOrEqual(result.Lines[0].Plus, s.MaxPlus * s.MinDoseShare - 1e-4f);
        }

        [Test]
        public void Evaluate_SettingOff_LowerAccuracy_Tagged()
        {
            var s = new GrindSettings();
            var result = GrindMechanic.Evaluate(s, 0.5f, 0.3f, s.TargetDose);

            Assert.Less(result.Values[DrinkValues.GrindAccuracy], 1f);
            Assert.Greater(result.Values[DrinkValues.GrindAccuracy], 0f);
            CollectionAssert.Contains(result.Tags, "Тонкий помол");
            Assert.AreEqual(1, result.Lines.Count);
        }

        [Test]
        public void DialSetting_FollowsAngle_SnapsToDetent()
        {
            var s = new GrindSettings();
            Assert.AreEqual(0f, GrindMechanic.DialSetting(s, 135f, 0.5f), 1e-4f);
            Assert.AreEqual(1f, GrindMechanic.DialSetting(s, -135f, 0.5f), 1e-4f);
            Assert.AreEqual(0.5f, GrindMechanic.DialSetting(s, 0f, 0.1f), 1e-4f);
            var snapped = GrindMechanic.DialSetting(s, 10f, 0.1f);
            Assert.AreEqual(Mathf.Round(snapped / s.DialDetent) * s.DialDetent, snapped, 2e-3f);
        }

        [Test]
        public void DialSetting_DeadZone_KeepsCurrent()
        {
            var s = new GrindSettings();
            Assert.AreEqual(0.3f, GrindMechanic.DialSetting(s, 170f, 0.3f), 1e-4f);
            Assert.AreEqual(0.3f, GrindMechanic.DialSetting(s, -170f, 0.3f), 1e-4f);
        }

        [Test]
        public void PointerAngle_UpIsZero_LeftPositive()
        {
            Assert.AreEqual(0f, GrindMechanic.PointerAngle(new Vector2(0f, 1f)), 1e-3f);
            Assert.AreEqual(90f, GrindMechanic.PointerAngle(new Vector2(-1f, 0f)), 1e-3f);
            Assert.AreEqual(-90f, GrindMechanic.PointerAngle(new Vector2(1f, 0f)), 1e-3f);
        }

        [Test]
        public void Station_HoldButton_DoseAndSettingKept()
        {
            var settings = new GrindSettings { ResultSeconds = 0.1f };
            var pointer = new PointerComponent();
            var clock = new FrameClock();
            var view = new FakeGrindView();
            var place = new PlaceState(0, 1, 100) { GrinderSetting = 0.5f };
            var drag = PortafilterTests.NewDrag();
            var station = new GrindStation(pointer, drag, clock, settings, () => place, view, new FocusTests.NoFocus());
            var drink = NewDrink();

            var task = station.Use(drink, CancellationToken.None);
            PortafilterTests.SetDrop(drag, DragItemKind.Portafilter, ControlId.GrindHolder, _created);
            clock.Tick(0.016f);
            Assert.AreEqual(0.5f, place.GrinderSetting, 1e-4f);

            pointer.Clicked = NewControl(ControlId.GrindButton);
            pointer.Held = true;
            clock.Tick(0.016f); // phase 1 done
            pointer.Clicked = null;
            for (var i = 0; i < 6; i++) clock.Tick(0.5f); // 3 s * 6 g/s = 18 g
            pointer.Held = false;
            clock.Tick(0.016f);
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
            clock.Tick(0.2f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            var result = task.GetAwaiter().GetResult();
            Assert.AreEqual(settings.MaxPlus, result.Lines[0].Plus, 1e-4f);
            Assert.IsTrue(result.Values.ContainsKey(DrinkValues.GrindAccuracy));
            Assert.AreEqual("Open", view.Calls[0]);
            Assert.AreEqual("Close", view.Calls[view.Calls.Count - 1]);
        }

        [Test]
        public void Grind_ButtonWithoutPortafilter_DoesNotGrind()
        {
            var settings = new GrindSettings { ResultSeconds = 0.1f };
            var pointer = new PointerComponent();
            var clock = new FrameClock();
            var view = new FakeGrindView();
            var place = new PlaceState(0, 1, 100) { GrinderSetting = 0.5f };
            var drag = PortafilterTests.NewDrag();
            var station = new GrindStation(pointer, drag, clock, settings, () => place, view, new FocusTests.NoFocus());

            var task = station.Use(NewDrink(), CancellationToken.None);
            pointer.Clicked = NewControl(ControlId.GrindButton);
            pointer.Held = true;
            clock.Tick(0.016f);
            pointer.Clicked = null;
            for (var i = 0; i < 4; i++) clock.Tick(0.5f);

            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
            Assert.IsFalse(view.Calls.Exists(c => c.StartsWith("ShowDose")));
            Assert.IsTrue(view.Calls.Exists(c => c.StartsWith("Hint:")));

            pointer.Held = false;
            PortafilterTests.SetDrop(drag, DragItemKind.Portafilter, ControlId.GrindHolder, _created);
            clock.Tick(0.016f);
            Assert.IsTrue(view.Calls.Contains("Place"));

            pointer.Clicked = NewControl(ControlId.GrindButton);
            pointer.Held = true;
            clock.Tick(0.016f);
            pointer.Clicked = null;
            clock.Tick(0.5f);
            Assert.IsTrue(view.Calls.Exists(c => c.StartsWith("ShowDose")));
            pointer.Held = false;
            clock.Tick(0.016f);
            clock.Tick(0.2f);
            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
        }

        [Test]
        public void Station_HeldTooLong_StopsAtMaxDose()
        {
            var settings = new GrindSettings { ResultSeconds = 0.1f };
            var pointer = new PointerComponent();
            var clock = new FrameClock();
            var view = new FakeGrindView();
            var place = new PlaceState(0, 1, 100) { GrinderSetting = 0.5f };
            var drag = PortafilterTests.NewDrag();
            var station = new GrindStation(pointer, drag, clock, settings, () => place, view, new FocusTests.NoFocus());

            var task = station.Use(NewDrink(), CancellationToken.None);
            PortafilterTests.SetDrop(drag, DragItemKind.Portafilter, ControlId.GrindHolder, _created);
            clock.Tick(0.016f);
            pointer.Clicked = NewControl(ControlId.GrindButton);
            pointer.Held = true;
            clock.Tick(0.016f);
            pointer.Clicked = null;
            for (var i = 0; i < 12; i++) clock.Tick(0.5f); // held the whole time
            clock.Tick(0.2f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            var result = task.GetAwaiter().GetResult();
            Assert.IsTrue(result.Lines[0].Label.Contains(settings.MaxDose.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)));
        }
    }
}
