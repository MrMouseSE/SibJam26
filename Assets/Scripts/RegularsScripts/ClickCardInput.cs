using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;

namespace RegularsScripts
{
    /// <summary>The player clicks one of the two buttons of the card panel.</summary>
    public class ClickCardInput : ICardInput
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;

        public ClickCardInput(PointerComponent pointer, FrameClock clock)
        {
            _pointer = pointer;
            _clock = clock;
        }

        public async UniTask<bool> Answer(CardQuestion question, CancellationToken ct)
        {
            while (true)
            {
                await _clock.NextFrame(ct);
                var target = _pointer.Clicked;
                if (target == null || target.Kind != ClickTargetKind.Control) continue;
                if (target.Control == ControlId.CardYes) return true;
                if (target.Control == ControlId.CardNo) return false;
            }
        }
    }
}
