using System;
using System.Globalization;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using StationScripts.PortafilterScripts;
using UnityEngine;

namespace StationScripts.ExtractScripts
{
    /// <summary>Hold the mouse button and release on the green zone of the gauge.</summary>
    public class ExtractStation : IStation
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly ExtractSettings _settings;
        private readonly Func<IRandom> _random;
        private readonly IExtractView _view;
        private readonly IFocus _focus;

        public StationId Id => StationId.Extract;

        public ExtractStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, ExtractSettings settings,
            Func<IRandom> random, IExtractView view, IFocus focus)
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
            var windowShare = Mathf.Lerp(_settings.MinWindowShare, 1f, drink.Values[DrinkValues.GrindAccuracy] * drink.Values[DrinkValues.TampAccuracy]);
            _view.Open(_settings, windowShare);
            await _focus.Enter(Id, ct);
            var speed = Mathf.Lerp(_settings.FillSpeedMin, _settings.FillSpeedMax, _random().Value());


            // Phase 0: the portafilter is carried with the mouse to its slot
            _view.ShowHint("Вставьте рожок в группу");
            while (true)
            {
                await _clock.NextFrame(ct);
                if (!PortafilterMechanic.TryPlace(_drag, ControlId.ExtractGroup, out var pf)) continue;
                _view.PlacePortafilter(pf);
                break;
            }

            // Phase 1: the click that opened the gauge is still held
            while (_pointer.Held) await _clock.NextFrame(ct);
            // Phase 2: wait for the player to press the button again
            while (!_pointer.Held) await _clock.NextFrame(ct);
            // Phase 3: the gauge fills while held; reaching 1 stops it (burnt)
            var v = 0f;
            while (_pointer.Held && v < 1f)
            {
                v += speed * await _clock.NextFrame(ct);
                _view.ShowFill(Mathf.Min(v, 1f));
            }

            var result = ExtractMechanic.Evaluate(_settings, v, windowShare);
            _view.ShowResult(ResultText(result));

            // the result stays on the gauge for a while
            var shown = 0f;
            while (shown < _settings.ResultSeconds) shown += await _clock.NextFrame(ct);
            await _focus.Exit(ct);
            _view.Close();
            return result;
        }

        private static string ResultText(StationResult result)
        {
            var label = result.Lines[0].Label;
            label = label.Substring(label.IndexOf(": ", StringComparison.Ordinal) + 2);
            var text = char.ToUpperInvariant(label[0]) + label.Substring(1);
            var plus = result.Lines[0].Plus;
            if (plus > 0f) text += " +" + plus.ToString("0", CultureInfo.InvariantCulture);
            var multiplier = result.Lines[result.Lines.Count - 1].Multiplier;
            if (multiplier != 1f) text += " ×" + multiplier.ToString("0.##", CultureInfo.InvariantCulture);
            return text;
        }
    }
}
