using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using GameScripts;
using GameSystemsScripts.GameStateScripts;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class StageTrackerTests
    {
        private static void Feed(GameStateMechanic mechanic, params GameStates[] states)
        {
            foreach (var state in states)
            {
                mechanic.ChangeState(state);
            }
        }

        private static async UniTask MirrorScript(StageTracker tracker, CancellationToken ct)
        {
            await tracker.Mirror(GameStates.StartGame, ct);
            await tracker.Mirror(GameStates.DrawElements, ct);
            await tracker.Mirror(GameStates.SelectElements, ct);
        }

        [Test]
        public void Mirror_SkipsAwaitAnimation()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var tracker = new StageTracker(mechanic);
            var script = MirrorScript(tracker, CancellationToken.None);

            Feed(mechanic, GameStates.StartGame, GameStates.DrawElements, GameStates.AwaitAnimation);

            Assert.AreEqual(GameStates.DrawElements, tracker.CurrentStage);
            Assert.AreEqual(UniTaskStatus.Pending, script.Status);
        }

        [Test]
        public void Mirror_FollowsSequence_AndRecordsHistory()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var tracker = new StageTracker(mechanic);
            var script = MirrorScript(tracker, CancellationToken.None);

            Feed(mechanic, GameStates.StartGame, GameStates.DrawElements, GameStates.SelectElements);

            Assert.AreEqual(GameStates.SelectElements, tracker.CurrentStage);
            Assert.AreEqual(UniTaskStatus.Succeeded, script.Status);
            Assert.AreEqual(2, tracker.History.Count);
        }

        [Test]
        public void Mirror_UnexpectedState_Throws()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var tracker = new StageTracker(mechanic);
            var script = MirrorScript(tracker, CancellationToken.None);

            Feed(mechanic, GameStates.StartGame, GameStates.SelectElements);

            Assert.AreEqual(UniTaskStatus.Faulted, script.Status);
            Assert.Throws<InvalidOperationException>(() => script.GetAwaiter().GetResult());
        }

        [Test]
        public void Mirror_Cancelled_StopsWithOperationCanceled()
        {
            var mechanic = new GameStateMechanic(new GameStateComponent());
            var tracker = new StageTracker(mechanic);
            var cts = new CancellationTokenSource();
            var script = MirrorScript(tracker, cts.Token);

            Feed(mechanic, GameStates.StartGame);
            cts.Cancel();

            Assert.AreEqual(UniTaskStatus.Canceled, script.Status);
        }

        [Test]
        public void Stage_FlowDriven_MovesGameToNextStageItself()
        {
            var component = new GameStateComponent();
            var mechanic = new GameStateMechanic(component);
            var tracker = new StageTracker(mechanic);

            async UniTask Script()
            {
                await tracker.Mirror(GameStates.StartGame, CancellationToken.None);
                await tracker.Stage(GameStates.CompareRecipe, CancellationToken.None);
                await tracker.Mirror(GameStates.StartBoil, CancellationToken.None);
                await tracker.Mirror(GameStates.BoilingCoffee, CancellationToken.None);
            }

            var script = Script();
            Feed(mechanic, GameStates.StartGame, GameStates.CompareRecipe);

            Assert.AreEqual(GameStates.StartBoil, component.CurrentGameState);
            Assert.AreEqual(GameStates.StartBoil, tracker.CurrentStage);
            Assert.AreEqual(UniTaskStatus.Pending, script.Status);
        }
    }
}
