using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;

namespace StationScripts.ServeScripts
{
    /// <summary>
    /// Dev / CLI auto-play only: serves without drag and drop (the stub quality) and adds the additive the guest asked for
    /// while there is some, spending the stock like the real station.
    /// </summary>
    public class AutoServeStation : IStation
    {
        private readonly FrameClock _clock;
        private readonly AdditiveSettings _additives;
        private readonly Func<PlaceState> _place;
        private readonly float _quality;

        public StationId Id => StationId.Serve;

        public AutoServeStation(FrameClock clock, AdditiveSettings additives, Func<PlaceState> place, float quality)
        {
            _clock = clock;
            _additives = additives;
            _place = place;
            _quality = quality;
        }

        public bool CanUse(DrinkInProgress drink) => StationRules.CanDo(drink, Id);

        public async UniTask<StationResult> Use(DrinkInProgress drink, CancellationToken ct)
        {
            await _clock.NextFrame(ct);
            var added = BotAdditive(_place().Stock, drink);
            if (added != AdditiveMechanic.None) PantryMechanic.Consume(_place().Stock, DragItemKind.Additive, added);
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"{StationTitles.Title(Id)} (заглушка)", _quality));
            AdditiveMechanic.AddTo(result, _additives, drink, added);
            return result;
        }

        /// <summary>The bot (auto-play, Balance Simulator) adds what the guest asked for if there is some left.</summary>
        public static int BotAdditive(PantryStock stock, DrinkInProgress drink) =>
            drink.IsAsOrdered && drink.OrderedAdditive != AdditiveMechanic.None && stock.Additives[drink.OrderedAdditive] > 0
                ? drink.OrderedAdditive
                : AdditiveMechanic.None;
    }
}
