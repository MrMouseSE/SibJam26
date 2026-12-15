using System.Collections.Generic;
using RunScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;

namespace QueueScripts
{
    /// <summary>
    /// What anyone at the counter sees of a guest in the line (audit 2026-12-15, plan task 17): patience, expectation, the
    /// star of a regular and the order on the card. A stranger's order is hidden until they come to the counter. The
    /// player's slot and the bots read the same thing; the order shown is the one already formed, never a new draw.
    /// </summary>
    public readonly struct GuestInfo
    {
        public readonly int Patience;
        public readonly float Expectation;

        /// <summary>The regular's card; null for a stranger.</summary>
        public readonly GuestCardState Card;

        /// <summary>The known order (a regular's); null while hidden.</summary>
        public readonly DrinkRecipe Order;
        public readonly int Additive;
        public readonly int Milk;

        private GuestInfo(Guest g, bool orderKnown)
        {
            Patience = g.Patience;
            Expectation = g.Expectation;
            Card = g.Card;
            Order = orderKnown ? g.Order : null;
            Additive = orderKnown ? g.Additive : AdditiveMechanic.None;
            Milk = orderKnown ? g.Milk : PantryMechanic.AnyMilk;
        }

        /// <summary>The visible info: a regular's order is known (it is on the card), a stranger's is not.</summary>
        public static GuestInfo Of(Guest g) => new(g, g.Card != null);

        /// <summary>Everything, the hidden orders too: only for the comparison bot of the balance report.</summary>
        public static GuestInfo Oracle(Guest g) => new(g, true);

        public static List<GuestInfo> Of(IReadOnlyList<Guest> line)
        {
            var infos = new List<GuestInfo>(line.Count);
            foreach (var g in line) infos.Add(Of(g));
            return infos;
        }

        /// <summary>The order as the ticket names it, with the milk asked for: «Латте + сироп · молоко: овсяное».</summary>
        public static string OrderText(AdditiveSettings additives, PantrySettings pantry, DrinkRecipe order, int additive, int milk) =>
            AdditiveMechanic.OrderName(additives, order, additive) +
            (milk == PantryMechanic.AnyMilk ? string.Empty : $" · молоко: {pantry.Milks[milk].Name}");

        /// <summary>The label of the queue slot.</summary>
        public string Label(AdditiveSettings additives, PantrySettings pantry) =>
            (Card != null ? $"★ {Card.Name} · ур. {Card.Level}\n" : string.Empty) +
            (Order != null ? OrderText(additives, pantry, Order, Additive, Milk) + "\n" : string.Empty) +
            $"терпение {Patience}\nждёт {Expectation:0}";
    }
}
