using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using StationScripts;
using StationScripts.TampScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class CarryTests
    {
        private class CountingFocus : IFocus
        {
            public int ExitCalls;
            public bool IsFocused => true;
            public UniTask Enter(StationId id, CancellationToken ct) => UniTask.CompletedTask;

            public UniTask Exit(CancellationToken ct)
            {
                ExitCalls++;
                return UniTask.CompletedTask;
            }
        }

        private class FakeTampView : ITampView
        {
            public readonly List<string> Calls = new();
            public void Open(TampSettings s) => Calls.Add("Open");
            public void ShowTilt(float tilt) { }
            public void ShowPressure(float pressure, float tilt) { }
            public void ShowResult(string text, bool channel) => Calls.Add("ShowResult");
            public void PlacePortafilter(DragItem item) => Calls.Add("PlacePortafilter");
            public void PlaceTamper(DragItem tamper) => Calls.Add("PlaceTamper");
            public void ReleasePortafilter() => Calls.Add("ReleasePortafilter");
            public void ShowHint(string text) => Calls.Add("Hint:" + text);
            public void Close() => Calls.Add("Close");
        }

        private class ZeroRandom : IRandom
        {
            public int Range(int minInclusive, int maxExclusive) => minInclusive;
            public float Value() => 0f;
        }

        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private DragItem NewItem(DragItemKind kind)
        {
            var go = new GameObject("item");
            _created.Add(go);
            var item = go.AddComponent<DragItem>();
            item.Kind = kind;
            item.Renderer = go.AddComponent<SpriteRenderer>();
            return item;
        }

        private ClickTarget NewStationTarget(StationId station)
        {
            var go = new GameObject("station");
            _created.Add(go);
            var target = go.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = station;
            return target;
        }

        private static DrinkInProgress GrindDoneDrink()
        {
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Test", Steps = { StationId.Grind, StationId.Tamp, StationId.Serve }
            });
            drink.Apply(StationId.Grind, new StationResult());
            return drink;
        }

        private static (ClickCounterInput input, StubStation tamp, PointerComponent pointer, FrameClock clock,
            DragMechanic drag) BuildInput(IFocus focus)
        {
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var drag = PortafilterTests.NewDrag();
            var tamp = new StubStation(StationId.Tamp, clock, 3f);
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.Tamp, tamp },
                { StationId.Serve, new StubStation(StationId.Serve, clock, 3f) },
            };
            return (new ClickCounterInput(pointer, clock, drag, stations, focus), tamp, pointer, clock, drag);
        }

        [Test]
        public void StepFor_MapsItemAndStation()
        {
            Assert.AreEqual(StationId.TakeCoffee, CarryRules.StepFor(DragItemKind.CoffeeJar, StationId.Grind));
            Assert.AreEqual(StationId.TakeMilk, CarryRules.StepFor(DragItemKind.MilkCarton, StationId.Steam));
            Assert.AreEqual(StationId.Tamp, CarryRules.StepFor(DragItemKind.Portafilter, StationId.Tamp));
            Assert.AreEqual(StationId.Extract, CarryRules.StepFor(DragItemKind.Portafilter, StationId.Extract));
            Assert.AreEqual(StationId.Grind, CarryRules.StepFor(DragItemKind.Portafilter, StationId.Grind));
            Assert.IsNull(CarryRules.StepFor(DragItemKind.Portafilter, StationId.Serve));
            Assert.IsNull(CarryRules.StepFor(DragItemKind.CoffeeJar, StationId.Tamp));
            Assert.AreEqual(StationId.LatteArt, CarryRules.StepFor(DragItemKind.Cup, StationId.LatteArt));
            Assert.AreEqual(StationId.Serve, CarryRules.StepFor(DragItemKind.Cup, StationId.Serve));
            Assert.IsNull(CarryRules.StepFor(DragItemKind.Cup, StationId.Tamp));
            Assert.AreEqual(StationId.Steam, CarryRules.StepFor(DragItemKind.Pitcher, StationId.Steam));
            Assert.IsNull(CarryRules.StepFor(DragItemKind.Pitcher, StationId.LatteArt));
        }

        [Test]
        public void StepFor_ThreeArgs_CupOnLatteSpotPoursMilkWhenRecipeHasIt()
        {
            var pour = new DrinkInProgress(new DrinkRecipe { Name = "Cappuccino", Steps = { StationId.PourMilk, StationId.Serve } });
            var latte = new DrinkInProgress(new DrinkRecipe { Name = "Latte", Steps = { StationId.LatteArt, StationId.Serve } });
            Assert.AreEqual(StationId.PourMilk, CarryRules.StepFor(DragItemKind.Cup, StationId.LatteArt, pour));
            Assert.AreEqual(StationId.LatteArt, CarryRules.StepFor(DragItemKind.Cup, StationId.LatteArt, latte));
            Assert.AreEqual(StationId.Serve, CarryRules.StepFor(DragItemKind.Cup, StationId.Serve, pour));
        }

        [Test]
        public void StartsByDrop_ServeClickOnlyForWater()
        {
            var coffee = new DrinkInProgress(new DrinkRecipe { Name = "Test", Steps = { StationId.Extract, StationId.Serve } });
            var water = new DrinkInProgress(new DrinkRecipe { Name = "Water", Steps = { StationId.Water, StationId.Serve } });

            Assert.IsTrue(CarryRules.StartsByDrop(StationId.Serve, coffee));
            Assert.IsFalse(CarryRules.StartsByDrop(StationId.Serve, water));
            Assert.IsTrue(CarryRules.StartsByDrop(StationId.LatteArt, coffee));
            Assert.IsTrue(CarryRules.StartsByDrop(StationId.Extract, coffee));
            Assert.IsTrue(CarryRules.StartsByDrop(StationId.Steam, coffee));
        }

        [Test]
        public void ClickCounter_PortafilterDroppedOnTamp_StartsTamp()
        {
            var (input, tamp, _, clock, drag) = BuildInput(new FocusTests.NoFocus());
            var item = NewItem(DragItemKind.Portafilter);

            var task = input.NextAction(GrindDoneDrink(), CancellationToken.None);
            drag.Component.Drop = new ItemDrop { Item = item, Target = NewStationTarget(StationId.Tamp) };
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreSame(tamp, task.GetAwaiter().GetResult());
            Assert.AreSame(item, drag.Component.Claimed);
            Assert.IsTrue(item.Locked);
        }

        [Test]
        public void ClickCounter_ClickOnTamp_DoesNothing()
        {
            var (input, _, pointer, clock, _) = BuildInput(new FocusTests.NoFocus());

            var task = input.NextAction(GrindDoneDrink(), CancellationToken.None);
            pointer.Clicked = NewStationTarget(StationId.Tamp);
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
        }

        private static DrinkInProgress MilkDoneDrink()
        {
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Test", Steps = { StationId.TakeMilk, StationId.Steam, StationId.Serve }
            });
            drink.Apply(StationId.TakeMilk, new StationResult());
            return drink;
        }

        private (ClickCounterInput input, StubStation steam, PointerComponent pointer, FrameClock clock, DragMechanic drag)
            BuildSteamInput()
        {
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var drag = PortafilterTests.NewDrag();
            var steam = new StubStation(StationId.Steam, clock, 3f);
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.Steam, steam },
                { StationId.Serve, new StubStation(StationId.Serve, clock, 3f) },
            };
            return (new ClickCounterInput(pointer, clock, drag, stations, new FocusTests.NoFocus()), steam, pointer, clock, drag);
        }

        [Test]
        public void ClickCounter_ClickOnSteam_DoesNothing()
        {
            var (input, _, pointer, clock, _) = BuildSteamInput();

            var task = input.NextAction(MilkDoneDrink(), CancellationToken.None);
            pointer.Clicked = NewStationTarget(StationId.Steam);
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
        }

        [Test]
        public void ClickCounter_PitcherDroppedOnSteam_StartsSteam()
        {
            var (input, steam, _, clock, drag) = BuildSteamInput();
            var item = NewItem(DragItemKind.Pitcher);

            var task = input.NextAction(MilkDoneDrink(), CancellationToken.None);
            drag.Component.Drop = new ItemDrop { Item = item, Target = NewStationTarget(StationId.Steam) };
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreSame(steam, task.GetAwaiter().GetResult());
            Assert.AreSame(item, drag.Component.Claimed);
            Assert.IsTrue(item.Locked);
        }

        [Test]
        public void ClickCounter_ClickOnGrinder_DoesNothing()
        {
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.Grind, new StubStation(StationId.Grind, clock, 3f) },
                { StationId.Serve, new StubStation(StationId.Serve, clock, 3f) },
            };
            var input = new ClickCounterInput(pointer, clock, PortafilterTests.NewDrag(), stations, new FocusTests.NoFocus());
            var drink = new DrinkInProgress(new DrinkRecipe { Name = "Test", Steps = { StationId.Grind, StationId.Serve } });

            var task = input.NextAction(drink, CancellationToken.None);
            pointer.Clicked = NewStationTarget(StationId.Grind);
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
        }

        [Test]
        public void ClickCounter_UnacceptedDropWhileFocused_ExitsFocus()
        {
            var focus = new CountingFocus();
            var (input, _, _, clock, drag) = BuildInput(focus);
            var item = NewItem(DragItemKind.Portafilter);

            var task = input.NextAction(GrindDoneDrink(), CancellationToken.None);
            drag.Component.Drop = new ItemDrop { Item = item, Target = null };
            clock.Tick(0.016f);

            Assert.AreEqual(1, focus.ExitCalls);
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
        }

        [Test]
        public void Tamp_TamperOnBasket_ThenPressAndTakePortafilter_Ends()
        {
            var settings = new TampSettings { PressureRateMin = 1f, PressureRateMax = 1f };
            var pointer = new PointerComponent();
            var clock = new FrameClock();
            var drag = PortafilterTests.NewDrag();
            var view = new FakeTampView();
            var station = new TampStation(pointer, drag, clock, settings, () => new ZeroRandom(), view, new FocusTests.NoFocus(), () => 0f);
            var portafilter = NewItem(DragItemKind.Portafilter);
            drag.Component.Claimed = portafilter;

            var task = station.Use(GrindDoneDrink(), CancellationToken.None);
            clock.Tick(0.016f);
            Assert.IsFalse(view.Calls.Contains("PlaceTamper"));

            var tamper = PortafilterTests.SetDrop(drag, DragItemKind.Tamper, ControlId.TampBasket, _created);
            clock.Tick(0.016f);
            Assert.IsTrue(view.Calls.Contains("PlaceTamper"));
            Assert.IsTrue(tamper.Locked);

            pointer.Held = true;
            clock.Tick(0.016f); // the bubble phase ends: tilt locked
            clock.Tick(0.3f);
            pointer.Held = false;
            clock.Tick(0.1f);
            Assert.IsTrue(view.Calls.Contains("ShowResult"));
            Assert.IsTrue(view.Calls.Contains("ReleasePortafilter"));
            Assert.IsFalse(tamper.Locked);
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);

            drag.Component.Grabbed = portafilter;
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.IsNotNull(task.GetAwaiter().GetResult());
            Assert.AreEqual("Close", view.Calls[view.Calls.Count - 1]);
        }
    }
}
