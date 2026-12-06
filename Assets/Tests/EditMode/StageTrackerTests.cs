using GameFlowScripts;
using GameScripts;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class StageTrackerTests
    {
        [Test]
        public void Stage_SetsCurrentStage()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.StartGame);
            tracker.Stage(GameStates.StartWeek);

            Assert.AreEqual(GameStates.StartWeek, tracker.CurrentStage);
        }

        [Test]
        public void History_RecordsFinishedStagesOnly()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.StartGame);
            tracker.Stage(GameStates.StartWeek);
            tracker.Stage(GameStates.Shift);

            Assert.AreEqual(2, tracker.History.Count);
            Assert.That(new System.Collections.Generic.List<string>(tracker.History)[0], Does.StartWith(nameof(GameStates.StartGame)));
        }

        [Test]
        public void Describe_ContainsCurrentStage()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.Victory);

            StringAssert.Contains(nameof(GameStates.Victory), tracker.Describe());
        }
    }
}
