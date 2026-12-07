using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;

namespace StationScripts.PantryScripts
{
    /// <summary>A jar dropped on the grinder: pour the beans into the hopper.</summary>
    public class TakeCoffeeStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly DragMechanic _drag;
        private readonly PantrySettings _settings;
        private readonly IPantryView _view;
        private readonly Func<PlaceState> _place;

        public StationId Id => StationId.TakeCoffee;

        public TakeCoffeeStation(FrameClock clock, DragMechanic drag, PantrySettings settings, IPantryView view,
            Func<PlaceState> place)
        {
            _clock = clock;
            _drag = drag;
            _settings = settings;
            _view = view;
            _place = place;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var item = _drag.Component.Claimed;
            await ItemMotion.Pour(_clock, item.transform, _view.HopperPourPoint, _settings, _view.FillHopper, ct);
            var stock = _place().Stock;
            PantryMechanic.Consume(stock, item.Kind, item.Index); // one portion poured
            _view.ShowStock(stock);
            _drag.Release(item);
            return PantryMechanic.TakeCoffee(_settings.Jars[item.Index]);
        }
    }
}
