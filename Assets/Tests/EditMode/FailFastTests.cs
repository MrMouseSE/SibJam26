using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using GameStartupScripts;
using GameSystemsScripts;
using NUnit.Framework;
using ScenesOperatingScripts;
using UnityEngine;
using UnityEngine.TestTools;

namespace Tests.EditMode
{
    /// <summary>Fail-fast policy: no exception may be swallowed, every one reaches GameCrashHandler.</summary>
    public class FailFastTests
    {
        private int _haltCount;

        [SetUp]
        public void SetUp()
        {
            _haltCount = 0;
            GameCrashHandler.Uninstall();
            GameCrashHandler.Halt = () => _haltCount++;
            GameCrashHandler.ContextProvider = () => "test-context";
            GameCrashHandler.Install();
        }

        [TearDown]
        public void TearDown()
        {
            GameCrashHandler.Uninstall();
            GameCrashHandler.ContextProvider = null;
        }

        [Test]
        public void UpdateSystems_ExceptionInSystem_IsNotSwallowed()
        {
            var handler = new GameSystemsHandler();
            handler.AddGameSystem(new ThrowingSystem());

            Assert.Throws<InvalidOperationException>(() => handler.UpdateSystems(0.016f));
        }

        [Test]
        public void Crash_LogsContextAndHaltsOnce()
        {
            LogAssert.Expect(LogType.Error, new Regex(@"\[CRASH\].*test-context"));
            LogAssert.Expect(LogType.Exception, new Regex("first"));

            GameCrashHandler.Crash(new InvalidOperationException("first"));
            GameCrashHandler.Crash(new InvalidOperationException("second"));

            Assert.IsTrue(GameCrashHandler.HasCrashed);
            Assert.AreEqual(1, _haltCount);
        }

        [Test]
        public void Crash_OperationCanceled_IsIgnored()
        {
            GameCrashHandler.Crash(new OperationCanceledException());

            Assert.IsFalse(GameCrashHandler.HasCrashed);
            Assert.AreEqual(0, _haltCount);
        }

        [Test]
        public void ForgottenUniTask_Exception_ReachesCrashHandler()
        {
            LogAssert.Expect(LogType.Error, new Regex(@"\[CRASH\]"));
            LogAssert.Expect(LogType.Exception, new Regex("from forget"));

            ThrowAsync().Forget();

            Assert.AreEqual(1, _haltCount);
        }

        [Test]
        public void ExceptionLoggedByUnity_HaltsGame()
        {
            LogAssert.ignoreFailingMessages = true;
            Debug.LogException(new InvalidOperationException("from a MonoBehaviour callback"));
            LogAssert.ignoreFailingMessages = false;

            Assert.AreEqual(1, _haltCount);
        }

        private static async UniTaskVoid ThrowAsync()
        {
            await UniTask.CompletedTask;
            throw new InvalidOperationException("from forget");
        }

        private class ThrowingSystem : IGameSystem
        {
            public void Initialize(GameSystemsHandler gameSystemsHandler) { }
            public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime) => throw new InvalidOperationException();
            public void DisposeSystem() { }
        }
    }

    public class GameSystemsHandlerTests
    {
        [Test]
        public void UpdateSystems_RunsInRegistrationOrder()
        {
            var calls = new List<string>();
            var handler = new GameSystemsHandler();
            handler.AddGameSystem(new RecordingSystemA(calls));
            handler.AddGameSystem(new RecordingSystemB(calls));
            handler.AddGameSystem(new RecordingSystemC(calls));

            handler.UpdateSystems(0.016f);

            CollectionAssert.AreEqual(new[] { "A", "B", "C" }, calls);
        }

        [Test]
        public void UpdateSystems_AfterDispose_StopsImmediately()
        {
            var calls = new List<string>();
            var handler = new GameSystemsHandler();
            handler.AddGameSystem(new DisposingSystem(calls));
            handler.AddGameSystem(new RecordingSystemB(calls));

            handler.UpdateSystems(0.016f);

            Assert.IsFalse(handler.IsRunning);
            CollectionAssert.AreEqual(new[] { "dispose" }, calls);
        }

        private abstract class RecordingSystem : IGameSystem
        {
            private readonly List<string> _calls;
            private readonly string _name;
            protected RecordingSystem(List<string> calls, string name) { _calls = calls; _name = name; }
            public void Initialize(GameSystemsHandler gameSystemsHandler) { }
            public virtual void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime) => _calls.Add(_name);
            public void DisposeSystem() { }
        }

        private class RecordingSystemA : RecordingSystem { public RecordingSystemA(List<string> c) : base(c, "A") { } }
        private class RecordingSystemB : RecordingSystem { public RecordingSystemB(List<string> c) : base(c, "B") { } }
        private class RecordingSystemC : RecordingSystem { public RecordingSystemC(List<string> c) : base(c, "C") { } }

        private class DisposingSystem : RecordingSystem
        {
            private readonly List<string> _calls;
            public DisposingSystem(List<string> calls) : base(calls, "dispose") { _calls = calls; }
            public override void UpdateSystem(GameSystemsHandler handler, float deltaTime)
            {
                _calls.Add("dispose");
                handler.DisposeSystems();
            }
        }
    }
}
