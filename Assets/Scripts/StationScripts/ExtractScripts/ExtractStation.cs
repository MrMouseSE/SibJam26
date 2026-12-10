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
        private readonly ExtractSettings _baseSettings;
        private readonly Func<float> _ease;
        private ExtractSettings _settings; // eased by the cafe's equipment for the current use
        private readonly Func<IRandom> _random;
        private readonly IExtractView _view;
        private readonly IFocus _focus;

        public StationId Id => StationId.Extract;

        public ExtractStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, ExtractSettings settings,
            Func<IRandom> random, IExtractView view, IFocus focus, Func<float> ease)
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
            _settings = ExtractMechanic.Eased(_baseSettings, _ease()); // the cafe's equipment makes the mini-game easier
            var windowShare = Mathf.Lerp(_settings.MinWindowShare, 1f, drink.Values[DrinkValues.GrindAccuracy] * drink.Values[DrinkValues.TampAccuracy]);
            var portafilter = _drag.Component.Claimed; // claimed by ClickCounterInput a moment ago
            _view.Open(_settings, windowShare);
            _view.PlacePortafilter(portafilter);
            await _focus.Enter(Id, ct);
            var speed = Mathf.Lerp(_settings.FillSpeedMin, _settings.FillSpeedMax, _random().Value());

            // Phase 0: the player carries the cup from the warmer to the drip tray
            _view.ShowHint("Поставьте чашку под группу");
            DragItem cup;
            while (!PortafilterMechanic.TryPlace(_drag, DragItemKind.Cup, ControlId.ExtractCup, out cup))
                await _clock.NextFrame(ct);
            _view.PlaceCup(cup);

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
            _view.FillCup(drink.Recipe.CupEspresso);

            // the result stays on the gauge for a while
            var shown = 0f;
            while (shown < _settings.ResultSeconds) shown += await _clock.NextFrame(ct);
            _view.EmptyPortafilter();
            _drag.Release(portafilter);
            _view.ReleaseCup();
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
