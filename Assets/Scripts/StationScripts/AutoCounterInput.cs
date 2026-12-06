using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace StationScripts
{
    /// <summary>Stand-in player until the counter has real input: does the recipe steps in order.</summary>
    public class AutoCounterInput : ICounterInput
    {
        private readonly IReadOnlyDictionary<StationId, IStation> _stations;

        public AutoCounterInput(IReadOnlyDictionary<StationId, IStation> stations)
        {
            _stations = stations;
        }

        public UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct)
        {
            foreach (var step in drink.Recipe.Steps)
            {
                if (!drink.Done.Contains(step)) return UniTask.FromResult(_stations[step]);
            }

            throw new System.InvalidOperationException("All recipe steps are done");
        }
    }
}
