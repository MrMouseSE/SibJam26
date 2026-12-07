using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;

namespace StationScripts.WaterScripts
{
    /// <summary>
    /// The carafe on the counter: one click pours water instead of the order (1 tick). The way out when the
    /// ingredients ran out: the game never waits for a drink that cannot be made.
    /// </summary>
    public class WaterStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly DrinkRecipe _water;

        public StationId Id => StationId.Water;

        public WaterStation(FrameClock clock, DrinkRecipe water)
        {
            _clock = clock;
            _water = water;
        }

        public bool CanUse(DrinkInProgress drink) => WaterMechanic.CanPour(drink);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            await _clock.NextFrame(ct); // the place of a future pour animation
            return WaterMechanic.Pour(_water);
        }
    }
}
