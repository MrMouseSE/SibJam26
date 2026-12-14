using System.Linq;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.PantryScripts;
using StationScripts.TrashScripts;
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
