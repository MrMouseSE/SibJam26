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
            tracker.Stage(GameStates.DrawElements);

            Assert.AreEqual(GameStates.DrawElements, tracker.CurrentStage);
        }

        [Test]
        public void History_RecordsFinishedStagesOnly()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.StartGame);
            tracker.Stage(GameStates.DrawElements);
            tracker.Stage(GameStates.SelectElements);

            Assert.AreEqual(2, tracker.History.Count);
            Assert.That(new System.Collections.Generic.List<string>(tracker.History)[0], Does.StartWith(nameof(GameStates.StartGame)));
        }

        [Test]
        public void Describe_ContainsCurrentStage()
        {
            var tracker = new StageTracker();

            tracker.Stage(GameStates.CoffeeShow);

            StringAssert.Contains(nameof(GameStates.CoffeeShow), tracker.Describe());
        }
    }
}
