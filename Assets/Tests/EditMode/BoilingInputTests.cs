using System.Collections.Generic;
using System.IO;
using System.Threading;
using AnimationDescriptionsScripts;
using Cysharp.Threading.Tasks;
using GameStartupScripts;
using NUnit.Framework;
using RunScripts;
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
            var game = new GameContext(Create<AnimationsDescription>(), Create<RunDescription>(), null,
                new RunSaveStore(Path.Combine(Path.GetTempPath(), "boiling_test_run.json")), new ClockSeedSource());
            game.CompleteBoiling.IsBoilingComplete = true;
            using var cts = new CancellationTokenSource();

            var boil = game.BoilingProcessMechanic.Boil(cts.Token);

            Assert.IsFalse(game.CompleteBoiling.IsBoilingComplete);
            Assert.AreEqual(UniTaskStatus.Pending, boil.Status);
            cts.Cancel();
        }
    }
}
