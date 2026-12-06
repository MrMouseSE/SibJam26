using System.IO;
using AnimationDescriptionsScripts;
using GameStartupScripts;
using NUnit.Framework;
using RunScripts;
using StationScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class GameContextTests
    {
        private AnimationsDescription _animations;
        private RunDescription _run;

        [SetUp]
        public void SetUp()
        {
            // Constructors only store references to the descriptions, so empty instances are enough.
            _animations = ScriptableObject.CreateInstance<AnimationsDescription>();
            _run = ScriptableObject.CreateInstance<RunDescription>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_animations);
            Object.DestroyImmediate(_run);
        }

        private GameContext Build() => new GameContext(_animations, _run, null,
            new RunSaveStore(Path.Combine(Path.GetTempPath(), "game_context_test_run.json")), new ClockSeedSource());

        [Test]
        public void GameContext_BuildsWithoutScene()
        {
            var context = Build();

            Assert.IsNotNull(context.CameraMechanic);
            Assert.IsNotNull(context.PointerMechanic);
            Assert.IsNotNull(context.CounterViewMechanic);
            Assert.IsNotNull(context.CompleteBoilingMechanic);
            Assert.IsNotNull(context.StartBoilingMechanic);
            Assert.IsNotNull(context.BoilingProcessMechanic);
            Assert.IsNotNull(context.StartGameMechanic);
            Assert.IsNotNull(context.ExitGameMechanic);
            Assert.IsNotNull(context.RunMechanic);
            Assert.IsNotNull(context.OrderStation);
            Assert.IsNotNull(context.Counter);
            Assert.IsInstanceOf<ClickCounterInput>(context.Counter);
            Assert.AreEqual(8, context.Stations.Count);

            Assert.AreSame(context.BoilingProcess, context.BoilingProcessMechanic.Component);
            Assert.AreSame(context.CompleteBoiling, context.CompleteBoilingMechanic.Component);
        }

        [Test]
        public void EnableAutoPlay_ReplacesCounterWithAutoInput()
        {
            var context = Build();

            context.EnableAutoPlay();

            Assert.IsInstanceOf<AutoCounterInput>(context.Counter);
            Assert.IsInstanceOf<StubOrderStation>(context.OrderStation);
        }
    }
}
