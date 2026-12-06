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

        public StationId Id { get; }

        public StubStation(StationId id, FrameClock clock)
        {
            Id = id;
            _clock = clock;
        }

        public bool CanUse(DrinkInProgress drink) => drink.Recipe.Steps.Contains(Id) && !drink.Done.Contains(Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            await _clock.NextFrame(ct); // the place of the future mini-game
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"{Id} (stub)", 0f));
            return result;
        }
    }
}
