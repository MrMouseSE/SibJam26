using System.Threading;
using Cysharp.Threading.Tasks;
using RunScripts;

namespace MapScripts
{
    /// <summary>The player picks the next cafe on the city map: returns a node among MapMechanic.Next.</summary>
    public interface IMapInput
    {
        UniTask<int> Choose(RunState run, CancellationToken ct);
    }
}
