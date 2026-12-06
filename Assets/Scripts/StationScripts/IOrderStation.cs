using System.Threading;
using Cysharp.Threading.Tasks;

namespace StationScripts
{
    /// <summary>Taking an order creates the drink.</summary>
    public interface IOrderStation
    {
        UniTask<DrinkInProgress> TakeOrder(CancellationToken ct);
    }
}
