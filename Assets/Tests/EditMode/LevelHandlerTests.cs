using System.Collections.Generic;
using AnimationDescriptionsScripts;
using CoffeeScripts;
using GameStartupScripts;
using LevelAchievementsScripts;
using NUnit.Framework;
using SoundsComponentsScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class LevelHandlerTests
    {
        private class RecordingSoundContainer : SoundContainer
        {
            public readonly List<SoundType> Played = new();

            public override void Play(SoundType soundType) => Played.Add(soundType);
        }

        private readonly List<Object> _created = new List<Object>();
        private GameContext _game;
        private RecordingSoundContainer _sounds;

        private T Create<T>() where T : ScriptableObject
        {
            var instance = ScriptableObject.CreateInstance<T>();
            _created.Add(instance);
            return instance;
        }

        [SetUp]
        public void SetUp()
        {
            var days = Create<DaysAchievementsDescription>();
            days.DaysAchievementsDescriptions = new List<DayAchievementsDescription>();
            for (int d = 0; d < 2; d++)
            {
                var day = Create<DayAchievementsDescription>();
                day.LevelsAchievements = new List<LevelAchievementDescription>
                {
                    Create<LevelAchievementDescription>(),
                    Create<LevelAchievementDescription>()
                };
                days.DaysAchievementsDescriptions.Add(day);
            }

            var coffee = Create<CoffeeDescription>();
            coffee.Recipes = new CoffeeRecipeDescription[0];
            coffee.DefaultRecipe = Create<CoffeeRecipeDescription>();
            _game = new GameContext(Create<AnimationsDescription>(), coffee, days, null);

            _sounds = new GameObject().AddComponent<RecordingSoundContainer>();
            _created.Add(_sounds);
            _game.LevelHandler.AudioContainer = _sounds;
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
        public void Won_NotLastLevel_GoesToNextLevel()
        {
            _game.LevelComplete.IsLevelCompleted = true;
            _game.LevelHandler.Day = 0;
            _game.LevelHandler.Level = 0;

            _game.LevelHandlerMechanic.Advance();

            Assert.AreEqual(0, _game.LevelHandler.Day);
            Assert.AreEqual(1, _game.LevelHandler.Level);
            CollectionAssert.Contains(_sounds.Played, SoundType.AppearSound);
        }

        [Test]
        public void Won_LastLevelOfDay_GoesToNextDay()
        {
            // Bug #2: Level reached Count and overflowed the day's level list
            _game.LevelComplete.IsLevelCompleted = true;
            _game.LevelHandler.Day = 0;
            _game.LevelHandler.Level = 1;

            _game.LevelHandlerMechanic.Advance();

            Assert.AreEqual(1, _game.LevelHandler.Day);
            Assert.AreEqual(0, _game.LevelHandler.Level);
            Assert.IsFalse(_game.GameComplete.IsGameComplete);
        }

        [Test]
        public void Won_LastLevelOfLastDay_CompletesGame()
        {
            // Bug #2: IsGameComplete was unreachable
            _game.LevelComplete.IsLevelCompleted = true;
            _game.LevelHandler.Day = 1;
            _game.LevelHandler.Level = 1;

            _game.LevelHandlerMechanic.Advance();

            Assert.IsTrue(_game.GameComplete.IsGameComplete);
        }

        [Test]
        public void Lost_ResetsToFirstLevelOfFirstDay()
        {
            _game.LevelComplete.IsLevelCompleted = false;
            _game.LevelHandler.Day = 1;
            _game.LevelHandler.Level = 1;

            _game.LevelHandlerMechanic.Advance();

            Assert.AreEqual(0, _game.LevelHandler.Day);
            Assert.AreEqual(0, _game.LevelHandler.Level);
            CollectionAssert.Contains(_sounds.Played, SoundType.DeathSound);
        }
    }
}
