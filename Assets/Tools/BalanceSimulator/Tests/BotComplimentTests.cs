using NUnit.Framework;
using QueueScripts;
using RunScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;
using StationScripts.ServeScripts;
using UnityEngine;

namespace BalanceSimulator.Tests
{
    /// <summary>
    /// Follow-up audit 2026-12-15 § 24: Greedy chose its compliment before the additive, the milk penalty and a regular's
    /// plus were counted, so it spent a cookie on a guest the syrup already satisfied and on a drink a cookie could not
    /// save. The example of the audit: 18 with the serve against 20; the syrup asked for +4; the wrong milk −6.
    /// </summary>
    public class BotComplimentTests
    {
        private RunDescription _run;
        private DrinkRecipe _cappuccino;
        private PantryStock _stock;

        [SetUp]
        public void SetUp()
        {
            _run = ScriptableObject.CreateInstance<RunDescription>();
            _run.Additives.Items.Add(new AdditiveDescription { Name = "сироп", Plus = 4f });
            _cappuccino = new DrinkRecipe { Name = "Капучино", Steps = { StationId.TakeMilk, StationId.Serve } };
            _stock = new PantryStock { Cookies = 5, Chocolates = 5 };
            _stock.Additives.Add(5);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_run);

        private Guest Guest() => new(new GuestTypeInfo { Name = "Тест" }, _cappuccino, "A", 10, 20f) { Additive = 0, Milk = 1 };

        /// <summary>The drink with the carton poured, scored so that with the perfect serve it is 18 before the syrup.</summary>
        private DrinkInProgress Drink(Guest guest, int poured)
        {
            var drink = new DrinkInProgress(_cappuccino, guest.Additive, guest.Milk);
            drink.Apply(StationId.TakeMilk, PantryMechanic.TakeMilk(_run.Pantry.Milks[poured], poured));
            var serve = PresentationMechanic.Evaluate(_run.Serve, 1f, true, Compliment.None);
            var penalty = poured == guest.Milk ? 0f : _run.Pantry.WrongMilkPenalty;
            var known = ServeMechanic.Forecast(_run, guest, drink, serve.Lines) + penalty; // 18 before the penalty
            var rest = new StationResult();
            rest.Lines.Add(ReceiptLine.Add("Кофе", 18f - known));
            drink.Apply(StationId.Grind, rest);
            return drink;
        }

        [Test]
        public void TheSyrupAlreadySatisfies_NoCookieSpent()
        {
            var guest = Guest();
            Assert.AreEqual(Compliment.None, BalanceSim.BotCompliment(_run, guest, Drink(guest, 1), 1f, 0, _stock));
        }

        [Test]
        public void WithoutTheSyrup_ACookieCloses18To20()
        {
            var guest = Guest();
            guest.Additive = AdditiveMechanic.None;
            var drink = Drink(guest, 1);
            Assert.AreEqual(18f, ServeMechanic.Forecast(_run, guest, drink, PresentationMechanic.Evaluate(_run.Serve, 1f, true, Compliment.None).Lines), 1e-4f);
            Assert.AreEqual(Compliment.Cookie, BalanceSim.BotCompliment(_run, guest, drink, 1f, AdditiveMechanic.None, _stock));
        }

        [Test]
        public void TheWrongMilk_16_ACookieIsNotEnough_TheChocolateIs()
        {
            var guest = Guest();
            var drink = Drink(guest, 0); // the cow's milk instead of the oat: −6, 18 + 4 − 6 = 16
            Assert.AreEqual(Compliment.Chocolate, BalanceSim.BotCompliment(_run, guest, drink, 1f, 0, _stock));
            _stock.Chocolates = 0;
            Assert.AreEqual(Compliment.None, BalanceSim.BotCompliment(_run, guest, drink, 1f, 0, _stock), "a cookie would be wasted");
        }

        [Test]
        public void ADefect_IsNeverFixedWithACookie()
        {
            var guest = Guest();
            guest.Additive = AdditiveMechanic.None;
            var drink = Drink(guest, 1);
            var defect = new StationResult { Defect = DrinkDefect.CurdledMilk };
            drink.Apply(StationId.Steam, defect);
            Assert.IsTrue(drink.HasDefect);
            Assert.AreEqual(Compliment.None, BalanceSim.BotCompliment(_run, guest, drink, 1f, AdditiveMechanic.None, _stock));
        }
    }
}
