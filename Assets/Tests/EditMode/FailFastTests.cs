using System;
using System.Threading;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using GameStartupScripts;
using GameFlowScripts;
using NUnit.Framework;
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

        [Test]
        public void ExceptionAfterNextFrame_FaultsAwaitingTask_NotTick()
        {
            // In the game that task is CoffeeGameFlow.Run, awaited by Bootstrap (UniTaskVoid) -> GameCrashHandler
            // (covered by ForgottenUniTask_Exception_ReachesCrashHandler).
            var clock = new FrameClock();

            async UniTask Flow()
            {
                await clock.NextFrame(CancellationToken.None);
                throw new InvalidOperationException("from the flow");
            }

            var task = Flow();

            Assert.DoesNotThrow(() => clock.Tick(0.016f));
            Assert.AreEqual(UniTaskStatus.Faulted, task.Status);
            Assert.Throws<InvalidOperationException>(() => task.GetAwaiter().GetResult());
        }
    }
}
