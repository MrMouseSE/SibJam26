using System.IO;
using AnimationDescriptionsScripts;
using GameStartupScripts;
using NUnit.Framework;
using RegularsScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.WaterScripts;
using StationScripts.PantryScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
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
            Assert.IsNotNull(context.StartGameMechanic);
            Assert.IsNotNull(context.ExitGameMechanic);
            Assert.IsNotNull(context.RunMechanic);
            Assert.IsNotNull(context.OrderStation);
            Assert.IsNotNull(context.Counter);
            Assert.IsInstanceOf<ClickCounterInput>(context.Counter);
            Assert.IsInstanceOf<ClickShopInput>(context.ShopInput);
            Assert.IsInstanceOf<ClickCardInput>(context.CardInput);
            Assert.AreEqual(15, context.Stations.Count); // 10 recipe steps + water + 3 ways to the bin + refusal
            Assert.IsInstanceOf<WaterStation>(context.Stations[StationId.Water]);
            Assert.IsInstanceOf<StationScripts.TrashScripts.TrashStation>(context.Stations[StationId.TrashCup]);
            Assert.IsInstanceOf<StationScripts.RefuseScripts.RefuseStation>(context.Stations[StationId.Refuse]);

            Assert.IsInstanceOf<GrindStation>(context.Stations[StationId.Grind]);
            Assert.IsInstanceOf<ExtractStation>(context.Stations[StationId.Extract]);
        }

        [Test]
        public void EnableAutoPlay_ReplacesCounterWithAutoInput()
        {
            var context = Build();

            context.EnableAutoPlay();

            Assert.IsInstanceOf<AutoCounterInput>(context.Counter);
            Assert.IsInstanceOf<StubOrderStation>(context.OrderStation);
            Assert.IsInstanceOf<StubStation>(context.Stations[StationId.Grind]);
            Assert.IsInstanceOf<StubStation>(context.Stations[StationId.Extract]);
            Assert.IsInstanceOf<AutoPantryStation>(context.Stations[StationId.TakeCoffee]);
            Assert.IsInstanceOf<WaterStation>(context.Stations[StationId.Water]);
            Assert.IsInstanceOf<AutoShopInput>(context.ShopInput);
            Assert.IsInstanceOf<AutoCardInput>(context.CardInput);
        }
    }
}
