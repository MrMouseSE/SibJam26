using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;

namespace StationScripts.PantryScripts
{
    /// <summary>
    /// Dev / CLI auto-play only: takes coffee or milk without drag and drop, spending the stock like the real
    /// station (the preferred jar / carton, else the first one with portions).
    /// </summary>
    public class AutoPantryStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly PantrySettings _settings;
        private readonly Func<PlaceState> _place;
        private readonly int _preferred;

        public StationId Id { get; }

        public AutoPantryStation(StationId id, FrameClock clock, PantrySettings settings, Func<PlaceState> place, int preferred)
        {
            Id = id;
            _clock = clock;
            _settings = settings;
            _place = place;
            _preferred = preferred;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            await _clock.NextFrame(ct);
            var stock = _place().Stock;
            if (Id == StationId.TakeCoffee)
            {
                var jar = PantryMechanic.PickAvailable(stock.Jars, _preferred);
                PantryMechanic.Consume(stock, DragItemKind.CoffeeJar, jar);
                return PantryMechanic.TakeCoffee(_settings.Jars[jar]);
            }

            var milk = PantryMechanic.PickAvailable(stock.Milks, PantryMechanic.PreferredMilk(drink)); // the guest's carton if any
            PantryMechanic.Consume(stock, DragItemKind.MilkCarton, milk);
            return PantryMechanic.TakeMilk(_settings.Milks[milk], milk);
        }
    }
}
