using System.Collections.Generic;
using AnimationDescriptionsScripts;
using CoffeeScripts;
using GameStartupScripts;
using LevelAchievementsScripts;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class ElementSelectionTests
    {
        private readonly List<Object> _created = new List<Object>();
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
            var coffee = Create<CoffeeDescription>();
            coffee.Recipes = new CoffeeRecipeDescription[0];
            coffee.DefaultRecipe = Create<CoffeeRecipeDescription>();
            _game = new GameContext(Create<AnimationsDescription>(), coffee,
                Create<DaysAchievementsDescription>(), null);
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

        [Test]
        public void ClickMissingEveryIngredient_DoesNotToggleLastIngredient()
        {
            // Bug #9
            var container = new GameObject().AddComponent<ElementContainer>();
            _created.Add(container);
            _game.ElementSelection.CurrentTouchedContainer = container;
            _game.FillRecipe.RecipeContainers.Add(container);
            _game.Input.MouseWasPressedThisFrame = true;
            _game.Input.MousePressedHitColliders = new List<Collider>();

            _game.ElementSelectionMechanic.Tick();
            _game.FillRecipeMechanic.Tick();

            Assert.AreEqual(1, _game.FillRecipe.RecipeContainers.Count);
            Assert.AreSame(container, _game.FillRecipe.RecipeContainers[0]);
            Assert.IsNull(_game.ElementSelection.CurrentTouchedContainer);
        }
    }
}
