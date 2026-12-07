using System.Threading;
using Cysharp.Threading.Tasks;
using StationScripts;

namespace FocusScripts
{
    /// <summary>Enter / leave the full-screen close-up of a station.</summary>
    public interface IFocus
    {
        UniTask Enter(StationId id, CancellationToken ct);
        UniTask Exit(CancellationToken ct);

        /// <summary>A close-up is open.</summary>
        bool IsFocused { get; }
    }
}
