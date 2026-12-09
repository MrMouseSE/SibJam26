using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using StationScripts.PortafilterScripts;

namespace StationScripts.TrashScripts
{
    /// <summary>
    /// The trash bin: the portafilter, the cup or the pitcher dropped into it is emptied and goes back to its rest spot;
    /// the steps of what was in it are lost (TrashMechanic). One instance per item: the step tells what was thrown.
    /// </summary>
    public class TrashStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly DragMechanic _drag;
        private readonly EspressoToolsMechanic _tools;
        private readonly IFocus _focus;
        private readonly int _ticks;

        public StationId Id { get; }

        public TrashStation(StationId id, FrameClock clock, DragMechanic drag, EspressoToolsMechanic tools, IFocus focus, int ticks)
        {
            Id = id;
            _clock = clock;
            _drag = drag;
            _tools = tools;
            _focus = focus;
            _ticks = ticks;
        }

        public bool CanUse(DrinkInProgress drink) => TrashMechanic.CanThrow(Id, drink);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var item = _drag.Component.Claimed; // ClickCounterInput claimed the drop on the bin
            if (_focus.IsFocused) await _focus.Exit(ct);
            await _clock.NextFrame(ct); // the place of a dumping animation
            _tools.Empty(item, drink.Order);
            return TrashMechanic.Throw(Id, drink, _ticks);
        }
    }
}
