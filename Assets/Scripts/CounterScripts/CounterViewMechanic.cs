using System.Collections.Generic;
using System.Linq;
using System.Text;
using EquipmentScripts;
using HypeScripts;
using QueueScripts;
using RegularsScripts;
using RunScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;
using UnityEngine;

namespace CounterScripts
{
    /// <summary>
    /// Interim counter view with placeholder art (Docs/MissingAssets.md): background of the cafe, the line,
    /// the guest at the counter, station highlight, order ticket, receipt and HUD.
    /// </summary>
    public class CounterViewMechanic : ICounterFeedback
    {
        public CounterViewComponent Component;
        private readonly RunDescription _run;
        private readonly Dictionary<string, Sprite> _sprites = new();

        public CounterViewMechanic(CounterViewComponent component, RunDescription run)
        {
            Component = component;
            _run = run;
        }

        private CounterViewContainer View => Component.Container;

        public void SetContainer(CounterViewContainer c)
        {
            Component.Container = c;
            _sprites.Clear();
            foreach (var sprite in c.CustomerSprites) _sprites.Add(sprite.name, sprite);
            c.Customer.enabled = false;
            c.CustomerPrompt.SetActive(false);
            c.Ticket.text = string.Empty;
            c.Receipt.text = string.Empty;
            ShowQueue(new List<Guest>());
        }

        public void ShowPlace(int placeIndex)
        {
            View.Background.sprite = View.PlaceBackgrounds[placeIndex];
        }

        public void ShowHud(RunState run, PlaceState place, DayState day, HypeBand band)
        {
            View.Hud.text = $"Кофейня {run.Path.Count}/{MapScripts.MapMechanic.Steps(run.Map)} «{_run.Places[run.PlaceIndex].Name}»\n" +
                            $"День {place.Day + 1}/{_run.DaysPerWeek} · " + TicksLine(day) + "\n" +
                            $"Касса {place.Wallet}/{place.BuyoutPrice}\n" +
                            $"Хайп {place.Hype:0} · {band.Name} ×{band.PayMultiplier:0.##} · очередь {day.Queue.Count} · ушли {day.GuestsLeft}\n" +
                            $"Картотека {run.Cards.Count + run.BlankCards}/{run.RegularsCap}" + (run.BlankCards > 0 ? $" · бланков {run.BlankCards}" : "") +
                            (run.Cards.Count > 0 ? $" · приглашений {RegularsMechanic.InvitesLeft(_run, day)}" : "") +
                            (place.Equipment.Count > 0 ? "\n" + EquipmentMechanic.Describe(_run.Equipment, place) : "");
        }

        /// <summary>The ticks of the shift; after closing time the last order is still made (follow-up audit § 22).</summary>
        public string TicksLine(DayState day) =>
            day.TicksLeft > 0 ? $"ходы {day.TicksLeft}/{_run.TicksPerShift}" : "Закрыто · завершаем заказ";

        public void ShowQueue(IReadOnlyList<Guest> queue)
        {
            for (var i = 0; i < View.QueueSlots.Count; i++)
            {
                var slot = View.QueueSlots[i];
                var has = i < queue.Count;
                slot.Body.enabled = has;
                slot.GetComponent<BoxCollider>().enabled = has;
                slot.Label.transform.parent.gameObject.SetActive(has);
                if (!has) continue;
                var g = queue[i];
                slot.Body.sprite = _sprites[g.Sprite];
                slot.Label.text = GuestInfo.Of(g).Label(_run.Additives, _run.Pantry); // the same info the bots choose by
            }
        }

        private const string ChooseGuestText = "Выберите гостя в очереди";
        private static readonly Color Target = new(1f, 0.93f, 0.55f, 1f);
        private static readonly Color Dim = new(1f, 1f, 1f, 0.35f);
        private static readonly Color DoneGrey = new(0.55f, 0.55f, 0.55f, 1f);

        public void ShowChooseGuest()
        {
            Prompt(ChooseGuestText);
            View.CustomerPrompt.SetActive(true);
            View.Customer.enabled = false;
            View.Ticket.text = string.Empty;
            foreach (var station in View.Stations) station.Body.color = new Color(1f, 1f, 1f, 0.35f);
        }

        public void ShowGuestAtCounter(Guest guest)
        {
            View.Customer.sprite = _sprites[guest.Sprite];
            View.Customer.enabled = true;
            View.CustomerPrompt.SetActive(false);
        }

        /// <summary>The ticket of the drink; what the stock has run out of is named, the station that needs it stays dim.</summary>
        public void ShowDrink(DrinkInProgress drink, Guest guest, PantryStock stock)
        {
            View.Receipt.text = string.Empty;
            var ticket = new StringBuilder(drink.IsAsOrdered
                ? AdditiveMechanic.OrderName(_run.Additives, drink.Recipe, drink.OrderedAdditive)
                : $"{drink.Recipe.Name} вместо «{AdditiveMechanic.OrderName(_run.Additives, drink.Order, drink.OrderedAdditive)}»");
            if (guest.Lesson != null) ticket.Insert(0, TutorialScripts.TutorialMechanic.Hint(guest.Lesson, drink, _run.Pantry) + "\n\n"); // the tutorial
            if (PantryMechanic.MilkTicket(_run.Pantry, drink, stock) is { } milk) ticket.Append('\n').Append(milk); // the carton asked for
            foreach (var step in drink.Recipe.Steps)
            {
                ticket.Append('\n').Append(drink.Done.Contains(step) ? "✓ " : "• ").Append(StationTitles.Title(step));
            }

            var missing = PantryMechanic.Missing(stock, drink, _run.AddToCup);
            if (missing.Count > 0)
                ticket.Append("\n\nЗакончилось: ").Append(string.Join(", ", missing)).Append(" — налейте воду или откажите");

            if (drink.HasDefect) // seen before the serve: a defect never satisfies the guest
                ticket.Append("\n\nБрак: ").Append(string.Join(", ", drink.Defects.Select(DrinkDefects.Text)))
                    .Append(" — выбросьте и переделайте");

            // the forecast: with the regular's plus and the milk penalty already known (follow-up audit § 24)
            ticket.Append("\n\n").Append($"Качество {ServeMechanic.Forecast(_run, guest, drink):0} / ожидание {guest.Expectation:0}");
            if (guest.Card != null) ticket.Append("\n★ ").Append(RegularsMechanic.Describe(guest.Card));
            View.Ticket.text = ticket.ToString();
        }

        /// <summary>
        /// The stations that accept what is in hand are lit (warm while carrying), done steps grey, the rest dim; a milk
        /// carton lights the pitcher too. The input computes the set with the rule of the drop (CarryRules.Check).
        /// </summary>
        public void ShowTargets(DrinkInProgress drink, IReadOnlyCollection<StationId> accepted, PointerScripts.DragItemKind? carried)
        {
            foreach (var station in View.Stations)
            {
                var id = station.Station;
                var step = id == StationId.LatteArt ? CarryRules.LatteSpotStep(drink) : id; // the latte art spot is also the pour and the add-to-cup spot
                if (accepted.Contains(id)) station.Body.color = carried != null ? Target : Color.white;
                else if (drink.Done.Contains(step)) station.Body.color = DoneGrey;
                else station.Body.color = Dim;
            }

            View.Pitcher.color = carried == PointerScripts.DragItemKind.MilkCarton && accepted.Contains(StationId.Steam) ? Target : Color.white;

            // the carafe does two things: say which before the gesture (audit 2026-12-15, plan task 14)
            var topUp = carried == PointerScripts.DragItemKind.Cup && accepted.Contains(StationId.Water);
            if (topUp) Prompt(TopUpHint);
            if (topUp || _topUpHint) View.CustomerPrompt.SetActive(topUp);
            _topUpHint = topUp;
        }

        public const string TopUpHint = "Чашку на графин — долить горячую воду к шоту.\nКлик по графину — вода вместо заказа.";
        private bool _topUpHint;

        /// <summary>Why the last action did nothing, over the counter; null hides it.</summary>
        public void ShowRefusal(string reason)
        {
            if (reason == null)
            {
                View.CustomerPrompt.SetActive(false);
                return;
            }

            Prompt(reason);
            View.CustomerPrompt.SetActive(true);
        }

        private void Prompt(string text) => View.CustomerPrompt.GetComponentInChildren<TMPro.TMP_Text>(true).text = text;

        /// <summary>The refused guest leaves: what they wanted, no money.</summary>
        public void ShowRefused(DrinkInProgress drink)
        {
            View.Ticket.text = string.Empty;
            View.Receipt.text = $"Отказ\n«{AdditiveMechanic.OrderName(_run.Additives, drink.Order, drink.OrderedAdditive)}»\n" +
                                "Гость ушёл без напитка\nХайп падает";
            View.Customer.enabled = false;
        }

        public void ShowReceipt(Receipt receipt, bool satisfied)
        {
            View.Ticket.text = string.Empty;
            var text = new StringBuilder($"Чек\nБаза {receipt.Base:0}");
            foreach (var line in receipt.Lines)
            {
                text.Append('\n');
                if (line.Plus != 0f) text.Append($"{line.Label} {line.Plus:+0;-0}");
                else if (line.Multiplier != 1f) text.Append($"{line.Label} ×{line.Multiplier:0.##}");
                else text.Append(line.Label);
            }

            text.Append($"\nИтого {receipt.Total:0}");
            text.Append(satisfied ? "\nГость доволен" : "\nГость разочарован");
            View.Receipt.text = text.ToString();
            View.Customer.enabled = false;
        }
    }
}
