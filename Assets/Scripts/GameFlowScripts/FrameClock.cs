using System.Threading;
using Cysharp.Threading.Tasks;

namespace GameFlowScripts
{
    /// <summary>
    /// Frames for the game flow. The runner calls Tick once per frame (after the per-frame systems),
    /// so the per-frame order is explicit, and the flow can be stepped without Unity's player loop
    /// (tests, balance simulator). NextFrame completes with deltaTime on the next Tick only.
    /// </summary>
    public class FrameClock
    {
        private UniTaskCompletionSource<float> _frame = new();

        public UniTask<float> NextFrame(CancellationToken ct)
        {
            return _frame.Task.AttachExternalCancellation(ct);
        }

        public void Tick(float deltaTime)
        {
            var current = _frame;
            _frame = new UniTaskCompletionSource<float>(); // before completing: a continuation awaiting again waits for the next Tick
            current.TrySetResult(deltaTime);
        }
    }
}
