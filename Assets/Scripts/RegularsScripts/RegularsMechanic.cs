using System;
using System.Collections.Generic;
using System.Linq;
using QueueScripts;
using RecipeScripts;
using RunScripts;
using StationScripts;

namespace RegularsScripts
{
    /// <summary>What a serve did to the card of a regular.</summary>
    public enum CardEvent
    {
        None,
        Stamped,
        Full
    }

    /// <summary>
    /// Regular guests (Docs/GameDesign.md, «Постоянные гости»): cards in the card file, handing a card out, daily visits,
    /// stamps, levels and perks. Pure logic over RunState; the choices are ICardInput, the screen is ICardView.
    /// </summary>
    public static class RegularsMechanic
    {
        /// <summary>Cards in hand of guests plus blank cards, against the cap.</summary>
        public static bool HasRoom(RunState run) => run.Cards.Count + run.BlankCards < run.RegularsCap;

        /// <summary>A stranger whose person has no card yet (checked again right before the blank is spent) and a blank card.</summary>
        public static bool CanGiveCard(RunState run, Guest guest) =>
            guest.Card == null && run.BlankCards > 0 && !IsRegular(run, guest.Sprite);

        /// <summary>Sprites of the regulars: strangers are never drawn with them.</summary>
        public static bool IsRegular(RunState run, string sprite) => run.Cards.Any(c => c.Sprite == sprite);

        /// <summary>The guest becomes a regular: a blank card is spent, level 1 with its orders.</summary>
        public static GuestCardState GiveCard(RunDescription d, RunState run, Guest guest, IRandom random)
        {
            if (!CanGiveCard(run, guest)) throw new InvalidOperationException("No blank card or already a regular");
            run.BlankCards--;
            var card = new GuestCardState
            {
                Type = d.Guests.IndexOf(guest.Type),
                Sprite = guest.Sprite,
                Name = d.Regulars.Names.First(n => n.Sprite == guest.Sprite).Name,
                Level = 1,
            };
            DealOrders(d, run, card, random);
            run.Cards.Add(card);
            return card;
        }

        /// <summary>The orders of the card's level, drawn from the open recipes; none at the last level.</summary>
        private static void DealOrders(RunDescription d, RunState run, GuestCardState card, IRandom random)
        {
            card.Orders.Clear();
            card.Stamps = 0;
            if (card.Level >= d.Regulars.MaxLevel) return;
            for (var i = 0; i < d.Regulars.OrdersPerLevel[card.Level - 1]; i++) card.Orders.Add(RecipeMechanic.CardOrder(run, random));
        }

        /// <summary>What the regular orders: the next order on the card (known in advance), a random open one at the last level.</summary>
        public static DrinkRecipe NextOrder(RunDescription d, RunState run, GuestCardState card, IRandom random) =>
            card.Stamps < card.Orders.Count ? d.Menu[card.Orders[card.Stamps]] : d.Menu[RecipeMechanic.CardOrder(run, random)];

        /// <summary>Perks of the card's level: nothing at level 1, Level2 at 2, Level2 + Level3 at 3.</summary>
        public static RegularPerk Perk(RunDescription d, GuestCardState card)
        {
            var type = d.Guests[card.Type];
            var perk = new RegularPerk();
            if (card.Level >= 2) perk += type.Level2;
            if (card.Level >= 3) perk += type.Level3;
            return perk;
        }

        /// <summary>
        /// The morning: each regular comes today with VisitChance (plus perks, plus the invitation) and joins the line within
        /// ArriveWithin of the shift; an invited one may come a second time (InviteSecondVisitChance). Draws from the week random in card order, so the simulator and the game draw the same.
        /// </summary>
        public static void PlanDay(RunDescription d, RunState run, DayState day, IRandom random)
        {
            day.RegularsComing.Clear();
            var window = Math.Max(1, (int)(day.TicksLeft * d.Regulars.ArriveWithin));
            foreach (var card in run.Cards)
            {
                var comes = random.Value() < VisitChance(d, card);
                var after = random.Range(0, window);
                if (comes) day.RegularsComing.Add((card, day.TicksLeft - after));
                if (!card.Invited) continue;
                // an invited regular may come twice: the second visit waits until the first one has left the counter
                var twice = random.Value() < d.Regulars.InviteSecondVisitChance;
                var later = random.Range(0, window);
                if (comes && twice) day.RegularsComing.Add((card, day.TicksLeft - later));
                card.Invited = false; // the invitation was for today
            }
        }

        /// <summary>The chance to come tomorrow: VisitChance plus perks; an invitation adds InviteBonus up to InviteMaxChance.</summary>
        public static float VisitChance(RunDescription d, GuestCardState card) => VisitChance(d, card, card.Invited);

        public static float VisitChance(RunDescription d, GuestCardState card, bool invited)
        {
            var chance = d.Regulars.VisitChance + Perk(d, card).VisitChance;
            return invited ? Math.Min(chance + d.Regulars.InviteBonus, d.Regulars.InviteMaxChance) : chance;
        }

        public static int InvitesLeft(RunDescription d, DayState day) => d.Regulars.InvitesPerShift - day.InvitesUsed;

        /// <summary>A satisfied regular still in the card file, not invited yet, and invitations left this shift.</summary>
        public static bool CanInvite(RunDescription d, RunState run, DayState day, Guest guest, bool satisfied) =>
            satisfied && guest.Card != null && run.Cards.Contains(guest.Card) && !guest.Card.Invited && InvitesLeft(d, day) > 0;

        /// <summary>The regular is invited for tomorrow: a higher visit chance in the next morning plan.</summary>
        public static void Invite(RunDescription d, RunState run, DayState day, Guest guest)
        {
            if (!CanInvite(d, run, day, guest, true)) throw new InvalidOperationException("Cannot invite this guest");
            guest.Card.Invited = true;
            day.InvitesUsed++;
        }

        /// <summary>
        /// After a serve: a satisfied regular who got the order on the card gets a stamp; returns Full when the card is
        /// complete (the player chooses: raise the level or take the card). Adds the stamp line to the receipt.
        /// </summary>
        public static CardEvent Stamp(RunDescription d, Guest guest, DrinkInProgress drink, bool satisfied)
        {
            var card = guest.Card;
            if (card == null || card.Stamps >= card.Orders.Count) return CardEvent.None;
            if (!satisfied || !drink.IsAsOrdered || drink.Order != d.Menu[card.Orders[card.Stamps]]) return CardEvent.None;
            card.Stamps++;
            drink.Receipt.Lines.Add(ReceiptLine.Add($"Штамп {card.Name}: {card.Stamps}/{card.Orders.Count}", 0f));
            return card.IsFull ? CardEvent.Full : CardEvent.Stamped;
        }

        /// <summary>The full card goes up a level: the slot stays taken, new orders.</summary>
        public static void Raise(RunDescription d, RunState run, GuestCardState card, IRandom random)
        {
            if (!card.IsFull) throw new InvalidOperationException("The card is not full");
            card.Level++;
            DealOrders(d, run, card, random);
        }

        /// <summary>The full card is taken back: the slot is free, the guest is a stranger again.</summary>
        public static void Take(RunState run, GuestCardState card)
        {
            if (!card.IsFull) throw new InvalidOperationException("The card is not full");
            if (!run.Cards.Remove(card)) throw new InvalidOperationException("Not a card of this run");
        }

        /// <summary>Who is a regular, for the screens: "Имя · ур. 2 · 1/4".</summary>
        public static string Describe(GuestCardState card) =>
            (card.Orders.Count > 0 ? $"{card.Name} · ур. {card.Level} · {card.Stamps}/{card.Orders.Count}" : $"{card.Name} · ур. {card.Level}") +
            (card.Invited ? " · приглашение на завтра" : "");

        /// <summary>Regulars still to come today, for the debugger.</summary>
        public static IEnumerable<string> Coming(DayState day) => day.RegularsComing.Select(r => $"{r.Card.Name} @{r.ArriveAt}");
    }
}
