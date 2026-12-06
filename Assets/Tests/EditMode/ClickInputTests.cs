using System.Collections.Generic;
using System.Threading;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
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
            var grind = new StubStation(StationId.Grind, clock);
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.Grind, grind },
                { StationId.Steam, new StubStation(StationId.Steam, clock) },
                { StationId.Serve, new StubStation(StationId.Serve, clock) },
            };
            var drink = new DrinkInProgress(new DrinkRecipe
            {
                Name = "Test",
                Steps = { StationId.Grind, StationId.Serve }
            });
            var input = new ClickCounterInput(pointer, clock, stations);

            var task = input.NextAction(drink, CancellationToken.None);
            pointer.Clicked = NewTarget(ClickTargetKind.Station, StationId.Steam);
            clock.Tick(0.016f);
            Assert.AreNotEqual(UniTaskStatus.Succeeded, task.Status);

            pointer.Clicked = NewTarget(ClickTargetKind.Station, StationId.Grind);
            clock.Tick(0.016f);
            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreSame(grind, task.GetAwaiter().GetResult());
        }

        [Test]
        public void StubServe_OnlyAfterOtherRecipeSteps()
        {
            var clock = new FrameClock();
            var serve = new StubStation(StationId.Serve, clock);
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
        public void ClickOrder_WaitsForClickOnCustomer()
        {
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var description = ScriptableObject.CreateInstance<RunDescription>();
            _created.Add(description);
            var recipe = new DrinkRecipe { Name = "Espresso", BasePrice = 10, Steps = { StationId.Serve } };
            description.Menu.Add(recipe);
            var order = new ClickOrderStation(pointer, description, () => new SeededRandom(1), clock);

            var task = order.TakeOrder(CancellationToken.None);
            pointer.Clicked = NewTarget(ClickTargetKind.Station, StationId.Grind);
            clock.Tick(0.016f);
            Assert.AreNotEqual(UniTaskStatus.Succeeded, task.Status);

            pointer.Clicked = NewTarget(ClickTargetKind.Customer);
            clock.Tick(0.016f);
            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreSame(recipe, task.GetAwaiter().GetResult().Recipe);
        }
    }
}
