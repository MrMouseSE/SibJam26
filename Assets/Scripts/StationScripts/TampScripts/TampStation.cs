using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using StationScripts.PortafilterScripts;
using UnityEngine;

namespace StationScripts.TampScripts
{
    /// <summary>Press the button when the bubble is centered, hold to the green zone of pressure.</summary>
    public class TampStation : IStation
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly TampSettings _baseSettings;
        private readonly Func<float> _ease;
        private TampSettings _settings; // eased by the cafe's equipment for the current use
        private readonly Func<IRandom> _random;
        private readonly ITampView _view;
        private readonly IFocus _focus;

        public StationId Id => StationId.Tamp;

        public TampStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, TampSettings settings,
            Func<IRandom> random, ITampView view, IFocus focus, Func<float> ease)
        {
            _pointer = pointer;
            _drag = drag;
            _clock = clock;
            _baseSettings = settings;
            _ease = ease;
            _random = random;
            _view = view;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            _settings = TampMechanic.Eased(_baseSettings, _ease()); // the cafe's equipment makes the mini-game easier
            // the order of the random draws is mirrored by the balance simulator
            var phase = _random().Value();
            var rate = Mathf.Lerp(_settings.PressureRateMin, _settings.PressureRateMax, _random().Value());
            var portafilter = _drag.Component.Claimed; // claimed by ClickCounterInput a moment ago
            _view.Open(_settings);
            _view.PlacePortafilter(portafilter);
            await _focus.Enter(Id, ct);

            // Phase 0: the tamper is carried with the mouse onto the portafilter
            _view.ShowHint("Возьмите темпер и поставьте на рожок");
            DragItem tamper;
            while (true)
            {
                await _clock.NextFrame(ct);
                if (PortafilterMechanic.TryPlace(_drag, DragItemKind.Tamper, ControlId.TampBasket, out tamper)) break;
            }

            _view.PlaceTamper(tamper);

            // Phase 1: the click that opened the station is still held
            while (_pointer.Held) await _clock.NextFrame(ct);
            // Phase 2: the bubble swings until the player presses; that moment locks the tilt
            var t = 0f;
            var tilt = TampMechanic.Tilt(_settings, phase, 0f);
            _view.ShowTilt(tilt);
            while (!_pointer.Held)
            {
                t += await _clock.NextFrame(ct);
                tilt = TampMechanic.Tilt(_settings, phase, t);
                _view.ShowTilt(tilt);
            }

            // Phase 3: pressure grows while held; reaching 1 stops it
            var p = 0f;
            while (_pointer.Held && p < 1f)
            {
                p += rate * await _clock.NextFrame(ct);
                _view.ShowPressure(Mathf.Min(p, 1f), tilt);
            }

            p = Mathf.Min(p, 1f);
            var result = TampMechanic.Evaluate(_settings, p, tilt);
            _view.ShowResult(TampMechanic.ResultText(_settings, p, tilt), TampMechanic.IsChannel(_settings, tilt));

            // the tamper goes back to its stand; the step ends when the player takes the portafilter
            _drag.Release(tamper);
            _view.ReleasePortafilter();
            while (_drag.Component.Grabbed == null || _drag.Component.Grabbed.Kind != DragItemKind.Portafilter)
                await _clock.NextFrame(ct);

            _view.Close();
            return result;
        }
    }
}
