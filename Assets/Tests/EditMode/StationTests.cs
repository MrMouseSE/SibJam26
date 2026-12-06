using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using NUnit.Framework;
using StationScripts;

namespace Tests.EditMode
{
    public class StationTests
    {
        [Test]
        public void Receipt_Total_FollowsFormula()
        {
            var receipt = new Receipt { Base = 30f };
            receipt.Lines.Add(ReceiptLine.Add("a", 10f));
            receipt.Lines.Add(ReceiptLine.Add("b", 5f));
            receipt.Lines.Add(ReceiptLine.Multiply("c", 2f));
            receipt.Lines.Add(ReceiptLine.Multiply("d", 1.5f));

            Assert.AreEqual(135f, receipt.Total, 1e-4f);
        }

        private static async UniTask ServeAll(DrinkInProgress drink, ICounterInput counter, FrameClock clock,
            List<StationId> order, CancellationToken ct)
        {
            while (!drink.IsServed)
            {
                var station = await counter.NextAction(drink, ct);
                var task = station.Use(drink, ct);
                clock.Tick(0.016f);
                drink.Apply(station.Id, await task);
                order.Add(station.Id);
            }
        }

        [Test]
        public void AutoCounter_StubStations_ServeDrinkInRecipeOrder()
        {
            var clock = new FrameClock();
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.TakeCoffee, new StubStation(StationId.TakeCoffee, clock, 3f) },
                { StationId.Grind, new StubStation(StationId.Grind, clock, 3f) },
                { StationId.Serve, new StubStation(StationId.Serve, clock, 3f) },
            };
            var recipe = new DrinkRecipe
            {
                Name = "Test",
                BasePrice = 10,
                Steps = { StationId.TakeCoffee, StationId.Grind, StationId.Serve }
            };
            var drink = new DrinkInProgress(recipe);
            var counter = new AutoCounterInput(stations);
            var order = new List<StationId>();

            var task = ServeAll(drink, counter, clock, order, CancellationToken.None);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            CollectionAssert.AreEqual(recipe.Steps, order);
            Assert.AreEqual(3, drink.Receipt.Lines.Count);
        }
    }
}
