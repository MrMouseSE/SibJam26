using System.Threading;
using Cysharp.Threading.Tasks;

namespace RunScreenScripts
{
    /// <summary>The player reads a run screen and presses its button.</summary>
    public interface IRunScreenInput
    {
        UniTask Confirm(RunScreen screen, CancellationToken ct);
    }
}
