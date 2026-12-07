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
        private readonly TampSettings _settings;
        private readonly Func<IRandom> _random;
        private readonly ITampView _view;
        private readonly IFocus _focus;

        public StationId Id => StationId.Tamp;

        public TampStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, TampSettings settings,
            Func<IRandom> random, ITampView view, IFocus focus)
        {
            _pointer = pointer;
            _drag = drag;
            _clock = clock;
            _settings = settings;
            _random = random;
            _view = view;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            // the order of the random draws is mirrored by the balance simulator
            var phase = _random().Value();
            var rate = Mathf.Lerp(_settings.PressureRateMin, _settings.PressureRateMax, _random().Value());
            _view.Open(_settings);
            await _focus.Enter(Id, ct);

            // Phase 0: the portafilter is carried with the mouse to its slot
            _view.ShowHint("Перенесите рожок на коврик");
            while (true)
            {
                await _clock.NextFrame(ct);
                if (!PortafilterMechanic.TryPlace(_drag, ControlId.TampMat, out var pf)) continue;
                _view.PlacePortafilter(pf);
                break;
            }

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

            var shown = 0f;
            while (shown < _settings.ResultSeconds) shown += await _clock.NextFrame(ct);
            await _focus.Exit(ct);
            _view.Close();
            return result;
        }
    }
}
