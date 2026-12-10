using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;

namespace RunScreenScripts
{
    /// <summary>The player clicks the button of the run screen.</summary>
    public class ClickRunScreenInput : IRunScreenInput
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;

        public ClickRunScreenInput(PointerComponent pointer, FrameClock clock)
        {
            _pointer = pointer;
            _clock = clock;
        }

        public async UniTask Confirm(RunScreen screen, CancellationToken ct)
        {
            while (true)
            {
                await _clock.NextFrame(ct);
                var target = _pointer.Clicked;
                if (target != null && target.Kind == ClickTargetKind.Control && target.Control == ControlId.RunScreenOk) return;
            }
        }
    }
}
