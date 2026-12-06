using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using RunScripts;

namespace StationScripts
{
    /// <summary>Placeholder order: a random drink from the menu after one frame.</summary>
    public class StubOrderStation : IOrderStation
    {
        private readonly RunDescription _description;
        private readonly Func<IRandom> _random; // the week's random changes every week
        private readonly FrameClock _clock;

        public StubOrderStation(RunDescription description, Func<IRandom> random, FrameClock clock)
        {
            _description = description;
            _random = random;
            _clock = clock;
        }

        public async UniTask<DrinkInProgress> TakeOrder(CancellationToken ct)
        {
            await _clock.NextFrame(ct);
            var recipe = _description.Menu[_random().Range(0, _description.Menu.Count)];
            return new DrinkInProgress(recipe);
        }
    }
}
