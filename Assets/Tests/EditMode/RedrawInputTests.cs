using System.Collections.Generic;
using AnimationDescriptionsScripts;
using CoffeeScripts;
using GameStartupScripts;
using LevelAchievementsScripts;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class RedrawInputTests
    {
        private readonly List<Object> _created = new List<Object>();

        private T Create<T>() where T : ScriptableObject
        {
            var instance = ScriptableObject.CreateInstance<T>();
            _created.Add(instance);
            return instance;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created)
            {
                Object.DestroyImmediate(created);
            }
            _created.Clear();
        }

        [Test]
        public void Redraw_PressWithNothingSelected_IsConsumed()
        {
            // Bug #6
            var coffee = Create<CoffeeDescription>();
            coffee.Recipes = new CoffeeRecipeDescription[0];
            coffee.DefaultRecipe = Create<CoffeeRecipeDescription>();
            var game = new GameContext(Create<AnimationsDescription>(), coffee,
                Create<DaysAchievementsDescription>(), null);
            game.Redraw.IsRedrawButtonPressed = true;
            game.FillRecipe.RecipeContainers.Clear();

            game.RedrawMechanic.Tick();

            Assert.IsFalse(game.Redraw.IsRedrawButtonPressed);
        }
    }
}
