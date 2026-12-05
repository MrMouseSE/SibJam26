using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using GameScripts;
using GameSystemsScripts.GameStateScripts;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class CoffeeGameFlowTests
    {
        private static void Feed(GameStateMechanic mechanic, params GameStates[] states)
        {
            foreach (var state in states)
            {
                mechanic.ChangeState(state);
            }
        }

        [Test]
        public void Run_FollowsFullRound_AndLoops()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var flow = new CoffeeGameFlow(mechanic);
            var run = flow.Run(CancellationToken.None);

            Feed(mechanic,
                GameStates.StartGame, GameStates.DrawElements, GameStates.AwaitAnimation,
                GameStates.SelectElements, GameStates.AwaitAnimation, GameStates.CompareRecipe,
                GameStates.StartBoil, GameStates.BoilingCoffee, GameStates.CalculateValue,
                GameStates.ApproveRecipe, GameStates.CoffeeShow, GameStates.CompareLevelComplete,
                GameStates.RewardElements, GameStates.ChangeLevel, GameStates.UpdateLevelView,
                GameStates.DrawElements);

            Assert.AreEqual(GameStates.DrawElements, flow.CurrentStage);
            Assert.AreEqual(UniTaskStatus.Pending, run.Status);
            Assert.AreEqual(13, flow.History.Count); // 14 stages entered; the current one is not finished yet
        }

        [Test]
        public void Run_SkipsAwaitAnimation()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var flow = new CoffeeGameFlow(mechanic);
            var run = flow.Run(CancellationToken.None);

            Feed(mechanic, GameStates.StartGame, GameStates.DrawElements, GameStates.AwaitAnimation);

            Assert.AreEqual(GameStates.DrawElements, flow.CurrentStage);
        }

        [Test]
        public void Run_UnexpectedState_Throws()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var flow = new CoffeeGameFlow(mechanic);
            var run = flow.Run(CancellationToken.None);

            Feed(mechanic, GameStates.StartGame, GameStates.SelectElements);

            Assert.AreEqual(UniTaskStatus.Faulted, run.Status);
            Assert.Throws<InvalidOperationException>(() => run.GetAwaiter().GetResult());
        }

        [Test]
        public void Run_Cancelled_StopsWithOperationCanceled()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var flow = new CoffeeGameFlow(mechanic);
            var cts = new CancellationTokenSource();
            var run = flow.Run(cts.Token);

            Feed(mechanic, GameStates.StartGame);
            cts.Cancel();

            Assert.AreEqual(UniTaskStatus.Canceled, run.Status);
        }
    }
}
