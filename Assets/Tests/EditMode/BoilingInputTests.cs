using System.Collections.Generic;
using System.Threading;
using AnimationDescriptionsScripts;
using CoffeeScripts;
using Cysharp.Threading.Tasks;
using GameStartupScripts;
using LevelAchievementsScripts;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class BoilingInputTests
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
        public void Boil_IgnoresPressBeforeBoilingStarted()
        {
            // Bug #10
            var coffee = Create<CoffeeDescription>();
            coffee.Recipes = new CoffeeRecipeDescription[0];
            coffee.DefaultRecipe = Create<CoffeeRecipeDescription>();
            var game = new GameContext(Create<AnimationsDescription>(), coffee,
                Create<DaysAchievementsDescription>(), null);
            game.CompleteBoiling.IsBoilingComplete = true;
            using var cts = new CancellationTokenSource();

            var boil = game.BoilingProcessMechanic.Boil(cts.Token);

            Assert.IsFalse(game.CompleteBoiling.IsBoilingComplete);
            Assert.AreEqual(UniTaskStatus.Pending, boil.Status);
            cts.Cancel();
        }
    }
}
