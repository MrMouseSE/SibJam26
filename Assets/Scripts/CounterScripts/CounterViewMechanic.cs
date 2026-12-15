using System.Collections.Generic;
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
    public class CounterViewMechanic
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
                            $"День {place.Day + 1}/{_run.DaysPerWeek} · ходы {Mathf.Max(day.TicksLeft, 0)}/{_run.TicksPerShift}\n" +
                            $"Касса {place.Wallet}/{place.BuyoutPrice}\n" +
                            $"Хайп {place.Hype:0} · {band.Name} ×{band.PayMultiplier:0.##} · очередь {day.Queue.Count} · ушли {day.GuestsLeft}\n" +
                            $"Картотека {run.Cards.Count + run.BlankCards}/{run.RegularsCap}" + (run.BlankCards > 0 ? $" · бланков {run.BlankCards}" : "") +
                            (run.Cards.Count > 0 ? $" · приглашений {RegularsMechanic.InvitesLeft(_run, day)}" : "") +
                            (place.Equipment.Count > 0 ? "\n" + EquipmentMechanic.Describe(_run.Equipment, place) : "");
        }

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
                slot.Label.text = (g.Card != null ? $"★ {g.Card.Name} · ур. {g.Card.Level}\n" : "") +
                                  $"терпение {g.Patience}\nждёт {g.Expectation:0}";
            }
        }

        public void ShowChooseGuest()
        {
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
            foreach (var step in drink.Recipe.Steps)
            {
                ticket.Append('\n').Append(drink.Done.Contains(step) ? "✓ " : "• ").Append(StationTitles.Title(step));
            }

            var missing = PantryMechanic.Missing(stock, drink, _run.AddToCup);
            if (missing.Count > 0)
                ticket.Append("\n\nЗакончилось: ").Append(string.Join(", ", missing)).Append(" — налейте воду или откажите");

            ticket.Append("\n\n").Append($"Качество {ServeMechanic.Quality(drink):0} / ожидание {guest.Expectation:0}");
            if (guest.Card != null) ticket.Append("\n★ ").Append(RegularsMechanic.Describe(guest.Card));
            View.Ticket.text = ticket.ToString();
            foreach (var station in View.Stations)
            {
                var id = station.Station;
                if (id == StationId.LatteArt) id = CarryRules.LatteSpotStep(drink); // the latte art spot is also the pour and the add-to-cup spot
                if (drink.Done.Contains(id)) station.Body.color = new Color(0.55f, 0.55f, 0.55f, 1f);
                else if (AlwaysAtHand(id) || (drink.Recipe.Steps.Contains(id)
                             && (id != StationId.AddToCup || PantryMechanic.HasCupIngredient(stock, drink))))
                    station.Body.color = Color.white;
                else station.Body.color = new Color(1f, 1f, 1f, 0.35f);
            }
        }

        /// <summary>Water, the bin and the refusal are usable during any drink.</summary>
        private static bool AlwaysAtHand(StationId id) => id is StationId.Water or StationId.Trash or StationId.Refuse;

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
