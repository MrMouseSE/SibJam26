using System.Text;
using RunScripts;
using StationScripts;
using UnityEngine;

namespace CounterScripts
{
    /// <summary>
    /// Interim counter view with placeholder art (Docs/MissingAssets.md): background of the cafe, the guest,
    /// station highlight, order ticket, receipt and HUD.
    /// </summary>
    public class CounterViewMechanic
    {
        public CounterViewComponent Component;
        private readonly RunDescription _run;

        public CounterViewMechanic(CounterViewComponent component, RunDescription run)
        {
            Component = component;
            _run = run;
        }

        private CounterViewContainer View => Component.Container;

        public void SetContainer(CounterViewContainer c)
        {
            Component.Container = c;
            c.Customer.enabled = false;
            c.CustomerPrompt.SetActive(false);
            c.Ticket.text = string.Empty;
            c.Receipt.text = string.Empty;
        }

        public void ShowPlace(int placeIndex)
        {
            View.Background.sprite = View.PlaceBackgrounds[placeIndex];
        }

        public void ShowHud(RunState run, PlaceState place, DayState day)
        {
            View.Hud.text = $"Кофейня {run.PlaceIndex + 1}/{_run.Places.Count} «{_run.Places[run.PlaceIndex].Name}»\n" +
                            $"День {place.Day + 1}/{_run.DaysPerWeek} · ходы {Mathf.Max(day.TicksLeft, 0)}/{_run.TicksPerShift}\n" +
                            $"Касса {place.Wallet}/{place.BuyoutPrice}";
        }

        public void ShowWaitingCustomer()
        {
            // cosmetic choice, does not use the game's random
            View.Customer.sprite = View.CustomerSprites[Component.CustomersShown % View.CustomerSprites.Count];
            Component.CustomersShown++;
            View.Customer.enabled = true;
            View.CustomerPrompt.SetActive(true);
            View.Ticket.text = string.Empty;
            foreach (var station in View.Stations) station.Body.color = new Color(1f, 1f, 1f, 0.35f);
        }

        public void ShowDrink(DrinkInProgress drink)
        {
            View.CustomerPrompt.SetActive(false);
            var ticket = new StringBuilder(drink.Recipe.Name);
            foreach (var step in drink.Recipe.Steps)
            {
                ticket.Append('\n').Append(drink.Done.Contains(step) ? "✓ " : "• ").Append(StationTitles.Title(step));
            }

            View.Ticket.text = ticket.ToString();
            foreach (var station in View.Stations)
            {
                var id = station.Station;
                if (drink.Done.Contains(id)) station.Body.color = new Color(0.55f, 0.55f, 0.55f, 1f);
                else if (drink.Recipe.Steps.Contains(id)) station.Body.color = Color.white;
                else station.Body.color = new Color(1f, 1f, 1f, 0.35f);
            }
        }

        public void ShowReceipt(Receipt receipt)
        {
            var text = new StringBuilder($"Чек\nБаза {receipt.Base:0}");
            foreach (var line in receipt.Lines)
            {
                text.Append('\n');
                if (line.Plus != 0f) text.Append($"{line.Label} +{line.Plus:0}");
                else if (line.Multiplier != 1f) text.Append($"{line.Label} ×{line.Multiplier:0.##}");
                else text.Append(line.Label);
            }

            text.Append($"\nИтого {receipt.Total:0}");
            View.Receipt.text = text.ToString();
            View.Customer.enabled = false;
        }
    }
}
