using System;
using System.Linq;
using HypeScripts;
using NUnit.Framework;
using QueueScripts;
using RegularsScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using UnityEngine;

namespace Tests.EditMode
{
    /// <summary>Regular guests: cards, the card file, stamps, levels, perks, daily visits, the shop lots.</summary>
    public class RegularsTests
    {
        private RunDescription _d;
        private RunState _state;
        private HypeMechanic _hype;
        private QueueMechanic _queue;

        [SetUp]
        public void SetUp()
        {
            _d = ScriptableObject.CreateInstance<RunDescription>();
            _d.Hype.Bands.Add(new HypeBand { Name = "Норма", MinHype = 0f, PayMultiplier = 1f, ArrivalsPerTick = 0f, StartExpectation = 10f });
            _d.Queue.GuestsAtOpen = 0;
            _d.Guests.Add(new GuestTypeInfo
            {
                Name = "Офисный", Patience = 10, Sprites = { "A", "B" },
                Level2 = new RegularPerk { Text = "платит ×1.5", PayMultiplier = 1.5f, Plus = 2f, Hype = 3f },
                Level3 = new RegularPerk { Text = "терпелив", Patience = 5, PayMultiplier = 2f },
            });
            _d.Places.Add(new PlaceInfo { Name = "A", BuyoutPrice = 100 });
            _d.Menu.Add(new DrinkRecipe { Name = "Эспрессо", BasePrice = 10, Steps = { StationId.Serve } });
            _d.Menu.Add(new DrinkRecipe { Name = "Латте", BasePrice = 12, Steps = { StationId.Serve } });
            _d.Regulars.Names.Add(new RegularName { Sprite = "A", Name = "Ольга" });
            _d.Regulars.Names.Add(new RegularName { Sprite = "B", Name = "Игорь" });
            _d.Regulars.ArriveWithin = 0.01f; // a regular who comes is there at the opening
            _state = new RunState { Recipes = { 0, 1 } };
            _hype = new HypeMechanic(_d.Hype);
            _queue = new QueueMechanic(_d, _hype, () => _state);
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_d);

        private static PlaceState NewPlace(int seed = 1) => new(0, seed, 100);

        private Guest Stranger(string sprite = "A") => new(_d.Guests[0], _d.Menu[0], sprite, 10, 10f);

        private GuestCardState GiveCard(string sprite = "A")
        {
            _state.BlankCards++;
            return RegularsMechanic.GiveCard(_d, _state, Stranger(sprite), new SeededRandom(5));
        }

        /// <summary>The order on the card, served and satisfied.</summary>
        private CardEvent ServeCardOrder(GuestCardState card, bool satisfied = true)
        {
            var guest = new Guest(_d.Guests[card.Type], _d.Menu[card.Orders[card.Stamps]], card.Sprite, 10, 10f, card);
            return RegularsMechanic.Stamp(_d, guest, new DrinkInProgress(guest.Order), satisfied);
        }

        private GuestCardState FullCard()
        {
            var card = GiveCard();
            while (!card.IsFull) ServeCardOrder(card);
            return card;
        }

        [Test]
        public void HasRoom_BlankCardsTakePlacesInTheCardFile()
        {
            _state.RegularsCap = 2;
            _state.BlankCards = 1;
            Assert.IsTrue(RegularsMechanic.HasRoom(_state));
            GiveCard("A");
            _state.BlankCards = 1;
            Assert.IsFalse(RegularsMechanic.HasRoom(_state));
        }

        [Test]
        public void GiveCard_SpendsBlank_LevelOneWithItsOrders()
        {
            var card = GiveCard("B");

            Assert.AreEqual(0, _state.BlankCards);
            Assert.AreSame(card, _state.Cards.Single());
            Assert.AreEqual("Игорь", card.Name);
            Assert.AreEqual("B", card.Sprite);
            Assert.AreEqual(1, card.Level);
            Assert.AreEqual(_d.Regulars.OrdersPerLevel[0], card.Orders.Count);
            Assert.AreEqual(0, card.Stamps);
        }

        [Test]
        public void GiveCard_NoBlankOrAlreadyRegular_Throws()
        {
            Assert.IsFalse(RegularsMechanic.CanGiveCard(_state, Stranger()));
            Assert.Throws<InvalidOperationException>(() => RegularsMechanic.GiveCard(_d, _state, Stranger(), new SeededRandom(1)));
            var card = GiveCard();
            _state.BlankCards = 1;
            var regular = new Guest(_d.Guests[0], _d.Menu[0], "A", 10, 10f, card);
            Assert.IsFalse(RegularsMechanic.CanGiveCard(_state, regular));
        }

        /// <summary>Audit 2026-12-15 § 6: two guest objects of one person, two blanks — one card.</summary>
        [Test]
        public void GiveCard_SamePersonTwice_OneCardOneBlankLeft()
        {
            _state.BlankCards = 2;
            var first = Stranger("A");
            var second = Stranger("A");

            Assert.IsTrue(RegularsMechanic.CanGiveCard(_state, second));
            RegularsMechanic.GiveCard(_d, _state, first, new SeededRandom(5));

            Assert.IsFalse(RegularsMechanic.CanGiveCard(_state, second), "the person has a card already");
            Assert.Throws<InvalidOperationException>(() => RegularsMechanic.GiveCard(_d, _state, second, new SeededRandom(5)));
            Assert.AreEqual(1, _state.Cards.Count);
            Assert.AreEqual(1, _state.BlankCards);
            Assert.IsTrue(RegularsMechanic.CanGiveCard(_state, Stranger("B")));
        }

        /// <summary>The real guests and line over many week seeds (the audit's seed 58 among them): no person twice in the cafe.</summary>
        [Test]
        public void RealData_NoPersonTwiceInTheCafe_OverManySeeds()
        {
            var d = UnityEditor.AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");
            var hype = new HypeMechanic(d.Hype);
            for (var seed = 1; seed <= 100; seed++)
            {
                var run = RunMechanic.NewRun(d, seed);
                var queue = new QueueMechanic(d, hype, () => run);
                var place = new PlaceState(run.PlaceIndex, seed, 100) { Difficulty = DifficultyScripts.DifficultyMechanic.For(d, run.PlaceIndex) };
                var day = new DayState(d.TicksPerShift);
                queue.OpenShift(day, place);
                for (var tick = 0; tick < d.TicksPerShift; tick++)
                {
                    if (day.AtCounter != null && tick % 3 == 0) queue.LeaveCounter(day);
                    if (day.AtCounter == null && day.Queue.Count > 0) queue.TakeToCounter(day, day.Queue[0]);
                    day.TicksLeft--;
                    queue.Tick(day, place);
                    var people = day.Queue.Select(g => g.Sprite).ToList();
                    if (day.AtCounter != null) people.Add(day.AtCounter.Sprite);
                    Assert.AreEqual(people.Count, people.Distinct().Count(), $"seed {seed}, tick {tick}: {string.Join(", ", people)}");
                }
            }
        }

        [Test]
        public void Stamp_OnlyTheCardOrderServedSatisfied()
        {
            var card = GiveCard();
            var wrong = _d.Menu.First(m => m != _d.Menu[card.Orders[0]]);
            var guest = new Guest(_d.Guests[0], wrong, "A", 10, 10f, card);

            Assert.AreEqual(CardEvent.None, RegularsMechanic.Stamp(_d, guest, new DrinkInProgress(wrong), true));
            Assert.AreEqual(CardEvent.None, ServeCardOrder(card, satisfied: false));
            Assert.AreEqual(0, card.Stamps);
            Assert.AreEqual(CardEvent.Stamped, ServeCardOrder(card));
            Assert.AreEqual(1, card.Stamps);
        }

        [Test]
        public void ADefectServedToARegular_NoStamp_NoCard_EvenWithAGreatReceipt()
        {
            var card = GiveCard();
            var order = _d.Menu[card.Orders[0]];
            var guest = new Guest(_d.Guests[0], order, "A", 10, 1f, card);
            var drink = new DrinkInProgress(order);
            drink.Receipt.Lines.Add(ReceiptLine.Add("оборудование", 100f));
            drink.Apply(StationId.Steam, new StationResult { Defect = DrinkDefect.CurdledMilk });

            var satisfied = new ServeMechanic(_d, _hype).Settle(guest, drink, NewPlace());

            Assert.IsFalse(satisfied);
            Assert.AreEqual(CardEvent.None, RegularsMechanic.Stamp(_d, guest, drink, satisfied));
            Assert.AreEqual(0, card.Stamps);
        }

        [Test]
        public void Stamp_LastOrder_CardIsFull()
        {
            var card = GiveCard();
            for (var i = 1; i < card.Orders.Count; i++) Assert.AreEqual(CardEvent.Stamped, ServeCardOrder(card));

            Assert.AreEqual(CardEvent.Full, ServeCardOrder(card));
            Assert.IsTrue(card.IsFull);
        }

        [Test]
        public void Raise_NextLevelNewOrders_LastLevelHasNoStamps()
        {
            var card = FullCard();

            RegularsMechanic.Raise(_d, _state, card, new SeededRandom(2));
            Assert.AreEqual(2, card.Level);
            Assert.AreEqual(_d.Regulars.OrdersPerLevel[1], card.Orders.Count);
            Assert.AreEqual(0, card.Stamps);

            while (!card.IsFull) ServeCardOrder(card);
            RegularsMechanic.Raise(_d, _state, card, new SeededRandom(2));
            Assert.AreEqual(3, card.Level);
            Assert.AreEqual(0, card.Orders.Count);
            Assert.IsFalse(card.IsFull);
            var guest = new Guest(_d.Guests[0], _d.Menu[0], "A", 10, 10f, card);
            Assert.AreEqual(CardEvent.None, RegularsMechanic.Stamp(_d, guest, new DrinkInProgress(_d.Menu[0]), true));
        }

        [Test]
        public void Raise_OrTake_NotFull_Throws()
        {
            var card = GiveCard();
            Assert.Throws<InvalidOperationException>(() => RegularsMechanic.Raise(_d, _state, card, new SeededRandom(1)));
            Assert.Throws<InvalidOperationException>(() => RegularsMechanic.Take(_state, card));
        }

        [Test]
        public void Take_FreesThePlace()
        {
            _state.RegularsCap = 1;
            var card = FullCard();
            Assert.IsFalse(RegularsMechanic.HasRoom(_state));

            RegularsMechanic.Take(_state, card);

            Assert.AreEqual(0, _state.Cards.Count);
            Assert.IsTrue(RegularsMechanic.HasRoom(_state));
        }

        [Test]
        public void PlanDay_InvitedRegular_MayComeTwice_NotInvitedOnce()
        {
            _d.Regulars.VisitChance = 1f;
            _d.Regulars.InviteMaxChance = 1f; // sure visits only to test the plan; the validator keeps it below 1
            _d.Regulars.InviteSecondVisitChance = 1f;
            var invited = GiveCard("A");
            var other = GiveCard("B");
            invited.Invited = true;
            var day = new DayState(40);

            RegularsMechanic.PlanDay(_d, _state, day, new SeededRandom(3));

            Assert.AreEqual(2, day.RegularsComing.Count(r => r.Card == invited));
            Assert.AreEqual(1, day.RegularsComing.Count(r => r.Card == other));
        }

        [Test]
        public void Queue_SecondVisit_WaitsUntilTheFirstLeavesTheCounter()
        {
            _d.Regulars.VisitChance = 1f;
            _d.Regulars.InviteMaxChance = 1f;
            _d.Regulars.InviteSecondVisitChance = 1f;
            var card = GiveCard();
            card.Invited = true;
            var day = new DayState(40);
            var place = NewPlace();

            _queue.OpenShift(day, place);
            Assert.AreEqual(1, day.Queue.Count(g => g.Card == card), "one visit at a time");

            _queue.TakeToCounter(day, day.Queue.Single());
            day.TicksLeft--;
            _queue.Tick(day, place);
            Assert.AreEqual(0, day.Queue.Count, "still at the counter");

            _queue.LeaveCounter(day); // the first visit is over: served or refused
            Assert.IsNull(day.AtCounter);
            day.TicksLeft--;
            _queue.Tick(day, place);
            Assert.AreSame(card, day.Queue.Single().Card, "the second visit, with nobody taken to the counter after the first");
        }

        /// <summary>An invited regular with two visits today is at the counter with the last stamp to go.</summary>
        private (GuestCardState card, DayState day, PlaceState place) InvitedAtTheCounterBeforeTheLastStamp()
        {
            _d.Regulars.VisitChance = 1f;
            _d.Regulars.InviteMaxChance = 1f;
            _d.Regulars.InviteSecondVisitChance = 1f;
            var card = GiveCard();
            while (card.Stamps < card.Orders.Count - 1) ServeCardOrder(card);
            card.Invited = true;
            var day = new DayState(40);
            var place = NewPlace();
            _queue.OpenShift(day, place);
            Assert.AreEqual(1, day.RegularsComing.Count(r => r.Card == card), "the second visit is still to come");
            _queue.TakeToCounter(day, day.Queue.Single(g => g.Card == card));
            Assert.AreEqual(CardEvent.Full, ServeCardOrder(card));
            return (card, day, place);
        }

        /// <summary>Audit 2026-12-15 § 7: the card was taken back at the first visit, the second visit still came with it.</summary>
        [Test]
        public void TakenCard_ItsSecondVisitIsDropped_ThePersonIsAStrangerAgain()
        {
            var (card, day, place) = InvitedAtTheCounterBeforeTheLastStamp();
            RegularsMechanic.Take(_state, card);
            _queue.LeaveCounter(day);
            for (var i = 0; i < 5; i++)
            {
                day.TicksLeft--;
                _queue.Tick(day, place);
            }

            Assert.IsFalse(day.Queue.Any(g => g.Card == card), "no visit with a card that is not in the card file");
            Assert.AreEqual(0, day.RegularsComing.Count);
            _d.Queue.MaxLength = 10;
            var strangers = Enumerable.Range(0, 2).Select(_ => _queue.Arrive(day, place)).ToList();
            Assert.IsTrue(strangers.Any(g => g != null && g.Sprite == "A" && g.Card == null), "the portrait is free for strangers");
        }

        [Test]
        public void RaisedCard_TheSecondVisitComesAfterTheCounter_WithTheNewLevelAndOrder()
        {
            var (card, day, place) = InvitedAtTheCounterBeforeTheLastStamp();
            RegularsMechanic.Raise(_d, _state, card, new SeededRandom(2));
            day.TicksLeft--;
            _queue.Tick(day, place);
            Assert.IsFalse(day.Queue.Any(g => g.Card == card), "still at the counter");

            _queue.LeaveCounter(day);
            day.TicksLeft--;
            _queue.Tick(day, place);
            var second = day.Queue.Single(g => g.Card == card);
            Assert.AreEqual(2, second.Card.Level);
            Assert.AreSame(_d.Menu[card.Orders[0]], second.Order, "the first order of the new level");
        }

        [Test]
        public void Perk_NothingAtLevelOne_LevelThreeAddsToLevelTwo()
        {
            var card = FullCard();
            Assert.AreEqual(1f, RegularsMechanic.Perk(_d, card).PayMultiplier);

            RegularsMechanic.Raise(_d, _state, card, new SeededRandom(1));
            Assert.AreEqual(1.5f, RegularsMechanic.Perk(_d, card).PayMultiplier, 1e-4f);
            while (!card.IsFull) ServeCardOrder(card);
            RegularsMechanic.Raise(_d, _state, card, new SeededRandom(1));

            var perk = RegularsMechanic.Perk(_d, card);
            Assert.AreEqual(3f, perk.PayMultiplier, 1e-4f);
            Assert.AreEqual(5, perk.Patience);
            Assert.AreEqual(2f, perk.Plus);
        }

        [Test]
        public void Queue_RegularComes_WithTheCardOrder_ExpectationDoesNotGrow()
        {
            _d.Regulars.VisitChance = 1f;
            var card = GiveCard();
            var day = new DayState(40);
            var place = NewPlace();

            _queue.OpenShift(day, place);

            var guest = day.Queue.Single();
            Assert.AreSame(card, guest.Card);
            Assert.AreEqual("A", guest.Sprite);
            Assert.AreSame(_d.Menu[card.Orders[0]], guest.Order);
            var expectation = guest.Expectation;
            day.TicksLeft--;
            _queue.Tick(day, place);
            Assert.AreEqual(expectation, guest.Expectation);
        }

        private Guest AtCounter(GuestCardState card) => new(_d.Guests[card.Type], _d.Menu[0], card.Sprite, 10, 10f, card);

        [Test]
        public void Invite_OnlyASatisfiedRegular_OncePerCard_WithinTheShiftLimit()
        {
            _d.Regulars.InvitesPerShift = 2;
            var a = GiveCard("A");
            var b = GiveCard("B");
            var day = new DayState(40);

            Assert.IsFalse(RegularsMechanic.CanInvite(_d, _state, day, Stranger(), true), "a stranger");
            Assert.IsFalse(RegularsMechanic.CanInvite(_d, _state, day, AtCounter(a), false), "a disappointed regular");

            RegularsMechanic.Invite(_d, _state, day, AtCounter(a));
            Assert.IsTrue(a.Invited);
            Assert.IsFalse(RegularsMechanic.CanInvite(_d, _state, day, AtCounter(a), true), "already invited");

            _d.Regulars.InvitesPerShift = 1;
            Assert.IsFalse(RegularsMechanic.CanInvite(_d, _state, day, AtCounter(b), true), "the shift limit");
            Assert.Throws<InvalidOperationException>(() => RegularsMechanic.Invite(_d, _state, day, AtCounter(b)));
        }

        [Test]
        public void Invite_TakenCard_NotInvited()
        {
            var card = GiveCard();
            card.Stamps = card.Orders.Count;
            RegularsMechanic.Take(_state, card);

            Assert.IsFalse(RegularsMechanic.CanInvite(_d, _state, new DayState(40), AtCounter(card), true));
        }

        [Test]
        public void VisitChance_Invited_AddsTheBonus_UpToTheMax()
        {
            _d.Regulars.VisitChance = 0.5f;
            _d.Regulars.InviteBonus = 0.2f;
            _d.Regulars.InviteMaxChance = 0.6f;
            var card = GiveCard();

            Assert.AreEqual(0.5f, RegularsMechanic.VisitChance(_d, card), 1e-5f);
            card.Invited = true;
            Assert.AreEqual(0.6f, RegularsMechanic.VisitChance(_d, card), 1e-5f, "never above InviteMaxChance");
            _d.Regulars.InviteMaxChance = 0.9f;
            Assert.AreEqual(0.7f, RegularsMechanic.VisitChance(_d, card), 1e-5f);
        }

        [Test]
        public void Queue_InvitedRegular_ComesWithTheInvitation_WhichIsSpentInTheMorning()
        {
            _d.Regulars.VisitChance = 0f;
            _d.Regulars.InviteBonus = 1f;
            _d.Regulars.InviteMaxChance = 1f; // a sure visit only to test the plan; the validator keeps it below 1
            var card = GiveCard();
            card.Invited = true;
            var day = new DayState(40);

            _queue.OpenShift(day, NewPlace());

            Assert.AreSame(card, day.Queue.Single().Card);
            Assert.IsFalse(card.Invited, "the invitation was for today");
            var next = new DayState(40);
            _queue.OpenShift(next, NewPlace(2));
            Assert.AreEqual(0, next.Queue.Count, "without a new invitation the chance is back to VisitChance");
        }

        [Test]
        public void Queue_VisitChanceZero_RegularStaysAway()
        {
            _d.Regulars.VisitChance = 0f;
            GiveCard();
            var day = new DayState(40);

            _queue.OpenShift(day, NewPlace());

            Assert.AreEqual(0, day.Queue.Count);
            Assert.AreEqual(0, day.RegularsComing.Count);
        }

        [Test]
        public void Queue_RegularComesOncePerDay_AfterTheLineHasRoom()
        {
            _d.Regulars.VisitChance = 1f;
            _d.Queue.MaxLength = 1;
            var card = GiveCard();
            var day = new DayState(40);
            var place = NewPlace();
            _queue.Arrive(day, place); // the line is full

            _queue.OpenShift(day, place);
            Assert.IsTrue(day.Queue.All(g => g.Card == null), "no room: the regular waits outside");

            _queue.TakeToCounter(day, day.Queue[0]);
            day.TicksLeft--;
            _queue.Tick(day, place);
            Assert.AreSame(card, day.Queue.Single().Card);

            _queue.TakeToCounter(day, day.Queue[0]);
            for (var i = 0; i < 5; i++)
            {
                day.TicksLeft--;
                _queue.Tick(day, place);
            }

            Assert.AreEqual(0, day.Queue.Count, "a regular comes once a day");
        }

        [Test]
        public void Queue_StrangersAreNeverDrawnWithARegularsSprite()
        {
            GiveCard("A");
            var day = new DayState(40);
            var place = NewPlace();
            _d.Queue.MaxLength = 100;

            for (var i = 0; i < 50; i++) _queue.Arrive(day, place);

            Assert.IsTrue(day.Queue.All(g => g.Sprite == "B"));
        }

        [Test]
        public void Settle_RegularPerk_PlusMultiplierAndHype()
        {
            var card = FullCard();
            RegularsMechanic.Raise(_d, _state, card, new SeededRandom(1));
            var serving = new ServeMechanic(_d, _hype);
            var guest = new Guest(_d.Guests[0], _d.Menu[0], "A", 10, 1f, card);
            var drink = new DrinkInProgress(_d.Menu[0]);
            var place = NewPlace();
            place.Hype = 50f;

            Assert.IsTrue(serving.Settle(guest, drink, place));

            Assert.IsTrue(drink.Receipt.Lines.Any(l => l.Plus == 2f && l.Label.Contains("Ольга")));
            Assert.IsTrue(drink.Receipt.Lines.Any(l => l.Multiplier == 1.5f));
            Assert.AreEqual(50f + _d.Hype.Satisfied + 3f, place.Hype, 1e-4f);
        }

        [Test]
        public void Shop_CardGetsDearer_NeedsRoom_SlotGrowsTheCardFile()
        {
            var place = NewPlace();
            place.Wallet = 1000;
            var cardLot = new ShopLot { Kind = ShopLotKind.GuestCard, Price = 80, PriceStep = 40 };
            var slotLot = new ShopLot { Kind = ShopLotKind.CardFileSlot, Price = 120, PriceStep = 60 };
            _state.RegularsCap = 1;
            _d.Regulars.MaxCap = 2;

            var offer = new ShopOffer(new[] { cardLot, slotLot }.ToList());
            ShopMechanic.Buy(_d, _state, place, offer, 0);
            Assert.AreEqual(920, place.Wallet);
            Assert.AreEqual(1, _state.BlankCards);
            Assert.AreEqual(120, ShopMechanic.Price(cardLot, _state));

            var next = new ShopOffer(new[] { cardLot, slotLot }.ToList());
            Assert.IsFalse(ShopMechanic.CanBuy(_d, _state, place, next, 0), "the card file is full");
            ShopMechanic.Buy(_d, _state, place, next, 1);
            Assert.AreEqual(2, _state.RegularsCap);
            Assert.AreEqual(180, ShopMechanic.Price(slotLot, _state));
            var last = new ShopOffer(new[] { cardLot, slotLot }.ToList());
            Assert.IsTrue(ShopMechanic.CanBuy(_d, _state, place, last, 0));
            Assert.IsFalse(ShopMechanic.CanBuy(_d, _state, place, last, 1), "MaxCap reached");
        }

        [Test]
        public void BotChoice_IngredientsFirst_ThenACardWhenNoBlank()
        {
            var place = NewPlace();
            place.Wallet = 1000;
            place.Stock.Jars.Add(0);
            var offer = new ShopOffer(new[]
            {
                new ShopLot { Kind = ShopLotKind.GuestCard, Price = 10 },
                new ShopLot { Kind = ShopLotKind.CoffeeJar, Index = 0, Portions = 20, Price = 50 },
            }.ToList());

            Assert.AreEqual(1, ShopMechanic.BotChoice(_d, _state, place, offer));
            ShopMechanic.Buy(_d, _state, place, offer, 1);
            Assert.AreEqual(0, ShopMechanic.BotChoice(_d, _state, place, offer));
            ShopMechanic.Buy(_d, _state, place, offer, 0);
            Assert.AreEqual(ShopMechanic.Close, ShopMechanic.BotChoice(_d, _state, place, offer));
        }

        [Test]
        public void BotChoice_CardThatBreaksTheBuyoutPace_Skipped()
        {
            var place = NewPlace(); // buyout 100
            place.Day = _d.DaysPerWeek - 1;
            place.Wallet = 100;
            var offer = new ShopOffer(new[] { new ShopLot { Kind = ShopLotKind.GuestCard, Price = 30 } }.ToList());
            _state.BlankCards = 0;

            Assert.AreEqual(ShopMechanic.Close, ShopMechanic.BotChoice(_d, _state, place, offer),
                "a failed week rolls the card file back: buying every card regardless of the price starves the buyout");
        }
    }
}
