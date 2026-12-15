using System;
using System.Collections.Generic;
using DifficultyScripts;
using HypeScripts;
using RegularsScripts;
using RunScripts;
using StationScripts.AdditiveScripts;
using StationScripts.PantryScripts;
using TutorialScripts;

namespace QueueScripts
{
    /// <summary>The line: arrivals by hype, regulars on their day, waiting, leaving, taking a guest to the counter.</summary>
    public class QueueMechanic
    {
        private readonly RunDescription _run;
        private readonly HypeMechanic _hype;
        private readonly Func<RunState> _state;

        public QueueMechanic(RunDescription run, HypeMechanic hype, Func<RunState> state)
        {
            _run = run;
            _hype = hype;
            _state = state;
        }

        /// <summary>The morning: which regulars come today, then the first strangers.</summary>
        public void OpenShift(DayState day, PlaceState place)
        {
            RegularsMechanic.PlanDay(_run, _state(), day, place.Random);
            JoinRegulars(day, place);
            if (TutorialMechanic.IsTutorialDay(_run.Tutorial, _state(), place)) // a playtest scenario: lesson guests first
            {
                day.Lessons.AddRange(_run.Tutorial.Lessons);
                NextLesson(day);
                return;
            }

            for (var i = 0; i < _run.Queue.GuestsAtOpen; i++) Arrive(day, place);
        }

        private void NextLesson(DayState day) =>
            TutorialMechanic.NextGuest(_run.Tutorial, day, _run.Menu, _run.Guests[0], _run.Pantry);

        /// <summary>
        /// One tick of the shift, the game and the simulator alike: the clock goes on and the line waits (Tick). After
        /// closing time (follow-up audit 2026-12-15 § 22) the ticks of the last order — and of an invitation or a card — pass
        /// the line by: nobody arrives or leaves and the hype stays; false then. left: the guests who left this tick.
        /// </summary>
        public bool PassTick(ActionClock clock, PlaceState place, out int left)
        {
            left = 0;
            if (clock.IsShiftOver) return false;
            clock.Spend(1);
            left = Tick(clock.Day, place).Count;
            clock.Day.GuestsLeft += left;
            return true;
        }

        /// <summary>
        /// Closing time, once after the last order: the guests still in line go home without a hype penalty (they were not
        /// kept waiting past the sign); the regulars yet to come do not come. Returns how many were sent home.
        /// </summary>
        public int Close(DayState day)
        {
            var sent = day.Queue.Count;
            day.SentHome += sent;
            day.Queue.Clear();
            day.RegularsComing.Clear();
            return sent;
        }

        /// <summary>One tick for the line; returns the guests who left this tick.</summary>
        public List<Guest> Tick(DayState day, PlaceState place)
        {
            foreach (var guest in day.Queue)
            {
                if (guest.Lesson != null) continue; // a lesson guest waits as long as the lesson takes
                guest.Patience--;
                if (guest.Card == null) guest.Expectation += _run.Queue.ExpectationPerTick; // a regular does not grow impatient
            }

            var left = new List<Guest>();
            foreach (var guest in day.Queue)
            {
                if (guest.Patience <= 0) left.Add(guest);
            }

            foreach (var guest in left)
            {
                day.Queue.Remove(guest);
                _hype.OnGuestLeft(place);
            }

            if (TutorialMechanic.InLesson(day)) // the tutorial: the next lesson guest, no strangers, no random drawn
            {
                NextLesson(day);
                _hype.OnTick(place, day.Queue.Count);
                return left;
            }

            var rate = _hype.Band(place.Hype).ArrivalsPerTick * place.Difficulty.GuestFlow;
            var whole = (int)rate;
            var n = whole + (place.Random.Value() < rate - whole ? 1 : 0);
            JoinRegulars(day, place);
            while (n-- > 0 && day.Queue.Count < _run.Queue.MaxLength) Arrive(day, place);

            _hype.OnTick(place, day.Queue.Count);
            return left;
        }

        /// <summary>
        /// Regulars whose time has come join the line while there is room; the rest wait for the next tick. A second visit of
        /// the same regular waits until the first one is neither in the line nor at the counter. A visit of a card taken
        /// back meanwhile is dropped (Audit 2026-12-15 § 7); a raised card comes with its new level and order.
        /// </summary>
        private void JoinRegulars(DayState day, PlaceState place)
        {
            var state = _state();
            day.RegularsComing.RemoveAll(r => !state.Cards.Contains(r.Card));
            for (var i = 0; i < day.RegularsComing.Count && day.Queue.Count < _run.Queue.MaxLength;)
            {
                var (card, arriveAt) = day.RegularsComing[i];
                if (day.TicksLeft > arriveAt || day.Queue.Exists(g => g.Card == card) || day.AtCounter?.Card == card)
                {
                    i++;
                    continue;
                }

                day.RegularsComing.RemoveAt(i);
                ArriveRegular(day, place, card);
            }
        }

        /// <summary>A regular: the order on the card, patience and expectation with the perks of the level.</summary>
        public Guest ArriveRegular(DayState day, PlaceState place, GuestCardState card)
        {
            var type = _run.Guests[card.Type];
            var perk = RegularsMechanic.Perk(_run, card);
            var order = RegularsMechanic.NextOrder(_run, _state(), card, place.Random);
            var expectation = _hype.Band(place.Hype).StartExpectation * place.Difficulty.Expectation + type.ExpectationBonus + perk.Expectation;
            var patience = DifficultyMechanic.Patience(type.Patience, place.Difficulty) + perk.Patience;
            var guest = new Guest(type, order, card.Sprite, patience, expectation, card)
            {
                Additive = AdditiveMechanic.Order(_run.Additives, type.AdditiveChance, place.Random)
            };
            guest.Milk = PantryMechanic.OrderMilk(_run.Pantry, type.MilkChance, order, place.Random); // after the additive: its draws stay
            day.Queue.Add(guest);
            return guest;
        }

        /// <summary>
        /// A stranger: a type by weight among the people who are free — not regulars, not in the line, not at the counter
        /// (one person is never in the cafe twice, Audit 2026-12-15 § 6) — and an open recipe by weight. Null when nobody
        /// is free: the arrival waits (no random is drawn).
        /// </summary>
        public Guest Arrive(DayState day, PlaceState place)
        {
            var state = _state();
            var free = new List<List<string>>();
            var sum = 0f;
            foreach (var t in _run.Guests)
            {
                var sprites = t.Sprites.FindAll(s => !RegularsMechanic.IsRegular(state, s) && !IsInCafe(day, s));
                free.Add(sprites);
                if (sprites.Count > 0) sum += t.Weight;
            }

            if (sum <= 0f) return null;
            var r = place.Random.Value() * sum;
            var index = -1;
            for (var i = 0; i < _run.Guests.Count; i++)
            {
                if (free[i].Count == 0) continue;
                index = i;
                if (r < _run.Guests[i].Weight) break;
                r -= _run.Guests[i].Weight;
            }

            var type = _run.Guests[index];
            var order = RecipeScripts.RecipeMechanic.Order(_run, state, place.PlaceIndex, place.Random);
            var sprite = free[index][place.Random.Range(0, free[index].Count)];
            var expectation = _hype.Band(place.Hype).StartExpectation * place.Difficulty.Expectation + type.ExpectationBonus;
            var guest = new Guest(type, order, sprite, DifficultyMechanic.Patience(type.Patience, place.Difficulty), expectation)
            {
                Additive = AdditiveMechanic.Order(_run.Additives, type.AdditiveChance, place.Random)
            };
            guest.Milk = PantryMechanic.OrderMilk(_run.Pantry, type.MilkChance, order, place.Random); // after the additive: its draws stay
            day.Queue.Add(guest);
            return guest;
        }

        /// <summary>This person is in the line or at the counter now.</summary>
        public static bool IsInCafe(DayState day, string sprite) =>
            day.Queue.Exists(g => g.Sprite == sprite) || day.AtCounter?.Sprite == sprite;

        public void TakeToCounter(DayState day, Guest guest)
        {
            if (!day.Queue.Remove(guest)) throw new InvalidOperationException("Guest is not in the line");
            day.AtCounter = guest;
        }

        /// <summary>The guest at the counter has gone (served or refused): the counter is free.</summary>
        public void LeaveCounter(DayState day)
        {
            if (day.AtCounter == null) throw new InvalidOperationException("Nobody is at the counter");
            day.AtCounter = null;
        }
    }
}
