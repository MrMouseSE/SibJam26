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

        /// <summary>The lesson's guest: a face of its own per lesson (the lessons are told apart), never impatient.</summary>
        public static Guest Guest(TutorialSettings s, TutorialLesson lesson, IReadOnlyList<DrinkRecipe> menu, GuestTypeInfo type, PantrySettings pantry) =>
            new(type, menu.First(m => m.Name == lesson.Recipe), type.Sprites[s.Lessons.IndexOf(lesson) % type.Sprites.Count], s.Patience, 0f)
            {
                Lesson = lesson,
                Milk = string.IsNullOrEmpty(lesson.Milk) ? PantryMechanic.AnyMilk : pantry.Milks.FindIndex(m => m.Name == lesson.Milk)
            };

        /// <summary>
        /// The lesson's goal, apart from the taste (follow-up audit 2026-12-15 § 23): the order itself was made (not
        /// refused, not water) and, when the lesson asks for a carton, that carton was poured. Done and the line for the
        /// receipt or the panel: «Овсяное молоко ✓» / «Вкусно, но я просил овсяное молоко».
        /// </summary>
        public static (bool Done, string Line) Goal(TutorialLesson lesson, DrinkInProgress drink, PantrySettings pantry)
        {
            if (drink.IsRefused) return (false, $"Гостю отказали: «{lesson.Recipe}» не сделан");
            if (!drink.IsAsOrdered) return (false, $"Вместо «{lesson.Recipe}» — вода");
            if (drink.OrderedMilk == PantryMechanic.AnyMilk) return (true, $"«{lesson.Recipe}» ✓");
            var asked = pantry.Milks[drink.OrderedMilk].Name;
            var right = drink.Values.TryGetValue(DrinkValues.Milk, out var poured) && (int)poured == drink.OrderedMilk;
            return right
                ? (true, $"{char.ToUpper(asked[0])}{asked.Substring(1)} молоко ✓")
                : (false, $"Вкусно, но я просил {asked} молоко");
        }

        /// <summary>A missed goal can be tried again while the shift's repeats last (TutorialSettings.Repeats).</summary>
        public static bool CanRepeat(TutorialSettings s, DayState day) => day.LessonRepeats < s.Repeats;

        /// <summary>
        /// The same lesson comes next, with a portion of its carton in the fridge (an empty fridge must not block the
        /// skill being learned).
        /// </summary>
        public static void Repeat(TutorialSettings s, DayState day, TutorialLesson lesson, PantrySettings pantry, PantryStock stock)
        {
            if (!CanRepeat(s, day)) throw new System.InvalidOperationException("No lesson repeats left this shift");
            day.LessonRepeats++;
            day.Lessons.Insert(0, lesson);
            if (string.IsNullOrEmpty(lesson.Milk)) return;
            var milk = pantry.Milks.FindIndex(m => m.Name == lesson.Milk);
            stock.Milks[milk] = System.Math.Max(stock.Milks[milk], 1);
        }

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
