using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using QueueScripts;

namespace StationScripts
{
    /// <summary>Placeholder: takes the first guest of the line after one frame.</summary>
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
            return queue[0];
        }
    }
}
