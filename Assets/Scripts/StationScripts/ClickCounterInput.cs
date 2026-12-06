using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using StationScripts.PantryScripts;

namespace StationScripts
{
    /// <summary>The player clicks a tool on the counter; tools that cannot be used now do not react.</summary>
    public class ClickCounterInput : ICounterInput
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly IReadOnlyDictionary<StationId, IStation> _stations;

        public ClickCounterInput(PointerComponent pointer, FrameClock clock,
            DragMechanic drag, IReadOnlyDictionary<StationId, IStation> stations)
        {
            _pointer = pointer;
            _clock = clock;
            _drag = drag;
            _stations = stations;
        }

        public async UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct)
        {
            while (true)
            {
                await _clock.NextFrame(ct);
                var drop = _drag.Component.Drop;
                if (drop != null && drop.Target != null && drop.Target.Kind == ClickTargetKind.Station
                    && PantryMechanic.IsPantry(drop.Item.Kind)
                    && drop.Target.Station == PantryMechanic.TargetFor(drop.Item.Kind)
                    && _stations[PantryMechanic.StepFor(drop.Item.Kind)].CanUse(drink))
                {
                    var step = _stations[PantryMechanic.StepFor(drop.Item.Kind)];
                    _drag.Claim();
                    return step;
                }

                var target = _pointer.Clicked;
                if (target != null && target.Kind == ClickTargetKind.Station && _stations[target.Station].CanUse(drink))
                    return _stations[target.Station];
            }
        }
    }
}
