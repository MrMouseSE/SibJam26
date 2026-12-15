using System.Linq;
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

        [Test]
        public void ExtractPeakOutOfOrder_IsError()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Extract.PeakStart = 0.8f;
            _run.Extract.PeakEnd = 0.5f;
            Assert.IsTrue(RunDataValidator.Validate(_run).Any(e => e.Contains("PeakStart < PeakEnd")));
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
