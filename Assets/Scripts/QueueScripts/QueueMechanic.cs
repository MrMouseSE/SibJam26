using System;
using System.Collections.Generic;
using DifficultyScripts;
using HypeScripts;
using RegularsScripts;
using RunScripts;
using StationScripts.AdditiveScripts;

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
            for (var i = 0; i < _run.Queue.GuestsAtOpen; i++) Arrive(day, place);
        }

        /// <summary>One tick for the line; returns the guests who left this tick.</summary>
        public List<Guest> Tick(DayState day, PlaceState place)
        {
            foreach (var guest in day.Queue)
            {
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
        /// the same regular waits until the first one is neither in the line nor at the counter.
        /// </summary>
        private void JoinRegulars(DayState day, PlaceState place)
        {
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
            day.Queue.Add(guest);
            return guest;
        }

        /// <summary>A stranger: a type by weight among people who are not regulars, an open recipe by weight.</summary>
        public Guest Arrive(DayState day, PlaceState place)
        {
            var state = _state();
            var free = new List<List<string>>();
            var sum = 0f;
            foreach (var t in _run.Guests)
            {
                var sprites = t.Sprites.FindAll(s => !RegularsMechanic.IsRegular(state, s));
                free.Add(sprites);
                if (sprites.Count > 0) sum += t.Weight;
            }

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
            day.Queue.Add(guest);
            return guest;
        }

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
