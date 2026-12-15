using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;

namespace StationScripts.PantryScripts
{
    /// <summary>A carton dropped on the steam station: pour the milk into the pitcher.</summary>
    public class TakeMilkStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly DragMechanic _drag;
        private readonly PantrySettings _settings;
        private readonly IPantryView _view;
        private readonly Func<PlaceState> _place;
        private readonly ICounterSounds _sounds;

        public StationId Id => StationId.TakeMilk;

        public TakeMilkStation(FrameClock clock, DragMechanic drag, PantrySettings settings, IPantryView view,
            Func<PlaceState> place, ICounterSounds sounds)
        {
            _sounds = sounds;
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
            _sounds.Play(CounterSound.MilkPour); // the carton was accepted over the pitcher: one pour
            await ItemMotion.Pour(_clock, item.transform, _view.PitcherPourPoint, _settings, _view.FillPitcher, ct);
            var stock = _place().Stock;
            PantryMechanic.Consume(stock, item.Kind, item.Index); // one portion poured
            _view.ShowStock(stock);
            _drag.Release(item);
            return PantryMechanic.TakeMilk(_settings.Milks[item.Index], item.Index);
        }
    }
}
