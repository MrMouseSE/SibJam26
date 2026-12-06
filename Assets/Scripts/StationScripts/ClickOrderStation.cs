using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;

namespace StationScripts
{
    /// <summary>Stub order: a click on the guest gives a random drink from the menu.</summary>
    public class ClickOrderStation : IOrderStation
    {
        private readonly PointerComponent _pointer;
        private readonly RunDescription _description;
        private readonly Func<IRandom> _random; // the week's random changes every week
        private readonly FrameClock _clock;

        public ClickOrderStation(PointerComponent pointer, RunDescription description, Func<IRandom> random,
            FrameClock clock)
        {
            _pointer = pointer;
            _description = description;
            _random = random;
            _clock = clock;
        }

        public async UniTask<DrinkInProgress> TakeOrder(CancellationToken ct)
        {
            do
            {
                await _clock.NextFrame(ct);
            } while (_pointer.Clicked == null || _pointer.Clicked.Kind != ClickTargetKind.Customer);

            var recipe = _description.Menu[_random().Range(0, _description.Menu.Count)];
            return new DrinkInProgress(recipe);
        }
    }
}
