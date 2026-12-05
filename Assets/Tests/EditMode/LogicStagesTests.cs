using System.Collections.Generic;
using AnimationDescriptionsScripts;
using CoffeeScripts;
using GameStartupScripts;
using LevelAchievementsScripts;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class LogicStagesTests
    {
        private readonly List<Object> _created = new List<Object>();
        private AnimationsDescription _animations;
        private CoffeeDescription _coffee;
        private DaysAchievementsDescription _days;
        private GameContext _game;

        private T Create<T>() where T : ScriptableObject
        {
            var instance = ScriptableObject.CreateInstance<T>();
            _created.Add(instance);
            return instance;
        }

        [SetUp]
        public void SetUp()
        {
            _animations = Create<AnimationsDescription>();
            _coffee = Create<CoffeeDescription>();
            _days = Create<DaysAchievementsDescription>();
            _coffee.Recipes = new CoffeeRecipeDescription[0];
            _coffee.DefaultRecipe = Create<CoffeeRecipeDescription>();
            _game = new GameContext(_animations, _coffee, _days, null);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created)
            {
                Object.DestroyImmediate(created is Component component ? component.gameObject : created);
            }
            _created.Clear();
        }

        private ElementContainer CreateContainer(float vigor, float vigorMult, float taste, float tasteMult)
        {
            var container = new GameObject().AddComponent<ElementContainer>();
            _created.Add(container);
            container.ElementVigorValue = vigor;
            container.ElementVigorMultiplier = vigorMult;
            container.ElementTesteValue = taste;
            container.ElementTesteMultiplier = tasteMult;
            return container;
        }

        [Test]
        public void CompareRecipe_NoMatchingRecipe_UsesDefaultRecipe()
        {
            _game.CompareRecipeMechanic.Match();

            Assert.AreSame(_coffee.DefaultRecipe, _game.CompareRecipe.CurrentRecipe);
        }

        [Test]
        public void CalculateResult_FollowsFormula()
        {
            _game.FillRecipe.RecipeContainers.Add(CreateContainer(2f, 3f, 5f, 7f));
            _game.FillRecipe.RecipeContainers.Add(CreateContainer(1f, 1f, 4f, 2f));
            var recipe = Create<CoffeeRecipeDescription>();
            recipe.RecipeCost = 10f;
            recipe.RecipeMultiplier = 2f;
            _game.CompareRecipe.CurrentRecipe = recipe;
            _game.BoilingProcess.BoilMultiplier = 1.5f;

            var score = _game.CalculateResultMechanic.Calculate();

            // vigor 3 * mult 4 + taste 9 * mult 9 + cost 10 = 103; * 2 * 1.5
            Assert.AreEqual((3f * 4f + 9f * 9f + 10f) * 2f * 1.5f, score, 0.0001f);
            Assert.AreEqual(score, _game.CalculateResult.ResultValue, 0.0001f);
        }

        private void SetThreshold(float threshold)
        {
            var level = Create<LevelAchievementDescription>();
            level.LevelScoreToAchieve = threshold;
            var day = Create<DayAchievementsDescription>();
            day.LevelsAchievements = new List<LevelAchievementDescription> { level };
            _days.DaysAchievementsDescriptions = new List<DayAchievementsDescription> { day };
        }

        [Test]
        public void LevelComplete_ScoreAboveThreshold_IsCompleted()
        {
            SetThreshold(10f);
            _game.CalculateResult.ResultValue = 10.5f;

            Assert.IsTrue(_game.LevelCompleteMechanic.IsCompleted());
        }

        [Test]
        public void LevelComplete_ScoreEqualToThreshold_IsNotCompleted()
        {
            SetThreshold(10f);
            _game.CalculateResult.ResultValue = 10f;

            Assert.IsFalse(_game.LevelCompleteMechanic.IsCompleted());
        }

        [Test]
        public void LevelComplete_LostAfterWin_IsNotCompleted()
        {
            // Bug #1: the flag used to stay true after the first win.
            SetThreshold(10f);
            _game.CalculateResult.ResultValue = 10.5f;
            Assert.IsTrue(_game.LevelCompleteMechanic.IsCompleted());

            _game.CalculateResult.ResultValue = 5f;

            Assert.IsFalse(_game.LevelCompleteMechanic.IsCompleted());
        }
    }
}
