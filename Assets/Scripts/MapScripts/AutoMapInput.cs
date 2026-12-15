using System.Threading;
using Cysharp.Threading.Tasks;
using RunScripts;

namespace MapScripts
{
    /// <summary>Dev / CLI auto-play only: any road forward, the same for the same run seed.</summary>
    public class AutoMapInput : IMapInput
    {
        public UniTask<int> Choose(RunState run, CancellationToken ct) =>
            UniTask.FromResult(MapMechanic.BotChoice(run, new SeededRandom(run.Seed + run.Path.Count)));
    }
}
