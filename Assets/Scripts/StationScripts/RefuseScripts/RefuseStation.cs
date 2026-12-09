using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;

namespace StationScripts.RefuseScripts
{
    /// <summary>
    /// "Извиниться и отказать" by the ticket: the way out when the order is not worth making. The guest leaves without a
    /// drink and without paying; the flow takes the hype (ServeMechanic.Refuse).
    /// </summary>
    public class RefuseStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly IFocus _focus;
        private readonly int _ticks;

        public StationId Id => StationId.Refuse;

        public RefuseStation(FrameClock clock, IFocus focus, int ticks)
        {
            _clock = clock;
            _focus = focus;
            _ticks = ticks;
        }

        public bool CanUse(DrinkInProgress drink) => !drink.IsFinished;

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            if (_focus.IsFocused) await _focus.Exit(ct);
            await _clock.NextFrame(ct);
            return new StationResult { Ticks = _ticks };
        }
    }
}
