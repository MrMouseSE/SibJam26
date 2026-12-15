using System;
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
        private readonly ICounterSounds _sounds;

        public StationId Id => StationId.Extract;

        public ExtractStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, ExtractSettings settings,
            Func<IRandom> random, IExtractView view, IFocus focus, Func<float> ease, ICounterSounds sounds)
        {
            _sounds = sounds;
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
            // the drink's shot (ristretto short, lungo long), then the cafe's equipment makes the mini-game easier
            _settings = ExtractMechanic.Eased(ExtractMechanic.ForRecipe(_baseSettings, drink.Recipe), _ease());
            var windowShare = ExtractMechanic.WindowShare(_settings, drink.Values[DrinkValues.GrindAccuracy],
                drink.Values[DrinkValues.TampAccuracy], drink.Values[DrinkValues.DoseAccuracy]);
            var portafilter = _drag.Component.Claimed; // claimed by ClickCounterInput a moment ago
            _view.Open(_settings, ExtractMechanic.Zones(_settings, windowShare)); // the same bounds Evaluate judges by
            _view.PlacePortafilter(portafilter);
            _sounds.Play(CounterSound.PortafilterLock); // the drop was accepted: the portafilter locks in once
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

            var result = ExtractMechanic.Shot(_settings, v, windowShare, drink.Values[DrinkValues.Dose]);
            _view.ShowResult(ExtractMechanic.ResultText(result));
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
    }
}
