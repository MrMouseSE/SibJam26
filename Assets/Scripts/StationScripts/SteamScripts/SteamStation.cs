using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using UnityEngine;

namespace StationScripts.SteamScripts
{
    /// <summary>Hold to steam; the mouse height sets the wand depth: near the surface adds foam, deep only heats.</summary>
    public class SteamStation : IStation
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;
        private readonly SteamSettings _baseSettings;
        private readonly Func<float> _ease;
        private SteamSettings _settings; // eased by the cafe's equipment for the current use
        private readonly Func<IRandom> _random;
        private readonly ISteamView _view;
        private readonly DragMechanic _drag;
        private readonly IFocus _focus;

        public StationId Id => StationId.Steam;

        public SteamStation(PointerComponent pointer, FrameClock clock, SteamSettings settings,
            Func<IRandom> random, ISteamView view, DragMechanic drag, IFocus focus, Func<float> ease)
        {
            _pointer = pointer;
            _clock = clock;
            _baseSettings = settings;
            _ease = ease;
            _random = random;
            _view = view;
            _drag = drag;
            _focus = focus;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            _settings = SteamMechanic.Eased(_baseSettings, _ease()); // the cafe's equipment makes the mini-game easier
            // one random draw, mirrored by the balance simulator
            var rate = Mathf.Lerp(_settings.HeatRateMin, _settings.HeatRateMax, _random().Value());
            var pitcher = _drag.Component.Claimed; // the pitcher dropped on the station, claimed by ClickCounterInput a moment ago
            _view.Open(_settings);
            _view.PlacePitcher(pitcher);
            await _focus.Enter(Id, ct);

            // Phase 1: the click that opened the station is still held
            while (_pointer.Held)
            {
                await _clock.NextFrame(ct);
                _view.ShowDepth(SteamMechanic.Depth(_settings, _pointer.Viewport.y));
            }

            // Phase 2: wait for the press
            while (!_pointer.Held)
            {
                await _clock.NextFrame(ct);
                _view.ShowDepth(SteamMechanic.Depth(_settings, _pointer.Viewport.y));
            }

            // Phase 3: steam while held; near the surface air makes foam
            var temp = _settings.StartTemp;
            var foam = 0f;
            while (_pointer.Held && temp < _settings.MaxTemp)
            {
                var dt = await _clock.NextFrame(ct);
                var depth = SteamMechanic.Depth(_settings, _pointer.Viewport.y);
                temp += rate * dt;
                if (depth < _settings.AirDepth) foam = Mathf.Min(1f, foam + _settings.AirRate * dt);
                _view.ShowSteam(Mathf.Min(temp, _settings.MaxTemp), foam, depth);
            }

            temp = Mathf.Min(temp, _settings.MaxTemp);
            var result = SteamMechanic.Evaluate(_settings, temp, foam);
            _view.ShowResult(SteamMechanic.ResultText(_settings, temp, foam), SteamMechanic.Texture(_settings, temp, foam));

            var shown = 0f;
            while (shown < _settings.ResultSeconds) shown += await _clock.NextFrame(ct);
            _drag.Release(pitcher); // the pitcher glides back to its rest spot
            await _focus.Exit(ct);
            _view.Close();
            return result;
        }
    }
}
