using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;

namespace StationScripts
{
    /// <summary>The player clicks a tool on the counter; tools that cannot be used now do not react.</summary>
    public class ClickCounterInput : ICounterInput
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;
        private readonly IReadOnlyDictionary<StationId, IStation> _stations;

        public ClickCounterInput(PointerComponent pointer, FrameClock clock,
            IReadOnlyDictionary<StationId, IStation> stations)
        {
            _pointer = pointer;
            _clock = clock;
            _stations = stations;
        }

        public async UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct)
        {
            while (true)
            {
                await _clock.NextFrame(ct);
                var target = _pointer.Clicked;
                if (target != null && target.Kind == ClickTargetKind.Station && _stations[target.Station].CanUse(drink))
                    return _stations[target.Station];
            }
        }
    }
}
