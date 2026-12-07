using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using StationScripts.PantryScripts;

namespace StationScripts
{
    /// <summary>
    /// Stand-in player until the counter has real input: does the recipe steps in order;
    /// when an ingredient of the order has run out, pours water instead.
    /// </summary>
    public class AutoCounterInput : ICounterInput
    {
        private readonly IReadOnlyDictionary<StationId, IStation> _stations;
        private readonly Func<PantryStock> _stock;

        public AutoCounterInput(IReadOnlyDictionary<StationId, IStation> stations, Func<PantryStock> stock)
        {
            _stations = stations;
            _stock = stock;
        }

        public UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct)
        {
            if (!PantryMechanic.CanFinish(_stock(), drink)) return UniTask.FromResult(_stations[StationId.Water]);

            foreach (var step in drink.Recipe.Steps)
            {
                if (!drink.Done.Contains(step)) return UniTask.FromResult(_stations[step]);
            }

            throw new InvalidOperationException("All recipe steps are done");
        }
    }
}
