using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RunScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;
using StationScripts.TrashScripts;

namespace Tests.EditMode
{
    /// <summary>
    /// Audit 2026-12-15, plan task 15: «капучино на овсяном» was not a thing — any carton made any milk drink. Now a guest
    /// may ask for a certain milk (milk drinks only), the ticket names it and the portions left, the poured carton travels
    /// in DrinkValues.Milk, the wrong one is a minus with the reason on the receipt; the bin fixes it before and after mixing.
    /// </summary>
    public class MilkRequestTests
    {
        private const int Cow = 0, Oat = 1;

        private sealed class CountingRandom : IRandom
        {
            private readonly float _value;
            private readonly int _range;
            public int Draws;

            public CountingRandom(float value, int range)
            {
                _value = value;
                _range = range;
            }

            public int Range(int minInclusive, int maxExclusive)
            {
                Draws++;
                return _range;
            }

            public float Value()
            {
                Draws++;
                return _value;
            }
        }

        private static readonly PantrySettings Settings = new();

        private static DrinkRecipe Cappuccino() => new()
        {
            Name = "Капучино",
            Steps = new List<StationId>
            {
                StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                StationId.TakeMilk, StationId.Steam, StationId.PourMilk, StationId.Serve
            }
        };

        private static PantryStock Stock(int cow, int oat)
        {
            var stock = new PantryStock();
            stock.Milks.AddRange(new[] { cow, oat, 0, 0 });
            return stock;
        }

        private static DrinkInProgress Poured(int ordered, int carton)
        {
            var drink = new DrinkInProgress(Cappuccino(), AdditiveMechanic.None, ordered);
            drink.Apply(StationId.TakeMilk, PantryMechanic.TakeMilk(Settings.Milks[carton], carton));
            return drink;
        }

        [Test]
        public void Request_OnlyForMilkDrinks_ADrinkWithoutMilkDrawsNothing()
        {
            var random = new CountingRandom(0f, Oat);
            var espresso = new DrinkRecipe { Steps = new List<StationId> { StationId.TakeCoffee, StationId.Serve } };

            Assert.AreEqual(PantryMechanic.AnyMilk, PantryMechanic.OrderMilk(Settings, 1f, espresso, random));
            Assert.AreEqual(PantryMechanic.AnyMilk, PantryMechanic.OrderMilk(Settings, 0f, Cappuccino(), random));
            Assert.AreEqual(0, random.Draws, "the week's sequence is not shifted by a guest who cannot ask");
            Assert.AreEqual(Oat, PantryMechanic.OrderMilk(Settings, 0.5f, Cappuccino(), random));
            Assert.AreEqual(PantryMechanic.AnyMilk, PantryMechanic.OrderMilk(Settings, 0.5f, Cappuccino(), new CountingRandom(0.7f, Oat)));
        }

        [Test]
        public void TheCartonTravelsWithTheMilk()
        {
            Assert.AreEqual(Oat, Poured(Oat, Oat).Values[DrinkValues.Milk]);
        }

        [Test]
        public void Serve_AsAsked_IsNamed_AnotherIsAMinusWithTheReason_NoRequestNoLine()
        {
            var right = PantryMechanic.MilkLine(Settings, Poured(Oat, Oat)).Value;
            Assert.AreEqual("Молоко овсяное, как просили", right.Label);
            Assert.AreEqual(0f, right.Plus);

            var wrong = PantryMechanic.MilkLine(Settings, Poured(Oat, Cow)).Value;
            Assert.AreEqual("Просили овсяное молоко, налили коровье", wrong.Label);
            Assert.AreEqual(-Settings.WrongMilkPenalty, wrong.Plus);

            Assert.IsNull(PantryMechanic.MilkLine(Settings, Poured(PantryMechanic.AnyMilk, Cow)));
        }

        [Test]
        public void Ticket_NamesTheCartonAndWhatIsLeft_ZeroStockSaysWhatToDo()
        {
            var drink = new DrinkInProgress(Cappuccino(), AdditiveMechanic.None, Oat);

            Assert.AreEqual("Молоко: овсяное (в холодильнике 2)", PantryMechanic.MilkTicket(Settings, drink, Stock(3, 2)));
            StringAssert.StartsWith("Молоко: овсяное — закончилось: налейте другое", PantryMechanic.MilkTicket(Settings, drink, Stock(3, 0)));
            Assert.IsNull(PantryMechanic.MilkTicket(Settings, new DrinkInProgress(Cappuccino()), Stock(3, 2)));
        }

        [Test]
        public void WrongCarton_BeforeMixing_ThePitcherIntoTheBin_FixesIt()
        {
            var drink = Poured(Oat, Cow);
            Assert.AreEqual("Молоко: просили овсяное, в питчере коровье — вылейте питчер в мусорку",
                PantryMechanic.MilkTicket(Settings, drink, Stock(3, 2)));

            drink.Apply(StationId.TrashMilk, TrashMechanic.Throw(StationId.TrashMilk, drink, 1));
            Assert.IsFalse(drink.Values.ContainsKey(DrinkValues.Milk), "the poured carton is gone with the milk");
            drink.Apply(StationId.TakeMilk, PantryMechanic.TakeMilk(Settings.Milks[Oat], Oat));
            Assert.AreEqual("Молоко: овсяное ✓", PantryMechanic.MilkTicket(Settings, drink, Stock(3, 1)));
        }

        [Test]
        public void WrongCarton_AfterMixing_TheCupIntoTheBin()
        {
            var drink = new DrinkInProgress(Cappuccino(), AdditiveMechanic.None, Oat);
            foreach (var step in new[] { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract })
                drink.Apply(step, new StationResult());
            drink.Apply(StationId.TakeMilk, PantryMechanic.TakeMilk(Settings.Milks[Cow], Cow));
            drink.Apply(StationId.Steam, new StationResult());
            drink.Apply(StationId.PourMilk, new StationResult());

            Assert.AreEqual("Молоко: просили овсяное, в чашке коровье — вылейте чашку и переделайте",
                PantryMechanic.MilkTicket(Settings, drink, Stock(3, 2)));
            drink.Apply(StationId.TrashCup, TrashMechanic.Throw(StationId.TrashCup, drink, 1));
            Assert.IsFalse(drink.Values.ContainsKey(DrinkValues.Milk));
            Assert.IsFalse(drink.Done.Contains(StationId.TakeMilk), "the milk is made again");
        }

        [Test]
        public void Water_InsteadOfTheOrder_NoMilkLine()
        {
            var drink = Poured(Oat, Cow);
            drink.Apply(StationId.Water, StationScripts.WaterScripts.WaterMechanic.Pour(new DrinkRecipe
                { Name = "Вода", Steps = new List<StationId> { StationId.Water, StationId.Serve } }));

            Assert.IsNull(PantryMechanic.MilkLine(Settings, drink));
            Assert.IsNull(PantryMechanic.MilkTicket(Settings, drink, Stock(3, 2)));
        }

        [Test]
        public void WithAnAdditive_BothRequestsAreCountedApart()
        {
            var additives = new AdditiveSettings();
            additives.Items.Add(new AdditiveDescription { Name = "сироп", Plus = 2f });
            var drink = new DrinkInProgress(Cappuccino(), 0, Oat);
            drink.Apply(StationId.TakeMilk, PantryMechanic.TakeMilk(Settings.Milks[Oat], Oat));

            var lines = AdditiveMechanic.Lines(additives, drink, 0).Select(l => l.Label).ToList();
            lines.Add(PantryMechanic.MilkLine(Settings, drink).Value.Label);

            CollectionAssert.AreEqual(new[] { $"Добавка: {additives.Items[0].Name}", "Молоко овсяное, как просили" }, lines);
        }

        [Test]
        public void TheBots_TakeTheCartonAsked_ElseTheFirstOne()
        {
            Assert.AreEqual(Oat, PantryMechanic.PreferredMilk(new DrinkInProgress(Cappuccino(), AdditiveMechanic.None, Oat)));
            Assert.AreEqual(Cow, PantryMechanic.PreferredMilk(new DrinkInProgress(Cappuccino())));
            Assert.AreEqual(Cow, PantryMechanic.PickAvailable(Stock(3, 0).Milks, Oat), "no oat: the first carton with portions");
        }
    }
}
