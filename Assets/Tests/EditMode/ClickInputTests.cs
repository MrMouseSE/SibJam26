using System.Collections.Generic;
using System.Threading;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
using QueueScripts;
using RunScripts;
using StationScripts;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace Tests.EditMode
{
    public class ClickInputTests
    {
        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private ClickTarget NewTarget(ClickTargetKind kind, StationId station = StationId.Order)
        {
            var go = new GameObject("target");
            _created.Add(go);
            var target = go.AddComponent<ClickTarget>();
            target.Kind = kind;
            target.Station = station;
            return target;
        }

        [Test]
        public void ClickCounter_IgnoresToolNotInRecipe_ReturnsUsableTool()
        {
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var milk = new StubStation(StationId.TakeMilk, clock, 3f);
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.TakeMilk, milk },
                { StationId.LatteArt, new StubStation(StationId.LatteArt, clock, 3f) },
                { StationId.Serve, new StubStation(StationId.Serve, clock, 3f) },
            };
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Test",
                Steps = { StationId.TakeMilk, StationId.Serve }
            });
            var input = new ClickCounterInput(pointer, clock, new DragMechanic(new DragComponent(), pointer, null), stations, new FocusTests.NoFocus(),
                new CarryTests.NoFeedback(), () => new StationScripts.PantryScripts.PantryStock(), new StationScripts.AddToCupScripts.AddToCupSettings());

            var task = input.NextAction(drink, CancellationToken.None);
            pointer.Clicked = NewTarget(ClickTargetKind.Station, StationId.LatteArt);
            clock.Tick(0.016f);
            Assert.AreNotEqual(UniTaskStatus.Succeeded, task.Status);

            pointer.Clicked = NewTarget(ClickTargetKind.Station, StationId.TakeMilk);
            clock.Tick(0.016f);
            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreSame(milk, task.GetAwaiter().GetResult());
        }

        [Test]
        public void StubServe_OnlyAfterOtherRecipeSteps()
        {
            var clock = new FrameClock();
            var serve = new StubStation(StationId.Serve, clock, 3f);
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Test",
                Steps = { StationId.Grind, StationId.Serve }
            });

            Assert.IsFalse(serve.CanUse(drink), "an empty cup must not be served");
            drink.Apply(StationId.Grind, new StationResult());
            Assert.IsTrue(serve.CanUse(drink));
        }

        [Test]
        public void ClickOrder_WaitsForClickOnCustomer_ReturnsGuestOfSlot()
        {
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var recipe = new DrinkRecipe { Name = "Espresso", BasePrice = 10, Steps = { StationId.Serve } };
            var type = new GuestTypeInfo();
            var queue = new List<Guest>
            {
                new Guest(type, recipe, "A", 5, 1f),
                new Guest(type, recipe, "B", 5, 1f),
            };
            var order = new ClickOrderStation(pointer, clock);

            var task = order.ChooseGuest(queue, CancellationToken.None);
            pointer.Clicked = NewTarget(ClickTargetKind.Station, StationId.Grind);
            clock.Tick(0.016f);
            Assert.AreNotEqual(UniTaskStatus.Succeeded, task.Status);

            var customer = NewTarget(ClickTargetKind.Customer);
            customer.QueueSlot = 5; // an empty slot of the line
            pointer.Clicked = customer;
            clock.Tick(0.016f);
            Assert.AreNotEqual(UniTaskStatus.Succeeded, task.Status);

            customer.QueueSlot = 1;
            clock.Tick(0.016f);
            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreSame(queue[1], task.GetAwaiter().GetResult());
        }
    }
}
