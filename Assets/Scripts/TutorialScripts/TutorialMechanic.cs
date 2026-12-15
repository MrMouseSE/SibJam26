using System.Collections.Generic;
using System.Linq;
using QueueScripts;
using RunScripts;
using StationScripts;
using StationScripts.PantryScripts;

namespace TutorialScripts
{
    /// <summary>
    /// Pure rules of the tutorial shift: when it runs, its guests, the hint on the ticket. The guests come one at a time
    /// (the next one when the previous has left the counter); no random is drawn while a lesson goes on.
    /// </summary>
    public static class TutorialMechanic
    {
        /// <summary>The first shift of the first cafe of a run, the scenario on.</summary>
        public static bool IsTutorialDay(TutorialSettings s, RunState run, PlaceState place) =>
            s.Enabled && s.Lessons.Count > 0 && run.Path.Count <= 1 && place.Day == 0;

        /// <summary>A lesson goes on: lessons left, or a lesson guest in the line or at the counter. The line draws no strangers.</summary>
        public static bool InLesson(DayState day) =>
            day.Lessons.Count > 0 || day.Queue.Exists(g => g.Lesson != null) || day.AtCounter?.Lesson != null;

        /// <summary>The next lesson guest joins when the previous one is gone; returns them or null.</summary>
        public static Guest NextGuest(TutorialSettings s, DayState day, IReadOnlyList<DrinkRecipe> menu, GuestTypeInfo type, PantrySettings pantry)
        {
            if (day.Lessons.Count == 0 || day.Queue.Exists(g => g.Lesson != null) || day.AtCounter?.Lesson != null) return null;
            var lesson = day.Lessons[0];
            day.Lessons.RemoveAt(0);
            var guest = Guest(s, lesson, menu, type, pantry);
            day.Queue.Add(guest);
            return guest;
        }

        public static Guest Guest(TutorialSettings s, TutorialLesson lesson, IReadOnlyList<DrinkRecipe> menu, GuestTypeInfo type, PantrySettings pantry) =>
            new(type, menu.First(m => m.Name == lesson.Recipe), type.Sprites[0], s.Patience, 0f)
            {
                Lesson = lesson,
                Milk = string.IsNullOrEmpty(lesson.Milk) ? PantryMechanic.AnyMilk : pantry.Milks.FindIndex(m => m.Name == lesson.Milk)
            };

        /// <summary>The lesson's lines on top of the ticket: the intro, and for a detailed lesson the next step as item → target.</summary>
        public static string Hint(TutorialLesson lesson, DrinkInProgress drink, PantrySettings pantry)
        {
            if (!lesson.Detailed || drink.IsFinished) return lesson.Intro;
            var next = drink.Recipe.Steps.FirstOrDefault(step => StationRules.CanDo(drink, step));
            return drink.Recipe.Steps.Any(step => StationRules.CanDo(drink, step))
                ? $"{lesson.Intro}\nДальше: {HowTo(next, drink, pantry)}"
                : lesson.Intro;
        }

        /// <summary>The step as «the item → where it goes».</summary>
        public static string HowTo(StationId step, DrinkInProgress drink, PantrySettings pantry) => step switch
        {
            StationId.TakeCoffee => "банку кофе → на кофемолку",
            StationId.Grind => "рожок → на кофемолку, ручкой — помол, кнопкой — доза",
            StationId.Tamp => "рожок → на коврик, темпер → на рожок, зажмите кнопку",
            StationId.Extract => "рожок → в кофемашину, отпустите кнопку в зелёной зоне",
            StationId.AddHotWater => "чашку с шотом → на графин",
            StationId.TakeMilk => drink.OrderedMilk == PantryMechanic.AnyMilk
                ? "пакет молока → в питчер"
                : $"пакет «{pantry.Milks[drink.OrderedMilk].Name}» → в питчер",
            StationId.Steam => "питчер → на паровую трубку",
            StationId.LatteArt or StationId.PourMilk => "чашку → на место латте-арта, питчер → на чашку",
            StationId.AddToCup => "чашку → на место латте-арта, ингредиент → на чашку",
            StationId.Serve => "чашку → на поднос подачи",
            _ => StationTitles.Imperative(step)
        };
    }
}
