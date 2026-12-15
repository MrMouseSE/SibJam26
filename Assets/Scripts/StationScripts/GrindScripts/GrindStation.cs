using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using StationScripts.PortafilterScripts;
using UnityEngine;

namespace StationScripts.GrindScripts
{
    /// <summary>Turn the dial crank, then hold the grinder button to dose.</summary>
    public class GrindStation : IStation
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly GrindSettings _baseSettings;
        private readonly Func<float> _ease;
        private GrindSettings _settings; // eased by the cafe's equipment for the current use
        private readonly Func<PlaceState> _place;
        private readonly IGrindView _view;
        private readonly IFocus _focus;
        private readonly ICounterSounds _sounds;

        public StationId Id => StationId.Grind;

        public GrindStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, GrindSettings settings,
            Func<PlaceState> place, IGrindView view, IFocus focus, Func<float> ease, ICounterSounds sounds)
        {
            _sounds = sounds;
            _pointer = pointer;
            _drag = drag;
            _clock = clock;
            _baseSettings = settings;
            _ease = ease;
            _place = place;
            _view = view;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            // the cafe's equipment makes the mini-game easier; the drink sets its own dose (the doppio more)
            _settings = GrindMechanic.ForRecipe(GrindMechanic.Eased(_baseSettings, _ease()), drink.Recipe);
            var setting = _place().GrinderSetting;
            var target = drink.Values[DrinkValues.GrindTarget];
            var portafilter = _drag.Component.Claimed; // claimed by ClickCounterInput a moment ago
            _view.Open(_settings, setting, target);
            _view.PlacePortafilter(portafilter);
            await _focus.Enter(Id, ct);

            // Phase 1: turn the crank until the grinder button is pressed
            var dialing = false;
            while (true)
            {
                var dt = await _clock.NextFrame(ct);
                _view.Tick(dt);
                var clicked = _pointer.Clicked;
                if (clicked != null && clicked.Kind == ClickTargetKind.Control)
                {
                    if (clicked.Control == ControlId.GrindButton) break;

                    if (clicked.Control == ControlId.GrindDial) dialing = true;
                }

                if (dialing && !_pointer.Held) dialing = false;
                if (!dialing) continue;
                var turned = GrindMechanic.DialSetting(_settings,
                    GrindMechanic.PointerAngle(_view.DialPoint(_pointer.Viewport)), setting);
                if (turned == setting) continue;
                setting = turned;
                _place().GrinderSetting = setting;
                _view.ShowSetting(setting);
            }

            // Phase 2: the dose grows while the button is held; MaxDose stops it
            var dose = await Pour(0f, ct);
            _view.ShowResult(GrindMechanic.ResultText(_settings, target, setting, dose));

            // the step ends when the player takes the portafilter off the grinder; too little coffee: the button
            // again tops up the same basket (no new portion — the jar was spent at TakeCoffee)
            _view.ReleasePortafilter();
            while (_drag.Component.Grabbed == null || _drag.Component.Grabbed.Kind != DragItemKind.Portafilter)
            {
                var dt = await _clock.NextFrame(ct);
                _view.Tick(dt);
                var clicked = _pointer.Clicked;
                if (clicked == null || clicked.Kind != ClickTargetKind.Control || clicked.Control != ControlId.GrindButton
                    || !GrindMechanic.CanTopUp(_settings, dose)) continue;
                dose = await Pour(dose, ct);
                _view.ShowResult(GrindMechanic.ResultText(_settings, target, setting, dose));
            }

            var result = GrindMechanic.Evaluate(_settings, target, setting, dose); // the dose in the basket when taken

            _view.Close();
            return result;
        }

        /// <summary>The grinder runs while the button is held, adding to dose; MaxDose stops it. One sound when it stops.</summary>
        private async UniTask<float> Pour(float dose, CancellationToken ct)
        {
            while (_pointer.Held && dose < _settings.MaxDose)
            {
                var dt = await _clock.NextFrame(ct);
                _view.Tick(dt);
                dose += _settings.DoseRate * dt;
                _view.ShowDose(Mathf.Min(dose, _settings.MaxDose));
            }

            _sounds.Play(CounterSound.GrindDone); // the button let go (or the dose full): the grinder stops once
            return Mathf.Min(dose, _settings.MaxDose);
        }
    }
}
