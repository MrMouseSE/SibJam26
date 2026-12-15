using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;

namespace StationScripts.HotWaterScripts
{
    /// <summary>The cup with the shot dropped on the carafe: hot water tops it up (the americano), the cup goes back.</summary>
    public class AddHotWaterStation : IStation
    {
        private const float PourSeconds = 0.5f;

        private readonly FrameClock _clock;
        private readonly DragMechanic _drag;
        private readonly ICounterSounds _sounds;

        public StationId Id => StationId.AddHotWater;

        public AddHotWaterStation(FrameClock clock, DragMechanic drag, ICounterSounds sounds)
        {
            _clock = clock;
            _drag = drag;
            _sounds = sounds;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            var cup = _drag.Component.Claimed; // claimed by ClickCounterInput a moment ago
            _sounds.Play(CounterSound.WaterPour);
            var poured = 0f;
            while (poured < PourSeconds) poured += await _clock.NextFrame(ct);
            DragMechanic.SetSprite(cup, drink.Recipe.Cup); // the finished americano
            _drag.Release(cup);                            // back to the drip tray
            return AddHotWaterMechanic.Pour();
        }
    }
}
