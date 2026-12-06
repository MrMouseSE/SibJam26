using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;

namespace StationScripts.PantryScripts
{
    /// <summary>A jar dropped on the grinder: pour the beans into the hopper.</summary>
    public class TakeCoffeeStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly DragMechanic _drag;
        private readonly PantrySettings _settings;
        private readonly IPantryView _view;

        public StationId Id => StationId.TakeCoffee;

        public TakeCoffeeStation(FrameClock clock, DragMechanic drag, PantrySettings settings, IPantryView view)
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
            await ItemMotion.Pour(_clock, item.transform, _view.HopperPourPoint, _settings, _view.FillHopper, ct);
            _drag.Release(item);
            return PantryMechanic.TakeCoffee(_settings.Jars[item.Index]);
        }
    }
}
