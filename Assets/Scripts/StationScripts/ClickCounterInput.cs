using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;

namespace StationScripts
{
    /// <summary>The player clicks a tool on the counter or drops a carried item on a station; tools that cannot be used now do not react.</summary>
    public class ClickCounterInput : ICounterInput
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly IReadOnlyDictionary<StationId, IStation> _stations;
        private readonly IFocus _focus;

        public ClickCounterInput(PointerComponent pointer, FrameClock clock,
            DragMechanic drag, IReadOnlyDictionary<StationId, IStation> stations, IFocus focus)
        {
            _pointer = pointer;
            _clock = clock;
            _drag = drag;
            _stations = stations;
            _focus = focus;
        }

        public async UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct)
        {
            while (true)
            {
                await _clock.NextFrame(ct);
                var drop = _drag.Component.Drop;
                if (drop != null)
                {
                    if (drop.Target != null && drop.Target.Kind == ClickTargetKind.Station
                        && CarryRules.StepFor(drop.Item.Kind, drop.Target.Station, drink) is { } step
                        && _stations[step].CanUse(drink))
                    {
                        _drag.Claim();
                        return _stations[step];
                    }

                    // carried out of a close-up, landed nowhere: back to the counter
                    if (_focus.IsFocused) await _focus.Exit(ct);
                    continue; // the item glides home by itself (DragMechanic.TickDrops)
                }

                var target = _pointer.Clicked;
                if (target != null && target.Kind == ClickTargetKind.Station && !CarryRules.StartsByDrop(target.Station, drink)
                    && _stations[target.Station].CanUse(drink))
                    return _stations[target.Station];
            }
        }
    }
}
