using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;

namespace MapScripts
{
    /// <summary>The player clicks a cafe the current one leads to (ClickTarget ControlId.MapNode, Index — the node).</summary>
    public class ClickMapInput : IMapInput
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;

        public ClickMapInput(PointerComponent pointer, FrameClock clock)
        {
            _pointer = pointer;
            _clock = clock;
        }

        public async UniTask<int> Choose(RunState run, CancellationToken ct)
        {
            var next = MapMechanic.Next(run);
            while (true)
            {
                await _clock.NextFrame(ct);
                var target = _pointer.Clicked;
                if (target != null && target.Kind == ClickTargetKind.Control && target.Control == ControlId.MapNode &&
                    next.Contains(target.Index))
                    return target.Index;
            }
        }
    }
}
