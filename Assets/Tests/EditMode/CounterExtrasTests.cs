using System.Linq;
using HypeScripts;
using NUnit.Framework;
using PointerScripts;
using QueueScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.TrashScripts;

namespace Tests.EditMode
{
    /// <summary>The trash bin, the refusal and the additives (Docs/Mechanics.md, «Мусорка», «Отказ», «Добавки»).</summary>
    public class CounterExtrasTests
    {
        private static readonly DrinkRecipe Latte = new()
        {
            Name = "Латте",
            BasePrice = 20,
            Steps =
            {
                StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                StationId.TakeMilk, StationId.Steam, StationId.LatteArt, StationId.Serve
            }
        };

        private static readonly DrinkRecipe Water = new() { Name = "Вода", BasePrice = 5, Steps = { StationId.Water, StationId.Serve } };

        /// <summary>Every step gives a receipt line named after it with a plus of 1; TakeCoffee sets a value.</summary>
        private static void Do(DrinkInProgress drink, params StationId[] steps)
        {
            foreach (var step in steps)
            {
                var result = new StationResult();
                result.Lines.Add(ReceiptLine.Add(step.ToString(), 1f));
                result.Tags.Add(step.ToString());
                if (step == StationId.TakeCoffee) result.Values[DrinkValues.GrindTarget] = 0.5f;
                drink.Apply(step, result);
            }
        }

        private static void Throw(DrinkInProgress drink, StationId step) => drink.Apply(step, TrashMechanic.Throw(step, drink, 1));

        [Test]
        public void Trash_Portafilter_LosesTheGroundsOnly_WithTheirLinesAndValues()
        {
            var drink = new DrinkInProgress(Latte);
            Do(drink, StationId.TakeMilk, StationId.TakeCoffee, StationId.Grind, StationId.Tamp);

            Throw(drink, StationId.TrashGrounds);

            Assert.IsFalse(drink.Done.Contains(StationId.TakeCoffee));
            Assert.IsFalse(drink.Done.Contains(StationId.Grind));
            Assert.IsFalse(drink.Done.Contains(StationId.Tamp));
            Assert.IsTrue(drink.Done.Contains(StationId.TakeMilk), "the milk in the pitcher stays");
            CollectionAssert.AreEqual(new[] { "TakeMilk" }, drink.Receipt.Lines.Select(l => l.Label));
            CollectionAssert.AreEqual(new[] { "TakeMilk" }, drink.Tags);
            Assert.IsFalse(drink.Values.ContainsKey(DrinkValues.GrindTarget));
            Assert.IsTrue(StationRules.CanDo(drink, StationId.TakeCoffee), "the coffee is taken again");
        }

        [Test]
        public void Trash_Cup_BeforeTheMilk_LosesTheShot_KeepsThePitcher()
        {
            var drink = new DrinkInProgress(Latte);
            Do(drink, StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.TakeMilk, StationId.Steam);

            Throw(drink, StationId.TrashCup);

            CollectionAssert.AreEquivalent(new[] { StationId.TakeMilk, StationId.Steam }, drink.Done.Where(id => Latte.Steps.Contains(id)));
        }

        [Test]
        public void Trash_Cup_WithLatteArt_LosesTheMilkToo()
        {
            var drink = new DrinkInProgress(Latte);
            Do(drink, StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                StationId.TakeMilk, StationId.Steam, StationId.LatteArt);

            Throw(drink, StationId.TrashCup);

            Assert.IsEmpty(drink.Done.Where(id => Latte.Steps.Contains(id)));
            Assert.IsEmpty(drink.Receipt.Lines);
        }

        [Test]
        public void Trash_Pitcher_LosesTheMilk_KeepsTheShot()
        {
            var drink = new DrinkInProgress(Latte);
            Do(drink, StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.TakeMilk, StationId.Steam);

            Throw(drink, StationId.TrashMilk);

            CollectionAssert.AreEquivalent(new[] { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract },
                drink.Done.Where(id => Latte.Steps.Contains(id)));
        }

        [Test]
        public void Trash_EmptyItems_CannotBeThrown()
        {
            var drink = new DrinkInProgress(Latte);
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashGrounds, drink), "an empty portafilter");
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashCup, drink), "an empty cup");
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashMilk, drink), "an empty pitcher");

            Do(drink, StationId.TakeCoffee);
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashGrounds, drink), "beans in the hopper, the portafilter is empty");

            Do(drink, StationId.Grind, StationId.Tamp, StationId.Extract, StationId.TakeMilk, StationId.Steam, StationId.LatteArt);
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashGrounds, drink), "the shot emptied the portafilter");
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashMilk, drink), "the milk is in the cup");
            Assert.IsTrue(TrashMechanic.CanThrow(StationId.TrashCup, drink));
        }

        [Test]
        public void Trash_NotForWaterOrAFinishedDrink()
        {
            var water = new DrinkInProgress(Latte);
            water.Apply(StationId.Water, WaterScriptsPour());
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashCup, water));

            var refused = new DrinkInProgress(Latte);
            Do(refused, StationId.TakeCoffee, StationId.Grind);
            refused.Apply(StationId.Refuse, new StationResult());
            Assert.IsFalse(TrashMechanic.CanThrow(StationId.TrashGrounds, refused));
        }

        private static StationResult WaterScriptsPour() => StationScripts.WaterScripts.WaterMechanic.Pour(Water);

        [Test]
        public void CarryRules_TheBinTakesThePortafilterTheCupAndThePitcher()
        {
            Assert.AreEqual(StationId.TrashGrounds, CarryRules.StepFor(DragItemKind.Portafilter, StationId.Trash));
            Assert.AreEqual(StationId.TrashCup, CarryRules.StepFor(DragItemKind.Cup, StationId.Trash));
            Assert.AreEqual(StationId.TrashMilk, CarryRules.StepFor(DragItemKind.Pitcher, StationId.Trash));
            Assert.IsNull(CarryRules.StepFor(DragItemKind.CoffeeJar, StationId.Trash));
            Assert.IsTrue(CarryRules.StartsByDrop(StationId.Trash, new DrinkInProgress(Latte)), "a click on the bin does nothing");
        }

        [Test]
        public void Refuse_FinishesTheDrink_TheHypeDrops()
        {
            var drink = new DrinkInProgress(Latte);
            drink.Apply(StationId.Refuse, new StationResult());
            Assert.IsTrue(drink.IsRefused);
            Assert.IsTrue(drink.IsFinished);
            Assert.IsFalse(drink.IsServed);

            var settings = new HypeSettings { Bands = { new HypeBand { Name = "Норма", MinHype = 0f, PayMultiplier = 1f } }, Refused = -8f };
            var hype = new HypeMechanic(settings);
            var place = new PlaceState(0, 1, 100) { Hype = 30f };
            hype.OnRefused(place);
            Assert.AreEqual(22f, place.Hype, 1e-4f);
        }

        private static AdditiveSettings Additives() => new()
        {
            Items =
            {
                new AdditiveDescription { Name = "карамельный сироп", Plus = 4f },
                new AdditiveDescription { Name = "сахар", Plus = 2f }
            },
            MissingPenalty = 5f,
            WrongPenalty = 3f,
            Ticks = 1
        };

        [Test]
        public void Additive_AskedAndAdded_IsAPlus()
        {
            var s = Additives();
            var drink = new DrinkInProgress(Latte, 0);
            var result = new StationResult();

            AdditiveMechanic.AddTo(result, s, drink, 0);

            Assert.AreEqual(4f, result.Lines.Sum(l => l.Plus), 1e-4f);
            CollectionAssert.Contains(result.Tags, "карамельный сироп");
            Assert.AreEqual(2, result.Ticks, "adding costs a tick");
        }

        [Test]
        public void Additive_Forgotten_Wrong_Unasked_AreMinuses()
        {
            var s = Additives();
            Assert.AreEqual(-5f, AdditiveMechanic.Lines(s, new DrinkInProgress(Latte, 0), AdditiveMechanic.None).Sum(l => l.Plus), 1e-4f);
            Assert.AreEqual(-8f, AdditiveMechanic.Lines(s, new DrinkInProgress(Latte, 0), 1).Sum(l => l.Plus), 1e-4f);
            Assert.AreEqual(-3f, AdditiveMechanic.Lines(s, new DrinkInProgress(Latte), 1).Sum(l => l.Plus), 1e-4f);
            Assert.IsEmpty(AdditiveMechanic.Lines(s, new DrinkInProgress(Latte), AdditiveMechanic.None));

            var none = new StationResult();
            AdditiveMechanic.AddTo(none, s, new DrinkInProgress(Latte), AdditiveMechanic.None);
            Assert.AreEqual(1, none.Ticks, "nothing added, no tick");
        }

        [Test]
        public void Additive_WaterInstead_NoLines()
        {
            var drink = new DrinkInProgress(Latte, 0);
            drink.Apply(StationId.Water, WaterScriptsPour());
            Assert.IsEmpty(AdditiveMechanic.Lines(Additives(), drink, AdditiveMechanic.None), "water never satisfies anyway");
        }

        [Test]
        public void Additive_Order_ByTheChanceOfTheType()
        {
            var s = Additives();
            var random = new SeededRandom(4);
            var copy = new SeededRandom(4);

            Assert.AreEqual(AdditiveMechanic.None, AdditiveMechanic.Order(s, 0f, random));
            Assert.AreEqual(copy.Value(), random.Value(), "a type that never asks draws nothing");

            for (var i = 0; i < 20; i++)
            {
                var ordered = AdditiveMechanic.Order(s, 1f, random);
                Assert.That(ordered, Is.InRange(0, s.Items.Count - 1));
            }

            Assert.AreEqual("Латте + сахар", AdditiveMechanic.OrderName(s, Latte, 1));
            Assert.AreEqual("Латте", AdditiveMechanic.OrderName(s, Latte, AdditiveMechanic.None));
        }

        [Test]
        public void Additive_ShopRestocks_BotBuysWhenLow()
        {
            var d = UnityEngine.ScriptableObject.CreateInstance<RunDescription>();
            var place = new PlaceState(0, 42, 500) { Wallet = 100 };
            place.Stock.Additives.AddRange(new[] { 5, 0 });
            var lot = new ShopLot { Kind = ShopLotKind.Additive, Index = 1, Portions = 6, Price = 30 };
            var offer = new ShopOffer(new[] { lot }.ToList());
            var state = new RunState { BlankCards = 1 };

            Assert.AreEqual(0, ShopMechanic.BotChoice(d, state, place, offer));
            ShopMechanic.Buy(d, state, place, offer, 0);

            CollectionAssert.AreEqual(new[] { 5, 6 }, place.Stock.Additives);
            UnityEngine.Object.DestroyImmediate(d);
        }

        [Test]
        public void Queue_AGuestOfATypeThatAlwaysAsks_ComesWithAnAdditive()
        {
            var d = UnityEngine.ScriptableObject.CreateInstance<RunDescription>();
            d.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            d.Menu.Add(Latte);
            d.Guests.Add(new GuestTypeInfo { Name = "Студент", Sprites = { "A" }, AdditiveChance = 1f });
            d.Additives = Additives();
            d.Hype.Bands.Add(new HypeBand { Name = "Норма", MinHype = 0f, PayMultiplier = 1f });
            var queue = new QueueMechanic(d, new HypeMechanic(d.Hype), () => new RunState { Recipes = { 0 } });
            var day = new DayState(40);

            var guest = queue.Arrive(day, new PlaceState(0, 3, 100));

            Assert.That(guest.Additive, Is.InRange(0, 1));
            UnityEngine.Object.DestroyImmediate(d);
        }
    }
}
