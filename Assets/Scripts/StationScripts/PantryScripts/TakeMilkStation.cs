using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;

namespace StationScripts.PantryScripts
{
    /// <summary>A carton dropped on the steam station: pour the milk into the pitcher.</summary>
    public class TakeMilkStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly DragMechanic _drag;
        private readonly PantrySettings _settings;
        private readonly IPantryView _view;

        public StationId Id => StationId.TakeMilk;

        public TakeMilkStation(FrameClock clock, DragMechanic drag, PantrySettings settings, IPantryView view)
        {
            _clock = clock;
            _drag = drag;
            _settings = settings;
            _view = view;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var item = _drag.Component.Claimed;
            await ItemMotion.Pour(_clock, item.transform, _view.PitcherPourPoint, _settings, _view.FillPitcher, ct);
            _drag.Release(item);
            return PantryMechanic.TakeMilk(_settings.Milks[item.Index]);
        }
    }
}
