using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using StationScripts.PortafilterScripts;
using StationScripts.PourMilkScripts;
using UnityEngine;

namespace StationScripts.LatteArtScripts
{
    /// <summary>Pick a pattern, then hold and trace its dots with the mouse while the milk pours.</summary>
    public class LatteArtStation : IStation
    {
        private const float CupReach = 1.1f;

        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly LatteArtSettings _settings;
        private readonly PourMilkSettings _pour;
        private readonly ILatteArtView _view;
        private readonly IFocus _focus;

        public StationId Id => StationId.LatteArt;

        public LatteArtStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, LatteArtSettings settings,
            PourMilkSettings pour, ILatteArtView view, IFocus focus)
        {
            _pointer = pointer;
            _drag = drag;
            _clock = clock;
            _settings = settings;
            _pour = pour;
            _view = view;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var cup = _drag.Component.Claimed; // the cup dropped on the station, claimed by ClickCounterInput a moment ago
            _view.Open(_settings);
            _view.PlaceCup(cup);
            await _focus.Enter(Id, ct);

            // Phase 0: the pitcher is carried with the mouse over the cup
            _view.ShowHint("Принесите питчер с молоком");
            DragItem pitcher;
            while (true)
            {
                await _clock.NextFrame(ct);
                if (PortafilterMechanic.TryPlace(_drag, DragItemKind.Pitcher, ControlId.LattePitcher, out pitcher)) break;
            }

            _view.PlacePitcher(pitcher);
            _view.ShowPatternChoice();

            // Phase 1: pick the pattern
            LattePattern pattern = default;
            var plain = false;
            while (true)
            {
                await _clock.NextFrame(ct);
                var clicked = _pointer.Clicked;
                if (clicked == null || clicked.Kind != ClickTargetKind.Control) continue;
                if (clicked.Control == ControlId.LatteHeart) pattern = LattePattern.Heart;
                else if (clicked.Control == ControlId.LatteTulip) pattern = LattePattern.Tulip;
                else if (clicked.Control == ControlId.LatteRosetta) pattern = LattePattern.Rosetta;
                else if (clicked.Control == ControlId.LattePlain) plain = true;
                else continue;
                break;
            }

            if (plain)
            {
                // "Без узора": the plain pour of the PourMilk mini-game with the latte band
                var target = drink.Recipe.PourTarget;
                _view.OpenPour(target);
                var fill = await PourMilkStation.Pour(_pointer, _clock, _pour, _view, ct);
                var plainResult = PourMilkMechanic.Evaluate(_pour, fill, target, drink.Values[DrinkValues.MilkTexture]);
                _view.ShowPourResult(PourMilkMechanic.ResultText(_pour, fill, target));
                _view.FinishCup(drink.Recipe.Cup);
                await Finish(pitcher, ct);
                return plainResult;
            }

            var dots = LatteArtMechanic.Dots(_settings, pattern);
            _view.ShowPattern(dots);

            // Phase 2: the click that picked the pattern is still held, wait for the release and the press
            while (_pointer.Held) await _clock.NextFrame(ct);
            while (!_pointer.Held) await _clock.NextFrame(ct);

            // Phase 3: pour while held; the pointer is traced over the cup
            var reached = new bool[dots.Count];
            var sum = 0f;
            var samples = 0;
            var t = 0f;
            while (_pointer.Held && t < _settings.PourSeconds)
            {
                t += await _clock.NextFrame(ct);
                var p = _view.CupPoint(_pointer.Viewport);
                if (p.magnitude > CupReach) continue;
                sum += LatteArtMechanic.DistanceToPath(pattern, p);
                samples++;
                for (var i = 0; i < dots.Count; i++)
                    if (Vector2.Distance(dots[i], p) <= _settings.HitRadius) reached[i] = true;
                _view.ShowPour(p, reached);
            }

            var hit = 0;
            foreach (var r in reached) if (r) hit++;
            var coverage = (float)hit / dots.Count;
            var meanDistance = samples == 0 ? _settings.Tolerance : sum / samples;
            var milk = drink.Values[DrinkValues.MilkTexture];

            var result = LatteArtMechanic.Evaluate(_settings, pattern, coverage, meanDistance, milk);
            var quality = LatteArtMechanic.Quality(_settings, coverage, meanDistance, milk);
            _view.ShowResult(LatteArtMechanic.ResultText(_settings, pattern, coverage, meanDistance, milk), pattern,
                LatteArtMechanic.Tier(_settings, quality));

            _view.FinishCup(drink.Recipe.Cup);

            await Finish(pitcher, ct);
            return result;
        }

        private async UniTask Finish(DragItem pitcher, CancellationToken ct)
        {
            var shown = 0f;
            while (shown < _settings.ResultSeconds) shown += await _clock.NextFrame(ct);
            pitcher.transform.rotation = Quaternion.identity; // stands upright again
            _drag.Release(pitcher); // the pitcher glides back to its rest spot
            _view.ReleaseCup();
            await _focus.Exit(ct);
            _view.Close();
        }
    }
}
