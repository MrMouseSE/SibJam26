using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using QueueScripts;
using RunScripts;
using StationScripts;
using StationScripts.PantryScripts;
using TutorialScripts;

namespace Tests.EditMode
{
    /// <summary>
    /// Audit 2026-12-15, plan task 16: the tutorial shift «Эспрессо → Американо → Капучино на овсяном» (+ a repeat without
    /// hints), a playtest scenario: lesson guests one by one, the first lesson names item and target, then the normal line.
    /// </summary>
    public class TutorialTests
    {
        private static readonly PantrySettings Pantry = new();
        private static readonly GuestTypeInfo Type = new() { Name = "Студент", Sprites = { "student" } };

        private static readonly List<StationId> Espresso =
            new() { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.Serve };

        private static List<DrinkRecipe> Menu()
        {
            var americano = new List<StationId>(Espresso);
            americano.Insert(4, StationId.AddHotWater);
            return new List<DrinkRecipe>
            {
                new() { Name = "Эспрессо", Starter = true, Steps = new List<StationId>(Espresso) },
                new() { Name = "Американо", Starter = true, Steps = americano },
                new()
                {
                    Name = "Капучино", Starter = true, Steps = new List<StationId>
                    {
                        StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                        StationId.TakeMilk, StationId.Steam, StationId.PourMilk, StationId.Serve
                    }
                },
                new() { Name = "Ристретто", Steps = new List<StationId>(Espresso) },
            };
        }

        private static TutorialSettings On() => new() { Enabled = true };

        private static RunState Run(int path) => new() { Path = Enumerable.Range(0, path).ToList() };

        [Test]
        public void OnlyTheFirstShiftOfANewRun_OnlyWhenSwitchedOn()
        {
            var first = new PlaceState(0, 1, 100);
            var later = new PlaceState(0, 1, 100) { Day = 1 };

            Assert.IsTrue(TutorialMechanic.IsTutorialDay(On(), Run(1), first));
            Assert.IsFalse(TutorialMechanic.IsTutorialDay(On(), Run(1), later), "the second day: the normal line");
            Assert.IsFalse(TutorialMechanic.IsTutorialDay(On(), Run(2), first), "the second cafe");
            Assert.IsFalse(TutorialMechanic.IsTutorialDay(new TutorialSettings(), Run(1), first), "off by default");
        }

        [Test]
        public void TheScript_EspressoAmericanoOatCappuccino_ThenARepeatWithoutHints()
        {
            var lessons = new TutorialSettings().Lessons;

            CollectionAssert.AreEqual(new[] { "Эспрессо", "Американо", "Капучино", "Эспрессо" }, lessons.Select(l => l.Recipe));
            CollectionAssert.AreEqual(new[] { true, false, false, false }, lessons.Select(l => l.Detailed));
            Assert.AreEqual("овсяное", lessons[2].Milk);
        }

        [Test]
        public void TheGuestsComeOneByOne_ThenTheNormalLineComesBack()
        {
            var s = On();
            var day = new DayState(30);
            day.Lessons.AddRange(s.Lessons);
            var menu = Menu();

            var first = TutorialMechanic.NextGuest(s, day, menu, Type, Pantry);
            Assert.AreEqual("Эспрессо", first.Order.Name);
            Assert.IsNull(TutorialMechanic.NextGuest(s, day, menu, Type, Pantry), "one lesson at a time: still in the line");
            day.Queue.Remove(first);
            day.AtCounter = first;
            Assert.IsNull(TutorialMechanic.NextGuest(s, day, menu, Type, Pantry), "still at the counter");
            day.AtCounter = null;

            var names = new List<string> { first.Order.Name };
            Guest next;
            while ((next = TutorialMechanic.NextGuest(s, day, menu, Type, Pantry)) != null)
            {
                Assert.IsTrue(TutorialMechanic.InLesson(day));
                names.Add(next.Order.Name);
                day.Queue.Remove(next);
            }

            CollectionAssert.AreEqual(new[] { "Эспрессо", "Американо", "Капучино", "Эспрессо" }, names);
            Assert.IsFalse(TutorialMechanic.InLesson(day), "all served: strangers arrive again");
        }

        [Test]
        public void ALessonGuest_AsksForTheLessonsMilk_ExpectsNothing_Waits()
        {
            var s = On();
            var guest = TutorialMechanic.Guest(s, s.Lessons[2], Menu(), Type, Pantry);

            Assert.AreEqual(1, guest.Milk, "овсяное");
            Assert.AreEqual(0f, guest.Expectation);
            Assert.AreEqual(s.Patience, guest.Patience);
            Assert.AreSame(s.Lessons[2], guest.Lesson);
            Assert.AreEqual(PantryMechanic.AnyMilk, TutorialMechanic.Guest(s, s.Lessons[0], Menu(), Type, Pantry).Milk);
        }

        [Test]
        public void TheFirstLesson_NamesItemAndTarget_StepByStep()
        {
            var lesson = new TutorialSettings().Lessons[0];
            var drink = new DrinkInProgress(Menu()[0]);

            StringAssert.EndsWith("Дальше: банку кофе → на кофемолку", TutorialMechanic.Hint(lesson, drink, Pantry));
            drink.Apply(StationId.TakeCoffee, new StationResult());
            StringAssert.Contains("рожок → на кофемолку", TutorialMechanic.Hint(lesson, drink, Pantry));
            drink.Apply(StationId.Grind, new StationResult());
            StringAssert.Contains("темпер → на рожок", TutorialMechanic.Hint(lesson, drink, Pantry));
        }

        [Test]
        public void TheLaterLessons_OnlyTheIntro_TheTicketAndTheHighlightDoTheRest()
        {
            var lessons = new TutorialSettings().Lessons;
            var americano = new DrinkInProgress(Menu()[1]);

            Assert.AreEqual(lessons[1].Intro, TutorialMechanic.Hint(lessons[1], americano, Pantry));
            Assert.AreEqual(lessons[3].Intro, TutorialMechanic.Hint(lessons[3], new DrinkInProgress(Menu()[0]), Pantry));
        }

        [Test]
        public void TheCappuccino_MayStartWithTheMilk_TheHintNamesTheCarton()
        {
            var drink = new DrinkInProgress(Menu()[2], -1, 1);

            Assert.IsTrue(StationRules.CanDo(drink, StationId.TakeMilk), "the milk first is fine");
            Assert.AreEqual("пакет «овсяное» → в питчер", TutorialMechanic.HowTo(StationId.TakeMilk, drink, Pantry));
            Assert.AreEqual("чашку с шотом → на графин", TutorialMechanic.HowTo(StationId.AddHotWater, drink, Pantry));
        }
    }
}
