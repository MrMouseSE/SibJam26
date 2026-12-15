using System.Collections.Generic;
using System.Linq;
using HypeScripts;
using RegularsScripts;
using RunScripts;
using StationScripts;
using StationScripts.PantryScripts;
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

        /// <summary>
        /// The lines the serve adds before the guest judges, already known while the drink is made: a regular's perk plus
        /// and the milk asked for (right, or the penalty once the carton is poured). Settle adds exactly these.
        /// </summary>
        public static List<ReceiptLine> KnownLines(RunDescription run, Guest guest, DrinkInProgress drink)
        {
            var lines = new List<ReceiptLine>();
            var perk = guest.Card != null ? RegularsMechanic.Perk(run, guest.Card) : null;
            if (perk != null && perk.Plus != 0f) lines.Add(ReceiptLine.Add($"{guest.Card.Name}: {perk.Text}", perk.Plus));
            if (PantryMechanic.MilkLine(run.Pantry, drink) is { } milk) lines.Add(milk); // the asked milk, or why not
            return lines;
        }

        /// <summary>
        /// The quality the guest will judge, spending nothing and leaving the receipt alone (follow-up audit 2026-12-15
        /// § 24): the receipt so far, the known lines, and the lines of a serve being planned (the saucer, the additive, a
        /// compliment). The ticket shows it, the bot decides with it; Settle judges the same number.
        /// </summary>
        public static float Forecast(RunDescription run, Guest guest, DrinkInProgress drink, IEnumerable<ReceiptLine> planned = null) =>
            Quality(drink) + KnownLines(run, guest, drink).Sum(l => l.Plus) + (planned?.Sum(l => l.Plus) ?? 0f);

        /// <summary>
        /// Perk, tip and hype lines on the receipt, hype change. Returns true if the guest is satisfied.
        /// A regular's perk plus counts to the quality; its multiplier and hype apply when satisfied.
        /// </summary>
        public bool Settle(Guest guest, DrinkInProgress drink, PlaceState place)
        {
            var perk = guest.Card != null ? RegularsMechanic.Perk(_run, guest.Card) : null;
            drink.Receipt.Lines.AddRange(KnownLines(_run, guest, drink)); // once: the forecast only reads them
            var quality = Quality(drink);
            var band = _hype.Band(place.Hype);
            // not what was ordered, or a defect left in the cup: never satisfied (no tip, stamp, card or hype gain)
            var satisfied = drink.IsAsOrdered && !drink.HasDefect && quality >= guest.Expectation;
            if (!drink.IsAsOrdered) drink.Receipt.Lines.Add(ReceiptLine.Add($"Заказывали: {drink.Order.Name}", 0f));
            foreach (var defect in drink.Defects) drink.Receipt.Lines.Add(ReceiptLine.Add($"Брак: {DrinkDefects.Text(defect)}", 0f));
            if (satisfied)
            {
                var tip = Mathf.Round(quality * _run.Queue.TipShare);
                if (tip > 0) drink.Receipt.Lines.Add(ReceiptLine.Add("Чаевые", tip));
            }

            if (satisfied && perk != null && perk.PayMultiplier != 1f)
                drink.Receipt.Lines.Add(ReceiptLine.Multiply($"Постоянный гость {guest.Card.Name}", perk.PayMultiplier));
            drink.Receipt.Lines.Add(ReceiptLine.Multiply($"Хайп: {band.Name}", band.PayMultiplier));
            _hype.OnServed(place, satisfied);
            if (satisfied && perk != null && perk.Hype != 0f) _hype.Add(place, perk.Hype);
            return satisfied;
        }

        /// <summary>The guest was refused at the counter: no money, the hype drops (HypeSettings.Refused).</summary>
        public void Refuse(PlaceState place)
        {
            _hype.OnRefused(place);
        }
    }
}
