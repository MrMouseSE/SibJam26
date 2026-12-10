using System.Threading;
using Cysharp.Threading.Tasks;

namespace RunScreenScripts
{
    /// <summary>Dev / CLI auto-play only: every run screen is passed at once.</summary>
    public class AutoRunScreenInput : IRunScreenInput
    {
        public UniTask Confirm(RunScreen screen, CancellationToken ct) => UniTask.CompletedTask;
    }
}
