using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using StationScripts.PantryScripts;

namespace StationScripts.AddToCupScripts
{
    /// <summary>Dev / CLI auto-play only: a portion in the middle of the green band, one portion of the stock spent.</summary>
    public class AutoAddToCupStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly AddToCupSettings _settings;
        private readonly Func<PlaceState> _place;

        public StationId Id => StationId.AddToCup;

        public AutoAddToCupStation(FrameClock clock, AddToCupSettings settings, Func<PlaceState> place)
        {
            _clock = clock;
            _settings = settings;
            _place = place;
        }

        public bool CanUse(DrinkInProgress drink) =>
            StationRules.CanDo(drink, Id) && PantryMechanic.HasCupIngredient(_place().Stock, drink);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            await _clock.NextFrame(ct);
            var ingredient = AddToCupMechanic.Ingredient(_settings, drink.Recipe);
            PantryMechanic.Consume(_place().Stock, DragItemKind.CupIngredient, drink.Recipe.Ingredient);
            return AddToCupMechanic.Evaluate(_settings, ingredient, (ingredient.Target.x + ingredient.Target.y) / 2f);
        }
    }
}
