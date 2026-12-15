using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PantryScripts;
using StationScripts.PortafilterScripts;
using StationScripts.PourMilkScripts;

namespace StationScripts.AddToCupScripts
{
    /// <summary>
    /// «Добавить в чашку»: the cup dropped on the latte art spot opens the close-up with the ingredients; bring the
    /// recipe's one over the cup, hold to put a portion in, release inside the green band. One portion of the stock.
    /// </summary>
    public class AddToCupStation : IStation
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly RunDescription _description;
        private readonly AddToCupSettings _settings;
        private readonly Func<RunState> _run;
        private readonly ILatteArtView _view;
        private readonly IFocus _focus;
        private readonly Func<PlaceState> _place;

        public StationId Id => StationId.AddToCup;

        public AddToCupStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, RunDescription description,
            ILatteArtView view, IFocus focus, Func<RunState> run, Func<PlaceState> place)
        {
            _description = description;
            _settings = description.AddToCup;
            _run = run;
            _pointer = pointer;
            _drag = drag;
            _clock = clock;
            _view = view;
            _focus = focus;
            _place = place;
        }

        /// <summary>The step is due and the recipe's ingredient has a portion: an empty one never takes the cup (Audit 2026-12-15 § 1).</summary>
        public bool CanUse(DrinkInProgress drink) =>
            StationRules.CanDo(drink, Id) && PantryMechanic.HasCupIngredient(_place().Stock, drink);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var cup = _drag.Component.Claimed; // the cup dropped on the latte art spot, claimed by ClickCounterInput
            var index = drink.Recipe.Ingredient;
            var ingredient = _settings.Items[index];
            var stock = _place().Stock;
            _view.OpenAdd(ingredient.Name, ingredient.Target, AddToCupMechanic.Shown(_description, _run(), stock.CupIngredients));
            _view.PlaceCup(cup);
            await _focus.Enter(Id, ct);

            _view.ShowHint($"Поднесите к чашке: {ingredient.Name}");
            DragItem item;
            while (true)
            {
                await _clock.NextFrame(ct);
                if (!PortafilterMechanic.TryPlace(_drag, DragItemKind.CupIngredient, ControlId.LattePitcher, out item)) continue;
                if (item.Index == index) break;
                _drag.Release(item); // not this recipe's: it goes back to its place
                _view.ShowHint($"Не то — нужно: {ingredient.Name}");
            }

            _view.PlaceIngredient(item);
            var fill = await PourMilkStation.Fill(_pointer, _clock, _settings.FillSeconds, _settings.AutoStopFill,
                "Зажмите — порция растёт. Отпустите в зелёной зоне", _view, ct);

            PantryMechanic.Consume(stock, DragItemKind.CupIngredient, index);
            var result = AddToCupMechanic.Evaluate(_settings, ingredient, fill);
            _view.ShowPourResult(AddToCupMechanic.ResultText(ingredient, fill));
            _view.FinishCup(drink.Recipe.Cup);

            var shown = 0f;
            while (shown < _settings.ResultSeconds) shown += await _clock.NextFrame(ct);
            _drag.Release(item); // back to its place in the close-up
            _view.ReleaseCup();
            await _focus.Exit(ct);
            _view.Close();
            return result;
        }
    }
}
