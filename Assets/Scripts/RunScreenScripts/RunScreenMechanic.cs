using System.Linq;
using MapScripts;
using RunScripts;
using ShopScripts;

namespace RunScreenScripts
{
    /// <summary>
    /// The screens between the weeks (Docs/GameDesign.md, «Забег»): the buyout and the move, the failed week and its
    /// replay, the won run. Pure texts from the run state; CoffeeGameFlow shows them and waits for the button.
    /// </summary>
    public static class RunScreenMechanic
    {
        /// <summary>
        /// After RunMechanic.EndDay returned true: place is the week just won (its Day counts the days played),
        /// run.BoughtOut counts it; the next cafe is picked on the city map after this screen (the last buyout shows
        /// Victory instead).
        /// </summary>
        public static RunScreen BoughtOut(RunDescription d, RunState run, PlaceState place, DayReport lastDay)
        {
            var name = d.Places[place.PlaceIndex].Name;
            var when = place.Day == 1 ? "в первый же день" : $"за {Days(place.Day)}";
            return new RunScreen(RunScreenKind.BoughtOut,
                $"Кофейня «{name}» выкуплена!",
                $"Кофейня {run.BoughtOut} из {MapMechanic.Steps(run.Map)} выкуплена {when}: касса {place.Wallet} при выкупе {place.BuyoutPrice}.\n" +
                LastDay(lastDay) +
                "Она продолжает работать без вас, оборудование остаётся в ней.\n" +
                "Дальше — выберите на карте города следующую кофейню: у каждой свой рецепт и своя цена выкупа, " +
                "оборудование и запасы — заново.\n" +
                $"Дней в забеге: {run.TotalDays}." + Regulars(run),
                "К карте");
        }

        /// <summary>After the last day of a week without the buyout, before RunMechanic.RollbackWeek.</summary>
        public static RunScreen Retry(RunDescription d, PlaceState place, DayReport lastDay)
        {
            var name = d.Places[place.PlaceIndex].Name;
            return new RunScreen(RunScreenKind.Retry,
                "Неделя не удалась",
                $"«{name}»: за {Days(d.DaysPerWeek)} в кассе {place.Wallet} из {place.BuyoutPrice}, " +
                $"не хватило {place.BuyoutPrice - place.Wallet}.\n" +
                LastDay(lastDay) +
                "Неделя начнётся заново: другие гости и магазин, касса, запасы и оборудование — как в её начале, " +
                "карты постоянных гостей вернутся к началу недели.",
                "Ещё раз");
        }

        /// <summary>After the last cafe is bought out.</summary>
        public static RunScreen Victory(RunDescription d, RunState run) =>
            new(RunScreenKind.Victory,
                $"Путь пройден: {Cafes(MapMechanic.Steps(run.Map))} Саввы выкуплены!",
                $"Забег за {Days(run.TotalDays)} (повторы недель не в счёт)." + Regulars(run) + "\n" +
                "Начать новый забег можно из меню.",
                "В меню");

        /// <summary>RunMechanic.LoadNote at the start of the run: the player learns the save was restored or replaced.</summary>
        public static RunScreen SaveNote(string note) => new(RunScreenKind.SaveNote, "Сохранение", note, "Продолжить");

        private static string LastDay(DayReport r) =>
            $"Последний день: выручка {r.Income}, обслужено {r.Served}, довольны {r.Satisfied}.\n";

        private static string Regulars(RunState run)
        {
            if (run.Cards.Count == 0) return "";
            var byLevel = run.Cards.GroupBy(c => c.Level).OrderBy(g => g.Key).Select(g => $"ур. {g.Key} — {g.Count()}");
            return $"\nПостоянных гостей: {run.Cards.Count} ({string.Join(", ", byLevel)}).";
        }

        /// <summary>"1 день", "3 дня", "5 дней", "21 день".</summary>
        public static string Days(int n) => Plural(n, "день", "дня", "дней");

        /// <summary>"1 кофейня", "2 кофейни", "11 кофеен".</summary>
        public static string Cafes(int n) => Plural(n, "кофейня", "кофейни", "кофеен");

        private static string Plural(int n, string one, string few, string many)
        {
            var mod100 = n % 100;
            var mod10 = n % 10;
            if (mod100 is >= 11 and <= 14) return $"{n} {many}";
            if (mod10 == 1) return $"{n} {one}";
            if (mod10 is >= 2 and <= 4) return $"{n} {few}";
            return $"{n} {many}";
        }
    }
}
