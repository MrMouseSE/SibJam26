using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using QueueScripts;
using RunScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;

namespace Tests.EditMode
{
    /// <summary>
    /// Audit 2026-12-15, plan task 17: the queue slot shows a regular's order — the one already formed, as the ticket names
    /// it — and hides a stranger's; it is read, never drawn.
    /// </summary>
    public class GuestInfoTests
    {
        private static readonly GuestTypeInfo Type = new() { Name = "Студент" };
        private static readonly PantrySettings Pantry = new();
        private static readonly AdditiveSettings Additives = new() { Items = { new AdditiveDescription { Name = "карамельный сироп" } } };
        private static readonly DrinkRecipe Latte = new() { Name = "Латте", Steps = new List<StationId> { StationId.Serve } };
        private static readonly DrinkRecipe Flat = new() { Name = "Флэт уайт", Steps = new List<StationId> { StationId.Serve } };

        private static string Label(Guest g) => GuestInfo.Of(g).Label(Additives, Pantry);

        [Test]
        public void AStranger_OrderHidden_UntilTheCounter()
        {
            var g = new Guest(Type, Latte, "s", 5, 21f) { Additive = 0, Milk = 1 };

            Assert.AreEqual("терпение 5\nждёт 21", Label(g));
            Assert.IsNull(GuestInfo.Of(g).Order);
        }

        [Test]
        public void ARegular_TheOrderOnTheSlot_IsTheTicketsName_WithTheMilk()
        {
            var card = new GuestCardState { Name = "Ника", Level = 2 };
            var g = new Guest(Type, Latte, "r", 7, 18f, card) { Additive = 0, Milk = 1 };

            var ticketTitle = AdditiveMechanic.OrderName(Additives, Latte, 0); // the first line of the ticket at the counter
            Assert.AreEqual($"★ Ника · ур. 2\n{ticketTitle} · молоко: овсяное\nтерпение 7\nждёт 18", Label(g));
        }

        [Test]
        public void TheLastLevel_AndASecondVisit_EachShowItsOwnOrder()
        {
            var card = new GuestCardState { Name = "Ника", Level = 3 }; // the last level: no orders left on the card
            var first = new Guest(Type, Latte, "r", 7, 18f, card);
            var second = new Guest(Type, Flat, "r", 7, 18f, card); // invited: a second visit, its order formed on arrival

            StringAssert.Contains("ур. 3\nЛатте\n", Label(first));
            StringAssert.Contains("ур. 3\nФлэт уайт\n", Label(second));
        }

        [Test]
        public void TheSlots_FollowTheLine_WhenAGuestLeaves()
        {
            var line = new List<Guest>
            {
                new(Type, Latte, "a", 1, 10f),
                new(Type, Flat, "b", 5, 10f, new GuestCardState { Name = "Ника", Level = 1 }),
            };
            var before = line.Select(Label).ToList();
            line.RemoveAt(0); // the first one ran out of patience

            Assert.AreEqual(before[1], Label(line[0]), "the regular moves up with their order");
            Assert.AreEqual(1, line.Count);
        }
    }
}
