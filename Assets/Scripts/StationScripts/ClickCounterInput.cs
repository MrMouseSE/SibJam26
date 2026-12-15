using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using StationScripts.AddToCupScripts;
using StationScripts.PantryScripts;

namespace StationScripts
{
    /// <summary>
    /// The player clicks a tool on the counter or drops a carried item on a station. CarryRules.Check decides, the same
    /// rule lights the stations that accept what is in hand; a refused action costs nothing and says why.
    /// </summary>
    public class ClickCounterInput : ICounterInput
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly IReadOnlyDictionary<StationId, IStation> _stations;
        private readonly IFocus _focus;
        private readonly ICounterFeedback _feedback;
        private readonly Func<PantryStock> _stock;
        private readonly AddToCupSettings _cup;

        public ClickCounterInput(PointerComponent pointer, FrameClock clock, DragMechanic drag,
            IReadOnlyDictionary<StationId, IStation> stations, IFocus focus, ICounterFeedback feedback,
            Func<PantryStock> stock, AddToCupSettings cup)
        {
            _pointer = pointer;
            _clock = clock;
            _drag = drag;
            _stations = stations;
            _focus = focus;
            _feedback = feedback;
            _stock = stock;
            _cup = cup;
        }

        /// <summary>The answer for an item (null: a click) on a station; the station's CanUse has the last word.</summary>
        public CarryCheck Check(DragItemKind? item, StationId target, DrinkInProgress drink) =>
            CarryRules.Check(item, target, drink, step => _stations.TryGetValue(step, out var s) && s.CanUse(drink), _stock(), _cup);

        /// <summary>The stations that accept the item now; nothing in hand — any item or a click.</summary>
        public List<StationId> Targets(DrinkInProgress drink, DragItemKind? carried)
        {
            var accepted = new List<StationId>();
            foreach (StationId target in Enum.GetValues(typeof(StationId)))
            {
                var yes = carried != null
                    ? Check(carried, target, drink).Accepted
                    : Check(null, target, drink).Accepted || Array.Exists(CarryRules.CounterItems, k => Check(k, target, drink).Accepted);
                if (yes) accepted.Add(target);
            }

            return accepted;
        }

        public async UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct)
        {
            DragItemKind? shown = null;
            _feedback.ShowTargets(drink, Targets(drink, null), null);
            while (true)
            {
                await _clock.NextFrame(ct);
                var carried = _drag.Component.Grabbed != null ? _drag.Component.Grabbed.Kind : (DragItemKind?)null;
                if (carried != shown)
                {
                    shown = carried;
                    _feedback.ShowTargets(drink, Targets(drink, carried), carried);
                }

                var drop = _drag.Component.Drop;
                if (drop != null)
                {
                    if (CarryRules.TargetOf(drop) is { } target)
                    {
                        var check = Check(drop.Item.Kind, target, drink);
                        if (check.Accepted)
                        {
                            _feedback.ShowRefusal(null);
                            _drag.Claim();
                            return _stations[check.Step.Value];
                        }

                        _feedback.ShowRefusal(check.Refusal); // the item glides home by itself (DragMechanic.TickDrops)
                    }

                    // carried out of a close-up, landed nowhere: back to the counter
                    if (_focus.IsFocused) await _focus.Exit(ct);
                    continue;
                }

                var clicked = _pointer.Clicked;
                if (clicked != null && clicked.Kind == ClickTargetKind.Station)
                {
                    var check = Check(null, clicked.Station, drink);
                    if (check.Accepted)
                    {
                        _feedback.ShowRefusal(null);
                        return _stations[check.Step.Value];
                    }

                    _feedback.ShowRefusal(check.Refusal);
                }
            }
        }
    }
}
