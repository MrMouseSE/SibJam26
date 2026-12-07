using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PortafilterScripts;
using UnityEngine;

namespace StationScripts.PourMilkScripts
{
    /// <summary>Bring the pitcher over the cup, hold to pour, release inside the green band.</summary>
    public class PourMilkStation : IStation
    {
        private readonly PointerComponent _pointer;
        private readonly DragMechanic _drag;
        private readonly FrameClock _clock;
        private readonly PourMilkSettings _settings;
        private readonly ILatteArtView _view;
        private readonly IFocus _focus;

        public StationId Id => StationId.PourMilk;

        public PourMilkStation(PointerComponent pointer, DragMechanic drag, FrameClock clock, PourMilkSettings settings,
            ILatteArtView view, IFocus focus)
        {
            _pointer = pointer;
            _drag = drag;
            _clock = clock;
            _settings = settings;
            _view = view;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var cup = _drag.Component.Claimed; // the cup dropped on the station, claimed by ClickCounterInput a moment ago
            var target = drink.Recipe.PourTarget;
            _view.OpenPour(target);
            _view.PlaceCup(cup);
            await _focus.Enter(Id, ct);

            _view.ShowHint("Принесите питчер с молоком");
            DragItem pitcher;
            while (true)
            {
                await _clock.NextFrame(ct);
                if (PortafilterMechanic.TryPlace(_drag, DragItemKind.Pitcher, ControlId.LattePitcher, out pitcher)) break;
            }

            _view.PlacePitcher(pitcher);

            // the drop may still be held: wait for the release, then for the press
            _view.ShowHint("Зажмите — молоко льётся. Отпустите в зелёной зоне");
            while (_pointer.Held) await _clock.NextFrame(ct);
            while (!_pointer.Held) await _clock.NextFrame(ct);

            var fill = 0f;
            while (_pointer.Held && fill < _settings.AutoStopFill)
            {
                fill += await _clock.NextFrame(ct) / _settings.FillSeconds;
                _view.ShowFill(fill);
            }

            var result = PourMilkMechanic.Evaluate(_settings, fill, target, drink.Values[DrinkValues.MilkTexture]);
            _view.ShowPourResult(PourMilkMechanic.ResultText(_settings, fill, target));
            _view.FinishCup(drink.Recipe.Cup);

            var shown = 0f;
            while (shown < _settings.ResultSeconds) shown += await _clock.NextFrame(ct);
            pitcher.transform.rotation = Quaternion.identity; // stands upright again
            _drag.Release(pitcher); // the pitcher glides back to its rest spot
            _view.ReleaseCup();
            await _focus.Exit(ct);
            _view.Close();
            return result;
        }
    }
}
