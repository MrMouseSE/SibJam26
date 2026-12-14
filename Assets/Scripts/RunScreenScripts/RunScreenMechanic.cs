using System.Linq;
using DifficultyScripts;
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
        /// run.PlaceIndex already points at the next cafe, which exists (the last buyout shows Victory instead).
        /// </summary>
        public static RunScreen BoughtOut(RunDescription d, RunState run, PlaceState place, DayReport lastDay)
        {
            var name = d.Places[place.PlaceIndex].Name;
            var next = d.Places[run.PlaceIndex];
            var when = place.Day == 1 ? "в первый же день" : $"за {Days(place.Day)}";
            return new RunScreen(RunScreenKind.BoughtOut,
                $"Кофейня «{name}» выкуплена!",
                $"Кофейня {place.PlaceIndex + 1} из {d.Places.Count} выкуплена {when}: касса {place.Wallet} при выкупе {place.BuyoutPrice}.\n" +
                LastDay(lastDay) +
                "Она продолжает работать без вас, оборудование остаётся в ней.\n" +
                $"Дальше — кофейня {run.PlaceIndex + 1} из {d.Places.Count}, «{next.Name}»: выкуп {DifficultyMechanic.For(d, run.PlaceIndex).BuyoutPrice}, " +
                "своё оборудование и запасы заново.\n" +
                NewRecipe(d, run) +
                $"Дней в забеге: {run.TotalDays}." + Regulars(run),
                "Переехать");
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
                $"Все {d.Places.Count} кофеен Саввы выкуплены!",
                $"Забег за {Days(run.TotalDays)} (повторы недель не в счёт)." + Regulars(run) + "\n" +
                "Начать новый забег можно из меню.",
                "В меню");

        /// <summary>The next cafe's signature recipe, opened when the week there starts (RecipeMechanic.Open).</summary>
        private static string NewRecipe(RunDescription d, RunState run)
        {
            var recipe = RecipeScripts.RecipeMechanic.New(d, run, run.PlaceIndex);
            return recipe < 0 ? "" : $"Там вас ждёт новый рецепт — «{d.Menu[recipe].Name}»: его закажут уже в эту неделю.\n";
        }

        private static string LastDay(DayReport r) =>
            $"Последний день: выручка {r.Income}, обслужено {r.Served}, довольны {r.Satisfied}.\n";

        private static string Regulars(RunState run)
        {
            if (run.Cards.Count == 0) return "";
            var byLevel = run.Cards.GroupBy(c => c.Level).OrderBy(g => g.Key).Select(g => $"ур. {g.Key} — {g.Count()}");
            return $"\nПостоянных гостей: {run.Cards.Count} ({string.Join(", ", byLevel)}).";
        }

        /// <summary>"1 день", "3 дня", "5 дней", "21 день".</summary>
        public static string Days(int n)
        {
            var mod100 = n % 100;
            var mod10 = n % 10;
            if (mod100 is >= 11 and <= 14) return $"{n} дней";
            if (mod10 == 1) return $"{n} день";
            if (mod10 is >= 2 and <= 4) return $"{n} дня";
            return $"{n} дней";
        }
    }
}
