using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.PantryScripts;
using StationScripts.TampScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class CarryTests
    {
        /// <summary>Records what the input tells the screen.</summary>
        public class NoFeedback : ICounterFeedback
        {
            public readonly List<string> Refusals = new();
            public IReadOnlyCollection<StationId> Accepted;
            public DragItemKind? Carried;
            public int TargetsShown;

            public void ShowTargets(DrinkInProgress drink, IReadOnlyCollection<StationId> accepted, DragItemKind? carried)
            {
                Accepted = accepted;
                Carried = carried;
                TargetsShown++;
            }

            public void ShowRefusal(string reason)
            {
                if (reason != null) Refusals.Add(reason);
            }
        }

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
            return (new ClickCounterInput(pointer, clock, drag, stations, focus, new NoFeedback(), () => new PantryStock(), new AddToCupSettings()), tamp, pointer, clock, drag);
        }

        private static DrinkRecipe Cappuccino() => new()
        {
            Name = "Капучино",
            Steps = { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.TakeMilk, StationId.Steam,
                      StationId.PourMilk, StationId.Serve }
        };

        /// <summary>A station with only its CanUse rule.</summary>
        private class RuleStation : IStation
        {
            private readonly System.Func<DrinkInProgress, bool> _can;
            public StationId Id { get; }
            public RuleStation(StationId id, System.Func<DrinkInProgress, bool> can) { Id = id; _can = can; }
            public bool CanUse(DrinkInProgress drink) => _can(drink);
            public UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct) => UniTask.FromResult(new StationResult());
        }

        /// <summary>The input with stub stations for every step of the counter (no scene objects).</summary>
        private static ClickCounterInput StubInput(NoFeedback feedback)
        {
            var clock = new FrameClock();
            var stations = new Dictionary<StationId, IStation>();
            foreach (StationId id in System.Enum.GetValues(typeof(StationId)))
                if (id != StationId.Order) stations[id] = new StubStation(id, clock, 3f);
            stations[StationId.Water] = new StationScripts.WaterScripts.WaterStation(clock, new DrinkRecipe { Name = "Вода", Steps = { StationId.Water, StationId.Serve } });
            stations[StationId.Refuse] = new StationScripts.RefuseScripts.RefuseStation(clock, new FocusTests.NoFocus(), 1);
            foreach (var trash in new[] { StationId.TrashGrounds, StationId.TrashCup, StationId.TrashMilk })
                stations[trash] = new RuleStation(trash, d => StationScripts.TrashScripts.TrashMechanic.CanThrow(trash, d));
            return new ClickCounterInput(new PointerComponent(), clock, new DragMechanic(new DragComponent(), new PointerComponent(), null),
                stations, new FocusTests.NoFocus(), feedback, () => new PantryStock(), new AddToCupSettings());
        }

        private static DrinkInProgress Done(DrinkRecipe recipe, params StationId[] steps)
        {
            var drink = new DrinkInProgress(recipe);
            foreach (var s in steps) drink.Apply(s, new StationResult());
            return drink;
        }

        /// <summary>Audit 2026-12-15 § 4: a wrong drop was silently sent back; now the same rule says why.</summary>
        [Test]
        public void Check_EarlyShot_SaysWhatComesFirst()
        {
            var input = StubInput(new NoFeedback());
            var drink = Done(Cappuccino(), StationId.TakeCoffee, StationId.Grind);
            var check = input.Check(DragItemKind.Portafilter, StationId.Extract, drink);
            Assert.IsFalse(check.Accepted);
            Assert.AreEqual(StationId.Extract, check.Step);
            Assert.AreEqual("Сначала спрессуйте кофе", check.Refusal);
            Assert.IsTrue(input.Check(DragItemKind.Portafilter, StationId.Tamp, drink).Accepted);
        }

        [Test]
        public void Check_WrongItem_RepeatedStep_Serve_ClickOnADropStation()
        {
            var input = StubInput(new NoFeedback());
            var drink = Done(Cappuccino(), StationId.TakeCoffee, StationId.Grind, StationId.Tamp);
            Assert.AreEqual("Банку кофе сюда не ставят", input.Check(DragItemKind.CoffeeJar, StationId.Tamp, drink).Refusal);
            Assert.AreEqual("Уже сделано: «Спрессовать»", input.Check(DragItemKind.Portafilter, StationId.Tamp, drink).Refusal);
            StringAssert.StartsWith("Сначала пролейте эспрессо", input.Check(DragItemKind.Cup, StationId.Serve, drink).Refusal);
            Assert.AreEqual("Перенесите сюда банку кофе или рожок", input.Check(null, StationId.Grind, drink).Refusal);
        }

        [Test]
        public void Check_MilkBeforeCoffee_IsFine_TheWaterOnce_RedoAfterTheBin()
        {
            var input = StubInput(new NoFeedback());
            var drink = new DrinkInProgress(Cappuccino());
            Assert.IsTrue(input.Check(DragItemKind.MilkCarton, StationId.Steam, drink).Accepted, "milk may come first");

            Assert.IsTrue(input.Check(null, StationId.Water, drink).Accepted);
            var watered = Done(Cappuccino());
            watered.Apply(StationId.Water, StationScripts.WaterScripts.WaterMechanic.Pour(new DrinkRecipe { Name = "Вода", Steps = { StationId.Water, StationId.Serve } }));
            Assert.AreEqual("Вода уже налита", input.Check(null, StationId.Water, watered).Refusal);

            var ground = Done(Cappuccino(), StationId.TakeCoffee, StationId.Grind);
            Assert.IsTrue(input.Check(DragItemKind.Portafilter, StationId.Trash, ground).Accepted);
            ground.Apply(StationId.TrashGrounds, StationScripts.TrashScripts.TrashMechanic.Throw(StationId.TrashGrounds, ground, 1));
            Assert.IsTrue(input.Check(DragItemKind.CoffeeJar, StationId.Grind, ground).Accepted, "redo: the coffee again");
            Assert.AreEqual("В рожке нечего выбрасывать", input.Check(DragItemKind.Portafilter, StationId.Trash, ground).Refusal);
        }

        [Test]
        public void Targets_AreExactlyWhatTheDropAccepts()
        {
            var input = StubInput(new NoFeedback());
            var drink = Done(Cappuccino(), StationId.TakeCoffee, StationId.Grind);

            var portafilter = input.Targets(drink, DragItemKind.Portafilter);
            CollectionAssert.AreEquivalent(new[] { StationId.Tamp, StationId.Trash }, portafilter);
            foreach (StationId target in System.Enum.GetValues(typeof(StationId)))
                Assert.AreEqual(input.Check(DragItemKind.Portafilter, target, drink).Accepted, portafilter.Contains(target), target.ToString());

            var idle = input.Targets(drink, null);
            CollectionAssert.Contains(idle, StationId.Tamp);
            CollectionAssert.Contains(idle, StationId.Steam);      // the milk carton
            CollectionAssert.Contains(idle, StationId.Water);
            CollectionAssert.Contains(idle, StationId.Refuse);
            CollectionAssert.DoesNotContain(idle, StationId.Extract, "the machine is not lit before the tamp (audit § 4)");
            CollectionAssert.DoesNotContain(idle, StationId.Serve);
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
            return (new ClickCounterInput(pointer, clock, drag, stations, new FocusTests.NoFocus(), new NoFeedback(), () => new PantryStock(), new AddToCupSettings()), steam, pointer, clock, drag);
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
            var input = new ClickCounterInput(pointer, clock, PortafilterTests.NewDrag(), stations, new FocusTests.NoFocus(), new NoFeedback(),
                () => new PantryStock(), new AddToCupSettings());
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
        public void ClickCounter_RefusedDrop_SaysWhy_CostsNothing_DoesNotFireAgain()
        {
            var feedback = new NoFeedback();
            var clock = new FrameClock();
            var drag = PortafilterTests.NewDrag();
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.Tamp, new StubStation(StationId.Tamp, clock, 3f) },
                { StationId.Extract, new StubStation(StationId.Extract, clock, 3f) },
                { StationId.Serve, new StubStation(StationId.Serve, clock, 3f) },
            };
            var input = new ClickCounterInput(new PointerComponent(), clock, drag, stations, new FocusTests.NoFocus(), feedback,
                () => new PantryStock(), new AddToCupSettings());
            var drink = new DrinkInProgress(new DrinkRecipe { Name = "Test", Steps = { StationId.Grind, StationId.Tamp, StationId.Extract, StationId.Serve } });
            drink.Apply(StationId.Grind, new StationResult());
            var item = NewItem(DragItemKind.Portafilter);

            var task = input.NextAction(drink, CancellationToken.None);
            Assert.AreEqual(1, feedback.TargetsShown, "the idle highlight at once");
            drag.Component.Drop = new ItemDrop { Item = item, Target = NewStationTarget(StationId.Extract) };
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Pending, task.Status);
            CollectionAssert.AreEqual(new[] { "Сначала спрессуйте кофе" }, feedback.Refusals);
            Assert.IsNull(drag.Component.Claimed);
            Assert.IsFalse(item.Locked);
            Assert.AreEqual(0, drink.Receipt.Lines.Count);
            drag.TickDrops();
            clock.Tick(0.016f);
            Assert.AreEqual(1, feedback.Refusals.Count, "not again on the next frame");

            drag.Component.Grabbed = item;
            clock.Tick(0.016f);
            Assert.AreEqual(DragItemKind.Portafilter, feedback.Carried);
            CollectionAssert.AreEquivalent(new[] { StationId.Tamp }, feedback.Accepted, "lit = accepted");
        }

        [Test]
        public void MilkCartonOverThePitcher_IsTheSteamStation()
        {
            var carton = NewItem(DragItemKind.MilkCarton);
            var pitcher = NewItem(DragItemKind.Pitcher);
            Assert.AreEqual(StationId.Steam, CarryRules.TargetOf(new ItemDrop { Item = carton, OnItem = pitcher }));
            Assert.IsNull(CarryRules.TargetOf(new ItemDrop { Item = NewItem(DragItemKind.CoffeeJar), OnItem = pitcher }), "only carton → pitcher");
            Assert.AreEqual(StationId.Grind, CarryRules.TargetOf(new ItemDrop { Item = carton, Target = NewStationTarget(StationId.Grind) }));
            Assert.IsNull(CarryRules.TargetOf(new ItemDrop { Item = carton }), "a miss");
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
