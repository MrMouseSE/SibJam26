using System.Threading;
using Cysharp.Threading.Tasks;

namespace StationScripts
{
    /// <summary>
    /// One counter mechanic. A new mechanic = a new IStation + a step in the recipes;
    /// the game flow does not change.
    /// </summary>
    public interface IStation
    {
        StationId Id { get; }
        bool CanUse(DrinkInProgress drink);
        UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct);
    }
}
