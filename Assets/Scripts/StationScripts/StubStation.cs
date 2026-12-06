using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;

namespace StationScripts
{
    /// <summary>
    /// Placeholder: passes without a mini-game and gives a neutral result,
    /// so the whole game runs end to end.
    /// </summary>
    public class StubStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly float _quality;

        public StationId Id { get; }

        public StubStation(StationId id, FrameClock clock, float quality)
        {
            Id = id;
            _clock = clock;
            _quality = quality;
        }

        /// <summary>A step of this recipe not done yet; other steps go in any order, serving goes last.</summary>
        public bool CanUse(DrinkInProgress drink) =>
            drink.Recipe.Steps.Contains(Id) && !drink.Done.Contains(Id) &&
            (Id != StationId.Serve || drink.IsReadyToServe);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            await _clock.NextFrame(ct); // the place of the future mini-game
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"{StationTitles.Title(Id)} (заглушка)", _quality));
            return result;
        }
    }
}
