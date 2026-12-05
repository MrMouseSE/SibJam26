using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class FrameClockTests
    {
        private static async UniTask CountFrames(FrameClock clock, int frames, int[] counter, CancellationToken ct)
        {
            for (var i = 0; i < frames; i++)
            {
                await clock.NextFrame(ct);
                counter[0]++;
            }
        }

        [Test]
        public void NextFrame_CompletesOnTickWithDeltaTime()
        {
            var clock = new FrameClock();
            var task = clock.NextFrame(CancellationToken.None);
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);

            clock.Tick(0.5f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.AreEqual(0.5f, task.GetAwaiter().GetResult());
        }

        [Test]
        public void Loop_AdvancesOneFramePerTick()
        {
            var clock = new FrameClock();
            var counter = new int[1];
            var task = CountFrames(clock, 3, counter, CancellationToken.None);

            clock.Tick(0.1f);
            clock.Tick(0.1f);
            Assert.AreEqual(2, counter[0]);
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);

            clock.Tick(0.1f);
            Assert.AreEqual(3, counter[0]);
            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
        }

        [Test]
        public void NextFrame_CancellationCancelsTask()
        {
            var clock = new FrameClock();
            using var cts = new CancellationTokenSource();
            var task = clock.NextFrame(cts.Token);

            cts.Cancel();

            Assert.AreEqual(UniTaskStatus.Canceled, task.Status);
        }
    }
}
