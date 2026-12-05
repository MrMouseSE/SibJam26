using AnimationDescriptionsScripts;
using CoffeeScripts;
using GameScripts;
using GameStartupScripts;
using LevelAchievementsScripts;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class GameContextTests
    {
        private AnimationsDescription _animations;
        private CoffeeDescription _coffee;
        private DaysAchievementsDescription _days;

        [SetUp]
        public void SetUp()
        {
            // Constructors only store references to the descriptions, so empty instances are enough.
            _animations = ScriptableObject.CreateInstance<AnimationsDescription>();
            _coffee = ScriptableObject.CreateInstance<CoffeeDescription>();
            _days = ScriptableObject.CreateInstance<DaysAchievementsDescription>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_animations);
            Object.DestroyImmediate(_coffee);
            Object.DestroyImmediate(_days);
        }

        private GameContext Build() => new GameContext(_animations, _coffee, _days, null);

        [Test]
        public void GameContext_BuildsWithoutScene()
        {
            var context = Build();

            Assert.IsNotNull(context.GameStateMechanic);
            Assert.IsNotNull(context.CameraMechanic);
            Assert.IsNotNull(context.InputMechanic);
            Assert.IsNotNull(context.InterfaceScoreMechanic);
            Assert.IsNotNull(context.HandMechanic);
            Assert.IsNotNull(context.DrawMechanic);
            Assert.IsNotNull(context.SelectionButtonsMechanic);
            Assert.IsNotNull(context.RedrawMechanic);
            Assert.IsNotNull(context.ElementSelectionMechanic);
            Assert.IsNotNull(context.CompleteSelectionMechanic);
            Assert.IsNotNull(context.FillRecipeMechanic);
            Assert.IsNotNull(context.CompareRecipeMechanic);
            Assert.IsNotNull(context.CompleteBoilingMechanic);
            Assert.IsNotNull(context.StartBoilingMechanic);
            Assert.IsNotNull(context.BoilingProcessMechanic);
            Assert.IsNotNull(context.CalculateResultMechanic);
            Assert.IsNotNull(context.ApproveRecipeMechanic);
            Assert.IsNotNull(context.ShowCoffeeMechanic);
            Assert.IsNotNull(context.LevelCompleteMechanic);
            Assert.IsNotNull(context.LevelHandlerMechanic);
            Assert.IsNotNull(context.RewardElementsMechanic);
            Assert.IsNotNull(context.LevelViewMechanic);
            Assert.IsNotNull(context.GameCompleteMechanic);

            Assert.AreSame(context.FillRecipe, context.FillRecipeMechanic.Component);
            Assert.AreSame(context.GameState, context.GameStateMechanic.Component);
            Assert.AreSame(context.Hand, context.HandMechanic.Component);
            Assert.AreSame(context.LevelHandler, context.LevelHandlerMechanic.Component);
            Assert.AreSame(context.LevelComplete, context.LevelCompleteMechanic.Component);
            Assert.AreSame(context.BoilingProcess, context.BoilingProcessMechanic.Component);
            Assert.AreSame(context.CompleteBoiling, context.CompleteBoilingMechanic.Component);
        }

        [Test]
        public void ChangeState_ThroughContext_IsVisibleToAllMechanics()
        {
            var context = Build();

            context.GameStateMechanic.ChangeState(GameStates.DrawElements);

            Assert.AreEqual(GameStates.DrawElements, context.GameState.CurrentGameState);
            Assert.AreEqual(GameStates.DrawElements, context.GameStateMechanic.Component.CurrentGameState);
        }
    }
}
