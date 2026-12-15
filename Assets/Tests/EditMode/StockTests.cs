using System;
using System.Collections.Generic;
using System.IO;
using HypeScripts;
using NUnit.Framework;
using PointerScripts;
using QueueScripts;
using RunScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;
using StationScripts.ServeScripts;
using StationScripts.WaterScripts;
using UnityEngine;

namespace Tests.EditMode
{
    /// <summary>The cafe stock: start portions, spending, empty items; water when an ingredient runs out.</summary>
    public class StockTests
    {
        private static PantryStock NewStock(int jar = 2, int milk = 1)
        {
            var stock = new PantryStock();
            stock.Jars.AddRange(new[] { jar, jar, jar });
            stock.Milks.AddRange(new[] { milk, milk });
            stock.Cookies = 1;
            stock.Chocolates = 0;
            return stock;
        }

        [Test]
        public void FillStart_TakesStartPortionsOfEveryItem()
        {
            var pantry = new PantrySettings();
            pantry.Jars[1].StartPortions = 7;
            var serve = new ServeSettings { StartCookies = 4, StartChocolates = 2 };
            var stock = NewStock();

            var additives = new AdditiveSettings { Items = { new AdditiveDescription { StartPortions = 5 } } };
            var cupIngredients = new AddToCupSettings { Items = { new CupIngredientDescription { StartPortions = 3 } } };
            PantryMechanic.FillStart(stock, pantry, serve, additives, cupIngredients);

            Assert.AreEqual(new[] { 5 }, stock.Additives);
            Assert.AreEqual(new[] { 3 }, stock.CupIngredients);
            Assert.AreEqual(pantry.Jars.Count, stock.Jars.Count);
            Assert.AreEqual(pantry.Milks.Count, stock.Milks.Count);
            Assert.AreEqual(7, stock.Jars[1]);
            Assert.AreEqual(4, stock.Cookies);
            Assert.AreEqual(2, stock.Chocolates);
        }

        [Test]
        public void Consume_SpendsOnePortionOfThatItemOnly()
        {
            var stock = NewStock();

            PantryMechanic.Consume(stock, DragItemKind.CoffeeJar, 1);
            PantryMechanic.Consume(stock, DragItemKind.MilkCarton, 0);
            PantryMechanic.Consume(stock, DragItemKind.Cookie, 0);

            CollectionAssert.AreEqual(new[] { 2, 1, 2 }, stock.Jars);
            CollectionAssert.AreEqual(new[] { 0, 1 }, stock.Milks);
            Assert.AreEqual(0, stock.Cookies);
        }

        [Test]
        public void Consume_FromEmpty_IsALogicError_NeverBelowZero()
        {
            var stock = NewStock(jar: 0);

            Assert.Throws<InvalidOperationException>(() => PantryMechanic.Consume(stock, DragItemKind.CoffeeJar, 0));
            Assert.Throws<InvalidOperationException>(() => PantryMechanic.Consume(stock, DragItemKind.Chocolate, 0));
            Assert.AreEqual(0, stock.Jars[0]);
            Assert.AreEqual(0, stock.Chocolates);
        }

        [Test]
        public void EmptyItem_CannotBeGrabbed()
        {
            var go = new GameObject("jar");
            var item = go.AddComponent<DragItem>();

            Assert.IsTrue(DragMechanic.CanGrab(item));
            item.Empty = true;
            Assert.IsFalse(DragMechanic.CanGrab(item));
            item.Empty = false;
            item.Locked = true;
            Assert.IsFalse(DragMechanic.CanGrab(item));
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void PickAvailable_PrefersGivenThenFirstWithPortions()
        {
            Assert.AreEqual(1, PantryMechanic.PickAvailable(new List<int> { 3, 1, 3 }, 1));
            Assert.AreEqual(2, PantryMechanic.PickAvailable(new List<int> { 0, 0, 3 }, 1));
            Assert.AreEqual(-1, PantryMechanic.PickAvailable(new List<int> { 0, 0, 0 }, 1));
        }

        private static DrinkRecipe Latte() => new()
        {
            Name = "Латте", BasePrice = 50,
            Steps = { StationId.TakeCoffee, StationId.Grind, StationId.TakeMilk, StationId.Steam, StationId.Serve }
        };

        private static DrinkRecipe Water() => new() { Name = "Вода", BasePrice = 5, Steps = { StationId.Water, StationId.Serve } };

        [Test]
        public void CanFinish_NeedsStockOnlyForIngredientStepsNotDoneYet()
        {
            var drink = new DrinkInProgress(Latte());
            var stock = NewStock(jar: 1, milk: 0);

            Assert.IsFalse(PantryMechanic.CanFinish(stock, drink)); // no milk at all
            stock.Milks[1] = 1;
            Assert.IsTrue(PantryMechanic.CanFinish(stock, drink));

            drink.Apply(StationId.TakeCoffee, new StationResult());
            stock.Jars.Clear();
            stock.Jars.AddRange(new[] { 0, 0, 0 });
            Assert.IsTrue(PantryMechanic.CanFinish(stock, drink)); // the coffee is in the hopper already
        }

        [Test]
        public void Missing_NamesWhatTheDrinkStillNeeds_ForTheTicket()
        {
            var cup = new AddToCupSettings { Items = { new CupIngredientDescription { Name = "мороженое" } } };
            var glace = new DrinkRecipe
            {
                Name = "Гляссе", Steps = { StationId.TakeCoffee, StationId.Grind, StationId.Extract, StationId.AddToCup, StationId.Serve }
            };
            var stock = NewStock(jar: 1, milk: 0);
            stock.CupIngredients.Add(0);

            CollectionAssert.AreEqual(new[] { "мороженое" }, PantryMechanic.Missing(stock, new DrinkInProgress(glace), cup),
                "no milk in the glace: only the ice cream is missing");
            CollectionAssert.AreEqual(new[] { "молоко" }, PantryMechanic.Missing(stock, new DrinkInProgress(Latte()), cup));

            stock.CupIngredients[0] = 1;
            CollectionAssert.IsEmpty(PantryMechanic.Missing(stock, new DrinkInProgress(glace), cup));
        }

        [Test]
        public void Water_AtHandMidDrink_PoursTheCupOut()
        {
            var drink = new DrinkInProgress(Latte());
            var coffee = new StationResult();
            coffee.Lines.Add(ReceiptLine.Add("Взять кофе", 3f));
            coffee.Tags.Add("Средняя обжарка");
            coffee.Values[DrinkValues.GrindTarget] = 0.5f;
            drink.Apply(StationId.TakeCoffee, coffee);

            Assert.IsTrue(WaterMechanic.CanPour(drink));
            var water = Water();
            drink.Apply(StationId.Water, WaterMechanic.Pour(water));

            Assert.AreSame(water, drink.Recipe);
            Assert.AreEqual("Латте", drink.Order.Name);
            Assert.IsFalse(drink.IsAsOrdered);
            Assert.AreEqual(5f, drink.Receipt.Base);
            CollectionAssert.AreEquivalent(new[] { StationId.Water }, drink.Done);
            Assert.AreEqual(0f, ServeMechanic.Quality(drink));
            Assert.IsFalse(drink.Values.ContainsKey(DrinkValues.GrindTarget));
            Assert.IsFalse(WaterMechanic.CanPour(drink)); // water once
            Assert.IsTrue(StationRules.CanDo(drink, StationId.Serve));
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Grind));
        }

        [Test]
        public void ServingWater_NeverSatisfies_EvenAboveExpectation()
        {
            var run = ScriptableObject.CreateInstance<RunDescription>();
            run.Hype.Bands.Add(new HypeBand { Name = "Норма", MinHype = 0, PayMultiplier = 1f });
            var serving = new ServeMechanic(run, new HypeMechanic(run.Hype));
            var place = new PlaceState(0, 1, 100);
            var guest = new Guest(new GuestTypeInfo { Name = "Пенсионер" }, Latte(), "s", 5, 0f);
            var drink = new DrinkInProgress(guest.Order);
            drink.Apply(StationId.Water, WaterMechanic.Pour(Water()));
            var serve = new StationResult();
            serve.Lines.Add(ReceiptLine.Add("Подача", 10f));
            drink.Apply(StationId.Serve, serve);

            var satisfied = serving.Settle(guest, drink, place);

            Assert.IsFalse(satisfied);
            Assert.IsFalse(drink.Receipt.Lines.Exists(l => l.Label == "Чаевые"));
            Assert.IsTrue(drink.Receipt.Lines.Exists(l => l.Label.Contains("Латте")));
            UnityEngine.Object.DestroyImmediate(run);
        }

        [Test]
        public void StartWeek_FillsStartStock_RollbackRestoresIt()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            var description = ScriptableObject.CreateInstance<RunDescription>();
            description.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            var store = new RunSaveStore(path);
            var mechanic = new RunMechanic(description, store, new FixedSeeds());
            mechanic.LoadOrNew();

            mechanic.StartWeek();
            var start = new List<int>(mechanic.Place.Stock.Jars);
            Assert.AreEqual(description.Pantry.Jars[0].StartPortions, start[0]);
            PantryMechanic.Consume(mechanic.Place.Stock, DragItemKind.CoffeeJar, 0);
            mechanic.Place.Stock.Cookies = 0;
            mechanic.EndDay();
            mechanic.RollbackWeek();
            mechanic.StartWeek(); // the replayed week

            CollectionAssert.AreEqual(start, mechanic.Place.Stock.Jars);
            Assert.AreEqual(description.Serve.StartCookies, mechanic.Place.Stock.Cookies);
            store.Delete(); // with the copy (.bak)
            UnityEngine.Object.DestroyImmediate(description);
        }

        private class FixedSeeds : ISeedSource
        {
            private int _next;

            public int NextSeed() => ++_next;
        }
    }
}
