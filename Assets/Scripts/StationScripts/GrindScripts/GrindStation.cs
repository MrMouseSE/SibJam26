using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using UnityEngine;

namespace StationScripts.GrindScripts
{
    /// <summary>Turn the dial crank, then hold the grinder button to dose.</summary>
    public class GrindStation : IStation
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;
        private readonly GrindSettings _settings;
        private readonly Func<PlaceState> _place;
        private readonly IGrindView _view;
        private readonly IFocus _focus;

        public StationId Id => StationId.Grind;

        public GrindStation(PointerComponent pointer, FrameClock clock, GrindSettings settings,
            Func<PlaceState> place, IGrindView view, IFocus focus)
        {
            _pointer = pointer;
            _clock = clock;
            _settings = settings;
            _place = place;
            _view = view;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var setting = _place().GrinderSetting;
            var target = drink.Values[DrinkValues.GrindTarget];
            _view.Open(_settings, setting, target);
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
            var dose = 0f;
            while (_pointer.Held && dose < _settings.MaxDose)
            {
                var dt = await _clock.NextFrame(ct);
                _view.Tick(dt);
                dose += _settings.DoseRate * dt;
                _view.ShowDose(Mathf.Min(dose, _settings.MaxDose));
            }

            dose = Mathf.Min(dose, _settings.MaxDose);
            var result = GrindMechanic.Evaluate(_settings, target, setting, dose);
            _view.ShowResult(GrindMechanic.ResultText(_settings, target, setting, dose));

            var shown = 0f;
            while (shown < _settings.ResultSeconds)
            {
                var dt = await _clock.NextFrame(ct);
                _view.Tick(dt);
                shown += dt;
            }
            await _focus.Exit(ct);
            _view.Close();
            return result;
        }
    }
}
