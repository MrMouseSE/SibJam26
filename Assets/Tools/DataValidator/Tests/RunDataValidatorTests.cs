using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using HypeScripts;
using NUnit.Framework;
using RunScripts;
using ShopScripts;
using StationScripts;
using UnityEditor;
using UnityEngine;

namespace DataValidator.Tests
{
    public class RunDataValidatorTests
    {
        private RunDescription _run;

        [TearDown]
        public void TearDown()
        {
            if (_run != null) Object.DestroyImmediate(_run);
        }

        [Test]
        public void RealRunDescription_IsValid()
        {
            var run = AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");
            var errors = RunDataValidator.Validate(run);
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void MapActsOutOfOrder_OrAPathTheActsCannotGive_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            foreach (var act in new[] { 1, 2, 1, 2, 2 }) _run.Places.Add(new PlaceInfo { Name = "К", Act = act });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Act 1 after act 2")));

            _run.Places[1].Act = 1;   // 3 cafes of acts 1, 1, 2 in the middle: 2 + 2 steps at most
            _run.Map.MinPath = 10;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("the acts give paths of")));

            _run.Map.MinPath = 3;
            _run.Map.MaxPath = 4;
            Assert.IsFalse(RunDataValidator.Validate(_run).Any(e => e.StartsWith("Map")),
                string.Join("\n", RunDataValidator.Validate(_run).Where(e => e.StartsWith("Map"))));
        }

        [Test]
        public void EmptyMenu_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Menu is empty")));
        }

        [Test]
        public void RecipeWithoutServeLast_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1 };
            recipe.Steps.Add(StationId.Serve);
            recipe.Steps.Add(StationId.Grind);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("last step must be Serve")));
        }

        [Test]
        public void RecipeStepBeforeItsPrerequisite_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1 };
            recipe.Steps.Add(StationId.TakeCoffee);
            recipe.Steps.Add(StationId.Tamp);
            recipe.Steps.Add(StationId.Grind);
            recipe.Steps.Add(StationId.Extract);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Tamp") && e.Contains("Grind")));
        }

        private static readonly StationId[] Coffee = { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract };
        private static readonly StationId[] Milk = { StationId.TakeMilk, StationId.Steam };

        private static List<StationId> Steps(params IEnumerable<StationId>[] parts) =>
            parts.SelectMany(p => p).Append(StationId.Serve).ToList();

        private static IEnumerable<StationId> Without(IEnumerable<StationId> steps, StationId removed) => steps.Where(s => s != removed);

        /// <summary>Audit 2026-12-15: the order check let a missing source through (IndexOf = -1).</summary>
        [TestCase(StationId.Grind, StationId.TakeCoffee)]   // grind without coffee: GrindTarget nobody wrote
        [TestCase(StationId.Tamp, StationId.Grind)]         // tamp without grinding
        [TestCase(StationId.Extract, StationId.Tamp)]       // the shot without the tamp accuracy
        public void CoffeeStepWithoutItsSource_IsError(StationId step, StationId missing)
        {
            var errors = RunDataValidator.StepOrderErrors("Menu[0] «Тест»", Steps(Without(Coffee, missing)));
            Assert.IsTrue(errors.Any(e => e.StartsWith("Menu[0] «Тест»: step " + step + " needs " + missing)
                                          && e.Contains("not in the recipe")), string.Join("\n", errors));
        }

        [Test]
        public void ExtractWithoutGrindAccuracy_IsError_EvenWithTheTampThere()
        {
            var errors = RunDataValidator.StepOrderErrors("Menu[0] «Тест»",
                Steps(new[] { StationId.TakeCoffee, StationId.Tamp, StationId.Extract }));
            Assert.IsTrue(errors.Any(e => e.Contains("step Extract needs Grind") && e.Contains("GrindAccuracy")), string.Join("\n", errors));
        }

        [TestCase(StationId.Steam, StationId.TakeMilk)]
        [TestCase(StationId.PourMilk, StationId.Steam)]
        [TestCase(StationId.LatteArt, StationId.Steam)]
        public void MilkStepWithoutItsSource_IsError(StationId pour, StationId missing)
        {
            var steps = Steps(Coffee, Without(Milk, missing), new[] { pour == StationId.Steam ? StationId.PourMilk : pour });
            var step = pour == StationId.Steam ? StationId.Steam : pour;
            var errors = RunDataValidator.StepOrderErrors("Menu[0] «Тест»", steps);
            Assert.IsTrue(errors.Any(e => e.Contains($"step {step} needs {missing}")), string.Join("\n", errors));
        }

        [Test]
        public void AddToCupWithoutTheShot_IsError()
        {
            var errors = RunDataValidator.StepOrderErrors("Menu[0] «Тест»", Steps(new[] { StationId.AddToCup }));
            Assert.IsTrue(errors.Any(e => e.Contains("step AddToCup needs Extract")), string.Join("\n", errors));
        }

        [Test]
        public void FullRecipes_WaterAndIndependentBranchesInAnyOrder_AreValid()
        {
            CollectionAssert.IsEmpty(RunDataValidator.StepOrderErrors("espresso", Steps(Coffee)));
            CollectionAssert.IsEmpty(RunDataValidator.StepOrderErrors("milk first", Steps(Milk, Coffee, new[] { StationId.PourMilk })));
            CollectionAssert.IsEmpty(RunDataValidator.StepOrderErrors("glace", Steps(Coffee, new[] { StationId.AddToCup })));
            CollectionAssert.IsEmpty(RunDataValidator.StepOrderErrors("mocha",
                Steps(Coffee, new[] { StationId.AddToCup }, Milk, new[] { StationId.PourMilk })));
            CollectionAssert.IsEmpty(RunDataValidator.StepOrderErrors("Water", new[] { StationId.Water, StationId.Serve }));
        }

        /// <summary>DrinkValues.ReadBy lists every Values[DrinkValues.X] a station reads: the validator checks the same sources.</summary>
        [Test]
        public void DrinkValuesReadBy_CoversEveryReadInTheStations()
        {
            var scripts = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Scripts");
            var stations = Directory.GetFiles(scripts, "*Station.cs", SearchOption.AllDirectories)
                .Where(f => !Path.GetFileName(f).StartsWith("Auto") && !Path.GetFileName(f).StartsWith("Stub")).ToList();
            Assert.IsNotEmpty(stations);
            var reads = 0;
            foreach (var file in stations)
            {
                var text = File.ReadAllText(file);
                var id = Regex.Match(text, @"StationId Id => StationId\.(\w+)");
                if (!id.Success) continue;
                var station = (StationId)System.Enum.Parse(typeof(StationId), id.Groups[1].Value);
                foreach (Match read in Regex.Matches(text, @"drink\.Values\[DrinkValues\.(\w+)\]"))
                {
                    reads++;
                    Assert.IsTrue(DrinkValues.ReadBy(station).Any(r => r.Key == read.Groups[1].Value),
                        $"{Path.GetFileName(file)} reads {read.Groups[1].Value}: add it to DrinkValues.ReadBy({station})");
                }
            }

            Assert.Greater(reads, 0, "no reads found: the pattern is stale");
        }

        [Test]
        public void ExtractPeakOutOfOrder_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Extract.PeakStart = 0.8f;
            _run.Extract.PeakEnd = 0.5f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("PeakStart < PeakEnd")));
        }

        [Test]
        public void Tutorial_TheDefaultScript_IsValid_ABrokenLessonIsNamed()
        {
            var menu = new List<DrinkRecipe>
            {
                new() { Name = "Эспрессо", Starter = true, Steps = { StationId.TakeCoffee, StationId.Serve } },
                new() { Name = "Американо", Starter = true, Steps = { StationId.TakeCoffee, StationId.AddHotWater, StationId.Serve } },
                new() { Name = "Капучино", Starter = true, Steps = { StationId.TakeCoffee, StationId.TakeMilk, StationId.Serve } },
                new() { Name = "Ристретто", Steps = { StationId.TakeCoffee, StationId.Serve } },
            };
            var pantry = new StationScripts.PantryScripts.PantrySettings();
            var guests = new List<QueueScripts.GuestTypeInfo> { new() { Name = "Студент", Sprites = { "s" } } };
            var t = new TutorialScripts.TutorialSettings { Enabled = true };
            CollectionAssert.IsEmpty(RunDataValidator.TutorialErrors(t, menu, pantry, guests).ToList());

            t.Lessons.Add(new TutorialScripts.TutorialLesson { Recipe = "Ристретто" });
            t.Lessons.Add(new TutorialScripts.TutorialLesson { Recipe = "Эспрессо", Milk = "овсяное" });
            t.Lessons.Add(new TutorialScripts.TutorialLesson { Recipe = "Капучино", Milk = "козье" });
            t.Lessons.Add(new TutorialScripts.TutorialLesson { Recipe = "Раф" });
            var errors = RunDataValidator.TutorialErrors(t, menu, pantry, guests).ToList();

            Assert.AreEqual(4, errors.Count, string.Join("\n", errors));
            StringAssert.Contains("not a starter", errors[0]);
            StringAssert.Contains("asks for milk, the recipe has none", errors[1]);
            StringAssert.Contains("no milk «козье»", errors[2]);
            StringAssert.Contains("no such recipe", errors[3]);
        }

        [TestCase(-0.2f, 0f, true)]   // the ristretto
        [TestCase(0.1f, 0f, true)]    // the lungo
        [TestCase(0f, 22f, true)]     // the doppio
        [TestCase(0.2f, 0f, false)]   // fully eased past the warning
        [TestCase(-0.6f, 0f, false)]  // before the start of the gauge
        [TestCase(0f, 26f, false)]    // the grinder stops inside its band
        [TestCase(0f, 9.5f, false)]   // an empty shot inside its band
        public void ShotErrors_EveryDrinksShotReachable(float shift, float dose, bool valid)
        {
            var errors = RunDataValidator.ShotErrors("Menu[0] «x»", new DrinkRecipe { ShotShift = shift, Dose = dose },
                new StationScripts.GrindScripts.GrindSettings(), new StationScripts.ExtractScripts.ExtractSettings()).ToList();
            Assert.AreEqual(valid, errors.Count == 0, string.Join("\n", errors));
        }

        [Test]
        public void ExtractWarningInsideTheEasedGreen_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Extract.PeakStart = 0.8f;
            _run.Extract.PeakEnd = 0.92f; // fully eased the green zone reaches 0.98, past the warning at 0.95
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("< WarningStart")));
            _run.Extract.PeakEnd = 0.86f;
            Assert.IsFalse(RunDataValidator.Validate(_run).Any(e => e.Contains("< WarningStart")));
        }

        [Test]
        public void TampGreenOutOfOrder_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Tamp.GreenStart = 0.9f;
            _run.Tamp.GreenEnd = 0.5f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("GreenStart < GreenEnd")));
        }

        [Test]
        public void SteamBandsOutOfOrder_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Steam.PerfectMin = 70f;
            _run.Steam.PerfectMax = 62f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("PerfectMin < PerfectMax")));
        }

        [Test]
        public void LatteQualityOutOfOrder_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.LatteArt.OkQuality = 0.9f;
            _run.LatteArt.PerfectQuality = 0.5f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("OkQuality < PerfectQuality")));
        }

        [Test]
        public void PourTargetOutOfRange_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1, PourTarget = new Vector2(0.5f, 1.2f) };
            recipe.Steps.Add(StationId.PourMilk);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("PourTarget must satisfy")));
        }

        [Test]
        public void AddToCupIngredientOutOfRange_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1, Ingredient = 1 };
            recipe.Steps.Add(StationId.AddToCup);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            _run.AddToCup.Items.Add(new StationScripts.AddToCupScripts.CupIngredientDescription { Name = "мороженое" });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Ingredient 1 is out of range")));
        }

        [Test]
        public void CupIngredientWithoutShopLotOrBadBand_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.AddToCup.Items.Add(new StationScripts.AddToCupScripts.CupIngredientDescription
                { Name = "мороженое", Target = new Vector2(0.8f, 0.6f) });
            var errors = RunDataValidator.Validate(_run);
            Assert.IsTrue(errors.Any(e => e.Contains("no lot restocks AddToCup.Items[0]")));
            Assert.IsTrue(errors.Any(e => e.Contains("Target must satisfy")));
        }

        [Test]
        public void LatteArtAndPourMilk_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1, PourTarget = new Vector2(0.5f, 0.8f) };
            recipe.Steps.Add(StationId.PourMilk);
            recipe.Steps.Add(StationId.LatteArt);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("LatteArt and PourMilk cannot")));
        }

        [Test]
        public void LatteArtWithoutPourTarget_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1, PourTarget = new Vector2(0f, 0f) };
            recipe.Steps.Add(StationId.TakeCoffee);
            recipe.Steps.Add(StationId.Steam);
            recipe.Steps.Add(StationId.LatteArt);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("PourTarget must satisfy")));
        }

        [Test]
        public void LatteArtWithoutSteam_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1, PourTarget = new Vector2(0.5f, 0.8f) };
            recipe.Steps.Add(StationId.TakeCoffee);
            recipe.Steps.Add(StationId.LatteArt);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("LatteArt needs Steam")));
        }

        [Test]
        public void EmptyJars_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Pantry.Jars.Clear();
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Pantry.Jars is empty")));
        }

        [Test]
        public void JarWithoutShopLot_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Shop.Catalog.RemoveAll(l => l.Kind == ShopLotKind.CoffeeJar && l.Index == 2);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("no lot restocks Pantry.Jars[2]")));
        }

        [Test]
        public void SureInvitation_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Regulars.InviteMaxChance = 1f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("an invitation is never a sure visit")));
        }

        [Test]
        public void GuestsAskForAdditives_WithoutAny_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Guests.Add(new QueueScripts.GuestTypeInfo { Name = "Студент", AdditiveChance = 0.4f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Additives.Items is empty")));
        }

        [Test]
        public void AdditiveNotSoldInTheShop_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Additives.Items.Add(new StationScripts.AdditiveScripts.AdditiveDescription { Name = "сахар", Plus = 2f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("no lot restocks Additives.Items[0]")));
        }

        [Test]
        public void EquipmentNotSoldInTheShop_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Equipment.Items.Add(new EquipmentScripts.EquipmentDescription { Name = "Темпер б/у", Tier = 1, Plus = 2f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("no lot sells Equipment.Items[0]")));
        }

        [Test]
        public void EquipmentHigherTierWorseThanLower_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Equipment.Items.Add(new EquipmentScripts.EquipmentDescription { Name = "Темпер б/у", Tier = 1, Plus = 3f });
            _run.Equipment.Items.Add(new EquipmentScripts.EquipmentDescription { Name = "Темпер новый", Tier = 2, Plus = 2f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("worse than the lower tier «Темпер б/у»")));
        }

        [Test]
        public void DifficultyOverallOutOfRange_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            _run.Difficulty.Overall = AnimationCurve.Constant(1f, 20f, 1.5f);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.StartsWith("Difficulty.Overall:") && e.Contains("at cafe 1, must be in [0, 1]")));
        }

        [Test]
        public void DifficultyLeverTwice_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Difficulty.Levers.Add(new DifficultyScripts.DifficultyLeverSettings { Lever = DifficultyScripts.DifficultyLever.Patience, Easy = 1.1f, Hard = 0.9f });
            _run.Difficulty.Levers.Add(new DifficultyScripts.DifficultyLeverSettings { Lever = DifficultyScripts.DifficultyLever.Patience, Easy = 1.2f, Hard = 0.8f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Patience: the lever is already on the curve")));
        }

        [Test]
        public void DifficultyWindowsPlusBestEquipmentTooEasy_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Equipment.Items.Add(new EquipmentScripts.EquipmentDescription { Name = "Питчер проф.", Tier = 3, Plus = 6f, Ease = 0.5f });
            _run.Difficulty.Levers.Add(new DifficultyScripts.DifficultyLeverSettings { Lever = DifficultyScripts.DifficultyLever.MiniGameWindows, Easy = 0.5f, Hard = -0.1f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("the ease goes above 0.9")));
        }

        [Test]
        public void DifficultyPatienceRoundsToZero_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            _run.Guests.Add(new QueueScripts.GuestTypeInfo { Name = "Спешащий", Patience = 1 });
            _run.Difficulty.Levers.Add(new DifficultyScripts.DifficultyLeverSettings { Lever = DifficultyScripts.DifficultyLever.Patience, Easy = 0.4f, Hard = 0.3f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("at cafe 1 a guest has patience 0")));
        }

        [Test]
        public void EquipmentEaseTooBig_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Equipment.Items.Add(new EquipmentScripts.EquipmentDescription { Name = "Питчер проф.", Tier = 3, Plus = 6f, Ease = 1f });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Ease must be in [0, 0.9]")));
        }

        [Test]
        public void MoreLotsThanShopSlots_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Shop.LotsPerEvening = ShopMechanic.MaxLots + 1;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Shop.LotsPerEvening must be in")));
        }

        [Test]
        public void JarGrindTargetOutOfRange_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Pantry.Jars[0].GrindTarget = 1.2f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("GrindTarget must be in (0, 1)")));
        }

        [Test]
        public void MenuRecipeWithoutCup_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1 };
            recipe.Steps.Add(StationId.TakeCoffee);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("Cup is not set")));
        }

        [Test]
        public void MenuRecipeWithoutEmptyCup_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            var recipe = new DrinkRecipe { Name = "Test", BasePrice = 1 };
            recipe.Steps.Add(StationId.TakeCoffee);
            recipe.Steps.Add(StationId.Serve);
            _run.Menu.Add(recipe);
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("CupEmpty is not set")));
        }

        [Test]
        public void ServeMaxBelowMin_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Serve.MinPlus = 5f;
            _run.Serve.MaxPlus = 2f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("MaxPlus >= MinPlus")));
        }

        [Test]
        public void HypeBandsNotSorted_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Hype.Bands.Add(new HypeBand { Name = "A", MinHype = 0 });
            _run.Hype.Bands.Add(new HypeBand { Name = "B", MinHype = 50 });
            _run.Hype.Bands.Add(new HypeBand { Name = "C", MinHype = 30 });
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("strictly increasing")));
        }
    }
}
