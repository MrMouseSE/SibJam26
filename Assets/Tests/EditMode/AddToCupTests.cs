using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PantryScripts;
using StationScripts.RefuseScripts;
using StationScripts.TrashScripts;
using StationScripts.WaterScripts;
using UnityEngine;

namespace Tests.EditMode
{
    /// <summary>«Добавить в чашку» (the glace): the portion gauge, the cup on the latte art spot, the stock, the shop.</summary>
    public class AddToCupTests
    {
        private static readonly AddToCupSettings Settings = new()
        {
            Items = { new CupIngredientDescription { Name = "мороженое", Plus = 8f, StartPortions = 2, Target = new Vector2(0.5f, 0.7f) } },
            Falloff = 0.3f,
            MaxPenalty = 4f
        };

        private static DrinkRecipe Glace() => new()
        {
            Name = "Гляссе",
            Steps = { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.AddToCup, StationId.Serve }
        };

        private static DrinkInProgress Shot(DrinkRecipe recipe)
        {
            var drink = new DrinkInProgress(recipe);
            foreach (var s in new[] { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract })
                if (recipe.Steps.Contains(s)) drink.Apply(s, new StationResult());
            return drink;
        }

        private class FakeLatteView : ILatteArtView
        {
            public readonly List<string> Calls = new();
            public void Open(LatteArtSettings s) => Calls.Add("Open");
            public void PlaceCup(DragItem cup) => Calls.Add("PlaceCup");
            public void PlacePitcher(DragItem pitcher) => Calls.Add("PlacePitcher");
            public void ShowPatternChoice() { }
            public void OpenPour(Vector2 target) => Calls.Add("OpenPour");
            public void OpenAdd(string ingredient, Vector2 target, IReadOnlyList<int> portions) => Calls.Add("OpenAdd");
            public void PlaceIngredient(DragItem item) => Calls.Add("PlaceIngredient");
            public void ShowFill(float fill) { }
            public void ShowPourResult(string text) => Calls.Add("Result");
            public void ShowHint(string text) => Calls.Add("Hint:" + text);
            public void FinishCup(Sprite sprite) { }
            public void ReleaseCup() => Calls.Add("ReleaseCup");
            public void ShowPattern(IReadOnlyList<Vector2> dots) { }
            public Vector2 CupPoint(Vector2 viewport) => viewport;
            public void ShowPour(Vector2 cupPoint, IReadOnlyList<bool> reached) { }
            public void ShowResult(string text, LattePattern p, LatteTier tier) { }
            public void Close() => Calls.Add("Close");
        }

        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        /// <summary>A glace week: the menu of one glace, the ice cream (index 0) at the given portions.</summary>
        private (RunDescription d, PlaceState place, RunState run) GlaceWeek(int iceCream)
        {
            var d = ScriptableObject.CreateInstance<RunDescription>();
            _created.Add(d);
            d.Menu.Clear();
            d.Menu.Add(Glace());
            d.AddToCup = new AddToCupSettings
            {
                Items = { new CupIngredientDescription { Name = "мороженое", Plus = 8f, StartPortions = 2, Target = new Vector2(0.5f, 0.7f) },
                          new CupIngredientDescription { Name = "шоколад", Plus = 6f, StartPortions = 2, Target = new Vector2(0.4f, 0.6f) } },
                FillSeconds = 1f, AutoStopFill = 1.25f, ResultSeconds = 0f, Falloff = 0.3f, MaxPenalty = 4f
            };
            var place = new PlaceState(0, 1, 100);
            place.Stock.Jars.Add(5);
            place.Stock.Milks.Add(5);
            place.Stock.CupIngredients.Add(iceCream);
            place.Stock.CupIngredients.Add(3);
            return (d, place, new RunState { Recipes = { 0 } });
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

        [Test]
        public void HasCupIngredient_OnlyTheRecipesOwnPortionCounts()
        {
            var stock = new PantryStock();
            stock.Jars.Add(0);   // no coffee at all: does not block the ingredient
            stock.Milks.Add(0);
            stock.CupIngredients.Add(0);
            stock.CupIngredients.Add(4);   // another recipe's ingredient
            Assert.IsFalse(PantryMechanic.HasCupIngredient(stock, Shot(Glace())), "0 portions");

            stock.CupIngredients[0] = 1;
            Assert.IsTrue(PantryMechanic.HasCupIngredient(stock, Shot(Glace())), "1 portion");

            var mocha = Glace();
            mocha.Ingredient = 1;
            stock.CupIngredients[0] = 0;
            Assert.IsTrue(PantryMechanic.HasCupIngredient(stock, Shot(mocha)), "its own ingredient is there");

            var done = Shot(Glace());
            done.Apply(StationId.AddToCup, new StationResult());
            Assert.IsTrue(PantryMechanic.HasCupIngredient(stock, done), "already in the cup at 0 left");
            var espresso = new DrinkInProgress(new DrinkRecipe { Name = "Эспрессо", Steps = { StationId.Extract, StationId.Serve } });
            Assert.IsTrue(PantryMechanic.HasCupIngredient(stock, espresso), "no such step");
        }

        [Test]
        public void LastPortionTrashedWithTheCup_TheStepCannotStartAgain()
        {
            var stock = new PantryStock();
            stock.CupIngredients.Add(1);
            var drink = Shot(Glace());
            PantryMechanic.Consume(stock, DragItemKind.CupIngredient, 0);
            drink.Apply(StationId.AddToCup, new StationResult());
            drink.Apply(StationId.TrashCup, TrashMechanic.Throw(StationId.TrashCup, drink, 1));

            Assert.IsFalse(drink.Done.Contains(StationId.AddToCup), "the step is undone with the cup");
            Assert.IsFalse(PantryMechanic.HasCupIngredient(stock, drink), "the spent portion does not come back");
            Assert.AreEqual(0, stock.CupIngredients[0]);
        }

        [Test]
        public void EmptyIngredient_StationDoesNotTakeTheCup()
        {
            var (d, place, run) = GlaceWeek(0);
            var station = new AddToCupStation(new PointerComponent(), PortafilterTests.NewDrag(), new FrameClock(), d, null, null,
                () => run, () => place);
            Assert.IsFalse(station.CanUse(Shot(Glace())), "0 portions");
            place.Stock.CupIngredients[0] = 1;
            Assert.IsTrue(station.CanUse(Shot(Glace())), "1 portion");
        }

        /// <summary>Audit 2026-12-15 § 1: the cup on the latte art spot with no ice cream left hung the shift.</summary>
        [Test]
        public void ClickCounter_CupOnEmptyIngredient_CupStaysFree_WaterAndRefuseStillWork()
        {
            var (d, place, run) = GlaceWeek(0);
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var drag = PortafilterTests.NewDrag();
            var water = new WaterStation(clock, new DrinkRecipe { Name = "Вода", Steps = { StationId.Water, StationId.Serve } });
            var refuse = new RefuseStation(clock, new FocusTests.NoFocus(), 1);
            var stations = new Dictionary<StationId, IStation>
            {
                { StationId.AddToCup, new AddToCupStation(pointer, drag, clock, d, new FakeLatteView(), new FocusTests.NoFocus(),
                    () => run, () => place) },
                { StationId.Water, water },
                { StationId.Refuse, refuse },
            };
            var input = new ClickCounterInput(pointer, clock, drag, stations, new FocusTests.NoFocus(), new CarryTests.NoFeedback(),
                () => place.Stock, d.AddToCup);
            var drink = Shot(Glace());
            var cup = NewItem(DragItemKind.Cup);

            var task = input.NextAction(drink, CancellationToken.None);
            drag.Component.Drop = new ItemDrop { Item = cup, Target = NewStationTarget(StationId.LatteArt) };
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Pending, task.Status, "the empty step is not entered");
            Assert.IsNull(drag.Component.Claimed);
            Assert.IsFalse(cup.Locked, "the cup goes back");
            Assert.AreEqual(0, place.Stock.CupIngredients[0]);
            Assert.IsFalse(drink.Done.Contains(StationId.AddToCup));

            drag.TickDrops();   // the next frame of the pointer: the unclaimed drop does not fire again
            Assert.IsNull(drag.Component.Drop);
            pointer.Clicked = NewStationTarget(StationId.Water);
            clock.Tick(0.016f);
            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreSame(water, task.GetAwaiter().GetResult());

            pointer.Clicked = NewStationTarget(StationId.Refuse);
            var second = input.NextAction(drink, CancellationToken.None);
            clock.Tick(0.016f);
            Assert.AreSame(refuse, second.GetAwaiter().GetResult());
        }

        [Test]
        public void OnePortion_TheStepSpendsExactlyOne()
        {
            var (d, place, run) = GlaceWeek(1);
            var clock = new FrameClock();
            var pointer = new PointerComponent();
            var drag = PortafilterTests.NewDrag();
            var view = new FakeLatteView();
            var station = new AddToCupStation(pointer, drag, clock, d, view, new FocusTests.NoFocus(), () => run, () => place);
            drag.Component.Claimed = NewItem(DragItemKind.Cup);

            var task = station.Use(Shot(Glace()), CancellationToken.None);
            clock.Tick(0.016f);
            PortafilterTests.SetDrop(drag, DragItemKind.CupIngredient, ControlId.LattePitcher, _created);
            clock.Tick(0.016f);
            Assert.IsTrue(view.Calls.Contains("PlaceIngredient"));
            pointer.Held = true;
            clock.Tick(0.016f);
            clock.Tick(0.6f);   // fill 0.6: inside the band
            pointer.Held = false;
            for (var frame = 0; frame < 10 && task.Status == UniTaskStatus.Pending; frame++) clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreEqual(0, place.Stock.CupIngredients[0], "exactly one portion");
            Assert.AreEqual(3, place.Stock.CupIngredients[1], "the other ingredient untouched");
            Assert.IsFalse(station.CanUse(Shot(Glace())), "the next glace has none");
        }

        [TestCase(0.6f, 8f)]     // inside the band: the full plus
        [TestCase(0.35f, 4f)]    // 0.15 under: half of it
        [TestCase(0.85f, 4f)]    // 0.15 over: half of it
        [TestCase(0.2f, 0f)]     // at Falloff: nothing
        [TestCase(1.25f, -10f / 3f)] // 0.55 over: a minus
        [TestCase(1.6f, -4f)]    // farther: the worst minus, no lower
        public void Evaluate_PlusFallsOffOutsideTheBand(float fill, float plus)
        {
            var result = AddToCupMechanic.Evaluate(Settings, Settings.Items[0], fill);
            Assert.AreEqual(plus, result.Lines.Single().Plus, 1e-4f);
            CollectionAssert.Contains(result.Tags, "мороженое");
        }

        [Test]
        public void CupOnLatteSpot_AddsToCup_ThenMilkIfTheRecipeHasIt()
        {
            var glace = Shot(Glace());
            Assert.AreEqual(StationId.AddToCup, CarryRules.StepFor(DragItemKind.Cup, StationId.LatteArt, glace));

            var recipe = Glace();
            recipe.Steps.Insert(recipe.Steps.IndexOf(StationId.Serve), StationId.PourMilk);
            var withMilk = Shot(recipe);
            Assert.AreEqual(StationId.AddToCup, CarryRules.StepFor(DragItemKind.Cup, StationId.LatteArt, withMilk));
            withMilk.Apply(StationId.AddToCup, new StationResult());
            Assert.AreEqual(StationId.PourMilk, CarryRules.StepFor(DragItemKind.Cup, StationId.LatteArt, withMilk));

            var latte = Shot(new DrinkRecipe { Name = "Латте", Steps = { StationId.Extract, StationId.LatteArt, StationId.Serve } });
            Assert.AreEqual(StationId.LatteArt, CarryRules.StepFor(DragItemKind.Cup, StationId.LatteArt, latte));
        }

        [Test]
        public void AddToCup_WaitsForTheShot_AndStartsOnlyByDrop()
        {
            var drink = new DrinkInProgress(Glace());
            Assert.IsFalse(StationRules.CanDo(drink, StationId.AddToCup));
            Assert.IsTrue(StationRules.CanDo(Shot(Glace()), StationId.AddToCup));
            Assert.IsTrue(CarryRules.StartsByDrop(StationId.AddToCup, drink));
        }

        [Test]
        public void TrashedCup_LosesWhatWasAdded()
        {
            var drink = Shot(Glace());
            drink.Apply(StationId.AddToCup, new StationResult());
            drink.Apply(StationId.TrashCup, TrashMechanic.Throw(StationId.TrashCup, drink, 1));
            Assert.IsFalse(drink.Done.Contains(StationId.AddToCup));
            Assert.IsFalse(drink.Done.Contains(StationId.Extract));
        }

        [Test]
        public void NoIceCream_TheGlaceCannotBeFinished()
        {
            var stock = new PantryStock();
            stock.Jars.Add(5);
            stock.Milks.Add(5);
            stock.CupIngredients.Add(1);
            var drink = new DrinkInProgress(Glace());
            Assert.IsTrue(PantryMechanic.CanFinish(stock, drink));

            PantryMechanic.Consume(stock, DragItemKind.CupIngredient, 0);
            Assert.AreEqual(0, stock.CupIngredients[0]);
            Assert.IsFalse(PantryMechanic.CanFinish(stock, drink), "water instead");

            drink = Shot(Glace());
            drink.Apply(StationId.AddToCup, new StationResult());
            Assert.IsTrue(PantryMechanic.CanFinish(stock, drink), "already in the cup");
        }

        [Test]
        public void CloseUp_ShowsOnlyIngredientsOfOpenRecipes()
        {
            var d = ScriptableObject.CreateInstance<RunDescription>();
            d.Menu.Clear();
            d.Menu.Add(Glace());
            var mocha = Glace();
            mocha.Name = "Мокко";
            mocha.Ingredient = 1;
            d.Menu.Add(mocha);
            var run = new RunState { Recipes = { 1 } };

            CollectionAssert.AreEqual(new[] { 0, 5 }, AddToCupMechanic.Shown(d, run, new[] { 3, 5 }));
            run.Recipes.Add(0);
            CollectionAssert.AreEqual(new[] { 3, 5 }, AddToCupMechanic.Shown(d, run, new[] { 3, 5 }));
            Object.DestroyImmediate(d);
        }

        [Test]
        public void IngredientThenMilk_OnTheSameSpot_AutoPlayOrderIsValid()
        {
            var mocha = Glace();
            mocha.Steps.Insert(mocha.Steps.IndexOf(StationId.Serve), StationId.TakeMilk);
            mocha.Steps.Insert(mocha.Steps.IndexOf(StationId.Serve), StationId.Steam);
            mocha.Steps.Insert(mocha.Steps.IndexOf(StationId.Serve), StationId.PourMilk);
            var drink = Shot(mocha);
            drink.Apply(StationId.TakeMilk, new StationResult());
            drink.Apply(StationId.Steam, new StationResult());
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Serve));
            Assert.AreEqual(StationId.AddToCup, CarryRules.LatteSpotStep(drink), "milk ready, still the ingredient first");
            drink.Apply(StationId.AddToCup, new StationResult());
            Assert.AreEqual(StationId.PourMilk, CarryRules.LatteSpotStep(drink));
        }

        [Test]
        public void IceCreamIsSold_OnlyWhileTheGlaceIsOpen()
        {
            var d = ScriptableObject.CreateInstance<RunDescription>();
            d.Menu.Clear();
            d.Menu.Add(new DrinkRecipe { Name = "Эспрессо", Steps = { StationId.Extract, StationId.Serve } });
            d.Menu.Add(Glace());
            d.AddToCup = Settings;
            var iceCream = new ShopLot { Kind = ShopLotKind.CupIngredient, Index = 0, Portions = 4, Price = 10 };
            var jar = new ShopLot { Kind = ShopLotKind.CoffeeJar, Index = 0, Portions = 4, Price = 10 };
            var run = new RunState { Recipes = { 0 } };

            Assert.IsFalse(ShopMechanic.OnSale(d, run)(iceCream));
            Assert.IsTrue(ShopMechanic.OnSale(d, run)(jar));
            run.Recipes.Add(1);
            Assert.IsTrue(ShopMechanic.OnSale(d, run)(iceCream));

            var settings = new ShopSettings { Catalog = new System.Collections.Generic.List<ShopLot> { iceCream, jar }, LotsPerEvening = 1 };
            run.Recipes.Remove(1);
            for (var seed = 0; seed < 20; seed++)
                Assert.AreEqual(ShopLotKind.CoffeeJar, ShopMechanic.Offer(settings, new EquipmentScripts.EquipmentSettings(),
                    new DifficultyScripts.PlaceDifficulty(), new SeededRandom(seed), ShopMechanic.OnSale(d, run)).Lots.Single().Kind);
            Object.DestroyImmediate(d);
        }
    }
}
