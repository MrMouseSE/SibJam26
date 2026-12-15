using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;
using UnityEngine;

namespace StationScripts.ServeScripts
{
    /// <summary>Serving by drag and drop: saucer on the tray, cup on the saucer, extras (spoon, compliment, additive), the saucer to the guest.</summary>
    public class ServeStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly DragMechanic _drag;
        private readonly Func<PlaceState> _place;
        private readonly ServeSettings _settings;
        private readonly AdditiveSettings _additives;
        private readonly IServeView _view;
        private readonly IFocus _focus;

        private const string DefaultHint = "Блюдце на поднос, чашку на блюдце, отнесите гостю";

        public StationId Id => StationId.Serve;

        public ServeStation(FrameClock clock, DragMechanic drag, Func<PlaceState> place, ServeSettings settings,
            AdditiveSettings additives, IServeView view, IFocus focus)
        {
            _additives = additives;
            _clock = clock;
            _drag = drag;
            _place = place;
            _settings = settings;
            _view = view;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var stock = _place().Stock;
            _view.Open(drink.Recipe, stock.Cookies, stock.Chocolates, stock.Additives);
            _view.BringCup(drink.Recipe.Cup);
            await _focus.Enter(Id, ct);
            var hint = drink.IsAsOrdered && drink.OrderedAdditive != AdditiveMechanic.None
                ? $"{DefaultHint}\nГость просил: {_additives.Items[drink.OrderedAdditive].Name}"
                : DefaultHint;
            _view.ShowHint(hint);
            var saucerOn = false;
            var cupOn = false;
            var spoon = false;
            var compliment = Compliment.None;
            var added = AdditiveMechanic.None;
            var accuracy = 0f;
            var handedOver = false;
            while (!handedOver)
            {
                _drag.Expect(!saucerOn ? DragItemKind.Saucer : !cupOn ? DragItemKind.Cup : DragItemKind.Saucer,
                    cupOn ? ControlId.ServeGuest : ControlId.ServeTray); // diagnostics: what the panel waits for
                await _clock.NextFrame(ct);
                var drop = _drag.Component.Drop;
                if (drop == null || drop.Target == null || drop.Target.Kind != ClickTargetKind.Control) continue;
                var item = drop.Item;
                var control = drop.Target.Control;
                if (item.Kind == DragItemKind.Saucer && control == ControlId.ServeTray && !saucerOn)
                {
                    _drag.Claim();
                    _view.ShowHint(hint);
                    _view.PlaceSaucer(item);
                    _drag.Release(item);
                    saucerOn = true;
                }
                else if (item.Kind == DragItemKind.Cup && control == ControlId.ServeTray)
                {
                    if (!saucerOn)
                    {
                        _view.ShowHint("Сначала блюдце");
                        continue;
                    }

                    // the release point, not the sprite: a fast hand must not land the cup off-center
                    var point = drop.Point;
                    if (!PresentationMechanic.OnSaucer(point, _view.TrayPoint, _view.SaucerReach, out var landed))
                    {
                        _view.ShowHint("Мимо блюдца");
                        continue;
                    }

                    _drag.Claim();
                    _view.ShowHint(hint);
                    accuracy = landed;
                    _view.PlaceCup(item, point);
                    cupOn = true;
                }
                else if (item.Kind == DragItemKind.Spoon && control == ControlId.ServeTray && cupOn && !spoon)
                {
                    _drag.Claim();
                    _view.ShowHint(hint);
                    _view.PlaceSpoon(item);
                    spoon = true;
                }
                else if ((item.Kind == DragItemKind.Cookie || item.Kind == DragItemKind.Chocolate)
                         && control == ControlId.ServeTray && cupOn && compliment == Compliment.None)
                {
                    _drag.Claim();
                    _view.ShowHint(hint);
                    _view.PlaceCompliment(item);
                    compliment = item.Kind == DragItemKind.Cookie ? Compliment.Cookie : Compliment.Chocolate;
                }
                else if (item.Kind == DragItemKind.Additive && control == ControlId.ServeTray && cupOn
                         && added == AdditiveMechanic.None && drink.IsAsOrdered)
                {
                    _drag.Claim();
                    _view.ShowHint(hint);
                    _view.PlaceAdditive(item);
                    added = item.Index;
                }
                else if (item.Kind == DragItemKind.Saucer && control == ControlId.ServeGuest)
                {
                    if (!cupOn)
                    {
                        _view.ShowHint("Сначала чашка");
                        continue;
                    }

                    _drag.Claim();
                    _view.ShowHint(hint);
                    await _view.HandOver(item, _settings, ct);
                    handedOver = true;
                }
            }

            _drag.Expect(null);
            if (compliment == Compliment.Cookie) PantryMechanic.Consume(stock, DragItemKind.Cookie, 0);
            else if (compliment == Compliment.Chocolate) PantryMechanic.Consume(stock, DragItemKind.Chocolate, 0);
            if (added != AdditiveMechanic.None) PantryMechanic.Consume(stock, DragItemKind.Additive, added);
            var result = PresentationMechanic.Evaluate(_settings, accuracy, spoon, compliment);
            AdditiveMechanic.AddTo(result, _additives, drink, added);
            await _focus.Exit(ct);
            _view.Close();
            return result;
        }
    }
}
