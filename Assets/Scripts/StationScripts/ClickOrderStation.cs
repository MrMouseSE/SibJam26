using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using QueueScripts;

namespace StationScripts
{
    /// <summary>The player clicks a guest in the line.</summary>
    public class ClickOrderStation : IOrderStation
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;

        public ClickOrderStation(PointerComponent pointer, FrameClock clock)
        {
            _pointer = pointer;
            _clock = clock;
        }

        public async UniTask<Guest> ChooseGuest(IReadOnlyList<Guest> queue, CancellationToken ct)
        {
            do
            {
                await _clock.NextFrame(ct);
            } while (_pointer.Clicked == null || _pointer.Clicked.Kind != ClickTargetKind.Customer ||
                     _pointer.Clicked.QueueSlot >= queue.Count);

            return queue[_pointer.Clicked.QueueSlot];
        }
    }
}
