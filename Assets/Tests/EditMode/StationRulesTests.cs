using NUnit.Framework;
using StationScripts;

namespace Tests.EditMode
{
    public class StationRulesTests
    {
        [Test]
        public void Rules_ExtractNeedsTamp_SteamNeedsMilk_ServeLast()
        {
            var recipe = new DrinkRecipe
            {
                Name = "Latte", BasePrice = 10,
                Steps =
                {
                    StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                    StationId.TakeMilk, StationId.Steam, StationId.LatteArt, StationId.Serve
                }
            };
            var drink = new DrinkInProgress(recipe);

            Assert.IsTrue(StationRules.CanDo(drink, StationId.TakeCoffee));
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Grind));
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Extract));
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Steam));
            Assert.IsTrue(StationRules.CanDo(drink, StationId.TakeMilk));

            drink.Apply(StationId.TakeCoffee, new StationResult());
            drink.Apply(StationId.Grind, new StationResult());
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Extract));
            Assert.IsTrue(StationRules.CanDo(drink, StationId.Tamp));

            drink.Apply(StationId.Tamp, new StationResult());
            Assert.IsTrue(StationRules.CanDo(drink, StationId.Extract));
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Steam));

            drink.Apply(StationId.Extract, new StationResult());
            Assert.IsFalse(StationRules.CanDo(drink, StationId.LatteArt));
            drink.Apply(StationId.TakeMilk, new StationResult());
            Assert.IsTrue(StationRules.CanDo(drink, StationId.Steam));

            drink.Apply(StationId.Steam, new StationResult());
            Assert.IsTrue(StationRules.CanDo(drink, StationId.LatteArt));
            Assert.IsTrue(StationRules.CanDo(drink, StationId.Serve)); // latte art is optional

            drink.Apply(StationId.LatteArt, new StationResult());
            Assert.IsTrue(StationRules.CanDo(drink, StationId.Serve));
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Grind)); // already done
        }

        [Test]
        public void PourMilk_NeedsExtractAndSteam()
        {
            var recipe = new DrinkRecipe
            {
                Name = "Cappuccino", BasePrice = 10,
                Steps = { StationId.Extract, StationId.Steam, StationId.PourMilk, StationId.Serve }
            };
            var drink = new DrinkInProgress(recipe);
            Assert.IsFalse(StationRules.CanDo(drink, StationId.PourMilk));
            drink.Apply(StationId.Extract, new StationResult());
            Assert.IsFalse(StationRules.CanDo(drink, StationId.PourMilk));
            drink.Apply(StationId.Steam, new StationResult());
            Assert.IsTrue(StationRules.CanDo(drink, StationId.PourMilk));
            Assert.IsFalse(StationRules.CanDo(drink, StationId.Serve)); // not optional
        }

        [Test]
        public void LatteArt_IsOptional_ServeWithoutIt()
        {
            var recipe = new DrinkRecipe
            {
                Name = "Latte", BasePrice = 10,
                Steps =
                {
                    StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                    StationId.TakeMilk, StationId.Steam, StationId.LatteArt, StationId.Serve
                }
            };
            var drink = new DrinkInProgress(recipe);
            foreach (var id in new[]
                     {
                         StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                         StationId.TakeMilk, StationId.Steam
                     })
                drink.Apply(id, new StationResult());

            Assert.IsTrue(StationRules.IsOptional(StationId.LatteArt));
            Assert.IsFalse(StationRules.IsOptional(StationId.Steam));
            Assert.IsTrue(StationRules.CanDo(drink, StationId.Serve));
        }
    }
}
