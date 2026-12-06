using System.Threading;
using Cysharp.Threading.Tasks;

namespace StationScripts
{
    /// <summary>What the player does next at the counter (clicks a tool).</summary>
    public interface ICounterInput
    {
        UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct);
    }
}
