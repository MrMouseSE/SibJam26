using System.IO;
using System.Linq;
using HypeScripts;
using NUnit.Framework;
using QueueScripts;
using RecipeScripts;
using RegularsScripts;
using RunScreenScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using UnityEngine;

namespace Tests.EditMode
{
    /// <summary>The recipe progression (Docs/Progression.md, stage 1): starters, signature recipes opened with the cafe.</summary>
    public class RecipeTests
    {
        private RunDescription _d;
        private string _path;

        [SetUp]
        public void SetUp()
        {
            _d = ScriptableObject.CreateInstance<RunDescription>();
            _d.Menu.Add(new DrinkRecipe { Name = "Эспрессо", BasePrice = 10, Starter = true, Steps = { StationId.Serve } });
            _d.Menu.Add(new DrinkRecipe { Name = "Капучино", BasePrice = 20, Starter = true, Steps = { StationId.Serve } });
            _d.Menu.Add(new DrinkRecipe { Name = "Гляссе", BasePrice = 40, Steps = { StationId.Serve } });
            _d.Menu.Add(new DrinkRecipe { Name = "Мокко", BasePrice = 45, Steps = { StationId.Serve } });
            _d.Places.Add(new PlaceInfo { Name = "Первая", BuyoutPrice = 100 });
            _d.Places.Add(new PlaceInfo { Name = "Пляж", BuyoutPrice = 100, Recipe = "Гляссе", Act = 1 });
            _d.Places.Add(new PlaceInfo { Name = "Каток", BuyoutPrice = 100, Recipe = "Мокко", Act = 1 });
            _d.Places.Add(new PlaceInfo { Name = "Второй пляж", BuyoutPrice = 100, Recipe = "Гляссе", Act = 2 });
            _d.Hype.Bands.Add(new HypeBand { Name = "Норма", MinHype = 0f, PayMultiplier = 1f, StartExpectation = 10f });
            _d.Guests.Add(new GuestTypeInfo { Name = "Тест", Patience = 10, Sprites = { "A", "B", "C" } });
            _d.Regulars.Names.Add(new RegularName { Sprite = "A", Name = "Аня" });
            _path = Path.Combine(Application.temporaryCachePath, "recipe_test_run.json");
            new RunSaveStore(_path).Delete(); // with the copy (.bak): a leftover copy would load the last test's run
        }

        [TearDown]
        public void TearDown()
        {
            new RunSaveStore(_path).Delete();
            File.Delete(_path + ".broken");
            Object.DestroyImmediate(_d);
        }

        private RunMechanic NewRun()
        {
            var mech = new RunMechanic(_d, new RunSaveStore(_path), new Seeds());
            mech.LoadOrNew();
            return mech;
        }

        [Test]
        public void NewRun_OpensOnlyTheStarters()
        {
            CollectionAssert.AreEqual(new[] { 0, 1 }, NewRun().Run.Recipes);
        }

        [Test]
        public void ChoosingTheCafe_OpensItsRecipe_ForItsOwnWeek()
        {
            var mech = NewRun();
            mech.Run.PlaceIndex = 1;   // moved to the beach
            mech.StartWeek();

            CollectionAssert.Contains(mech.Run.Recipes, 2, "the week on the beach is played with the glace");
            Assert.IsTrue(new RunSaveStore(_path).TryLoad(out var saved));
            CollectionAssert.Contains(saved.Recipes, 2, "opened before the week start is saved");
        }

        [Test]
        public void FailedWeek_KeepsTheRecipe()
        {
            var mech = NewRun();
            mech.Run.PlaceIndex = 1;
            mech.StartWeek();
            mech.RollbackWeek();
            mech.StartWeek();

            Assert.AreEqual(1, mech.Run.Recipes.Count(r => r == 2));
        }

        [Test]
        public void ACafeWithAnOpenRecipe_BringsNothingNew()
        {
            var run = RunMechanic.NewRun(_d, 1);
            Assert.AreEqual(2, RecipeMechanic.Open(_d, run, 1));
            Assert.AreEqual(-1, RecipeMechanic.Open(_d, run, 3), "the glace is open already");
            Assert.AreEqual(-1, RecipeMechanic.Open(_d, run, 0), "the first cafe has no signature recipe");
            Assert.AreEqual(3, run.Recipes.Count);
        }

        [Test]
        public void OldSave_StartsANewRun()
        {
            new RunSaveStore(_path).Save(new RunState { PlaceIndex = 2 });   // Format 0: before the recipes
            var mech = NewRun();
            Assert.AreEqual(0, mech.Run.PlaceIndex);
            Assert.AreEqual(RunState.CurrentFormat, mech.Run.Format);
        }

        [Test]
        public void Strangers_OrderOnlyOpenRecipes_TheSignatureOneMoreOftenInItsCafe()
        {
            var run = RunMechanic.NewRun(_d, 1);
            RecipeMechanic.Open(_d, run, 1);
            var random = new SeededRandom(3);
            var orders = Enumerable.Range(0, 3000).Select(_ => RecipeMechanic.Order(_d, run, 1, random).Name).ToList();

            Assert.IsFalse(orders.Contains("Мокко"), "not open");
            var glace = orders.Count(o => o == "Гляссе") / 3000f;
            Assert.AreEqual(3f / 5f, glace, 0.04f, "weight 3 in its cafe against 1 + 1");
            var elsewhere = Enumerable.Range(0, 3000).Count(_ => RecipeMechanic.Order(_d, run, 2, random).Name == "Гляссе") / 3000f;
            Assert.AreEqual(1f / 3f, elsewhere, 0.04f, "an ordinary recipe in another cafe");
        }

        [Test]
        public void Queue_TakesTheOrderFromOpenRecipes()
        {
            var run = RunMechanic.NewRun(_d, 1);
            var queue = new QueueMechanic(_d, new HypeMechanic(_d.Hype), () => run);
            var place = new PlaceState(0, 5, 100);
            for (var i = 0; i < 30; i++)
            {
                var guest = queue.Arrive(new DayState(40), place);
                Assert.IsTrue(guest.Order.Starter, guest.Order.Name);
            }
        }

        [Test]
        public void RegularCard_OrdersComeFromOpenRecipes()
        {
            _d.Regulars.OrdersPerLevel = new() { 20, 20 };
            var run = RunMechanic.NewRun(_d, 1);
            run.BlankCards = 1;
            var guest = new Guest(_d.Guests[0], _d.Menu[0], "A", 10, 10f);
            var card = RegularsMechanic.GiveCard(_d, run, guest, new SeededRandom(1));

            Assert.IsTrue(card.Orders.All(o => run.Recipes.Contains(o)));
            Assert.IsTrue(card.Orders.Distinct().Count() > 1);
        }

        [Test]
        public void MapRoads_NameTheNewRecipeOfEachCafe()
        {
            var mech = NewRun();   // the first cafe → the beach or the rink → the second beach
            var choices = MapScripts.MapMechanic.Choices(_d, mech.Run);
            StringAssert.Contains("«Пляж» — новый рецепт «Гляссе»", choices);
            StringAssert.Contains("«Каток» — новый рецепт «Мокко»", choices);

            mech.Run.BoughtOut = mech.Run.Path.Count;   // the first cafe is bought out: the map opens (task 03)
            mech.Choose(mech.Run.Map.FindIndex(n => n.Place == 1));
            mech.StartWeek();   // the beach opens the glace
            StringAssert.Contains("«Второй пляж» — без нового рецепта", MapScripts.MapMechanic.Choices(_d, mech.Run));
        }

        [Test]
        public void RealData_EveryCafeRecipeIsOnTheMenu_AndTheMenuGrows()
        {
            var d = UnityEditor.AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");
            for (var p = 0; p < d.Places.Count; p++)
                if (!string.IsNullOrEmpty(d.Places[p].Recipe)) Assert.GreaterOrEqual(RecipeMechanic.Signature(d, p), 0, d.Places[p].Name);
            Assert.Greater(d.Places.Count(p => !string.IsNullOrEmpty(p.Recipe)), d.Places.Count / 2, "most cafes bring a recipe");
        }

        private class Seeds : ISeedSource
        {
            public int NextSeed() => 11;
        }
    }
}
