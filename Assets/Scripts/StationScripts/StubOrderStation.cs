using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using QueueScripts;

namespace StationScripts
{
    /// <summary>Placeholder: takes the first regular of the line (else the first guest) after one frame.</summary>
    public class StubOrderStation : IOrderStation
    {
        private readonly FrameClock _clock;

        public StubOrderStation(FrameClock clock)
        {
            _clock = clock;
        }

        public async UniTask<Guest> ChooseGuest(IReadOnlyList<Guest> queue, CancellationToken ct)
        {
            await _clock.NextFrame(ct);
            return queue.FirstOrDefault(g => g.Card != null) ?? queue[0];
        }
    }
}
