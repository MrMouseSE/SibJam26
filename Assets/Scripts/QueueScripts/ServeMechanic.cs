using HypeScripts;
using RunScripts;
using StationScripts;
using UnityEngine;

namespace QueueScripts
{
    /// <summary>Serving: quality against expectation, tip, hype multiplier, hype change.</summary>
    public class ServeMechanic
    {
        private readonly RunDescription _run;
        private readonly HypeMechanic _hype;

        public ServeMechanic(RunDescription run, HypeMechanic hype)
        {
            _run = run;
            _hype = hype;
        }

        /// <summary>Sum of Plus of the receipt lines.</summary>
        public static float Quality(DrinkInProgress drink)
        {
            var quality = 0f;
            foreach (var line in drink.Receipt.Lines) quality += line.Plus;
            return quality;
        }

        /// <summary>Tip and hype lines on the receipt, hype change. Returns true if the guest is satisfied.</summary>
        public bool Settle(Guest guest, DrinkInProgress drink, PlaceState place)
        {
            var quality = Quality(drink);
            var band = _hype.Band(place.Hype);
            var satisfied = drink.IsAsOrdered && quality >= guest.Expectation; // not what was ordered: never satisfied
            if (!drink.IsAsOrdered) drink.Receipt.Lines.Add(ReceiptLine.Add($"Заказывали: {drink.Order.Name}", 0f));
            if (satisfied)
            {
                var tip = Mathf.Round(quality * _run.Queue.TipShare);
                if (tip > 0) drink.Receipt.Lines.Add(ReceiptLine.Add("Чаевые", tip));
            }

            drink.Receipt.Lines.Add(ReceiptLine.Multiply($"Хайп: {band.Name}", band.PayMultiplier));
            _hype.OnServed(place, satisfied);
            return satisfied;
        }
    }
}
