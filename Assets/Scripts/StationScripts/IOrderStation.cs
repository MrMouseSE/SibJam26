using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using QueueScripts;

namespace StationScripts
{
    /// <summary>Choosing which guest of the line to serve next.</summary>
    public interface IOrderStation
    {
        UniTask<Guest> ChooseGuest(IReadOnlyList<Guest> queue, CancellationToken ct);
    }
}
