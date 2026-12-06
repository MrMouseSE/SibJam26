using System;
using System.Collections.Generic;
using HypeScripts;
using RunScripts;

namespace QueueScripts
{
    /// <summary>The line: arrivals by hype, waiting, leaving, taking a guest to the counter.</summary>
    public class QueueMechanic
    {
        private readonly RunDescription _run;
        private readonly HypeMechanic _hype;

        public QueueMechanic(RunDescription run, HypeMechanic hype)
        {
            _run = run;
            _hype = hype;
        }

        public void OpenShift(DayState day, PlaceState place)
        {
            for (var i = 0; i < _run.Queue.GuestsAtOpen; i++) Arrive(day, place);
        }

        /// <summary>One tick for the line; returns the guests who left this tick.</summary>
        public List<Guest> Tick(DayState day, PlaceState place)
        {
            foreach (var guest in day.Queue)
            {
                guest.Patience--;
                guest.Expectation += _run.Queue.ExpectationPerTick;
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

            var rate = _hype.Band(place.Hype).ArrivalsPerTick;
            var whole = (int)rate;
            var n = whole + (place.Random.Value() < rate - whole ? 1 : 0);
            while (n-- > 0 && day.Queue.Count < _run.Queue.MaxLength) Arrive(day, place);

            _hype.OnTick(place, day.Queue.Count);
            return left;
        }

        public Guest Arrive(DayState day, PlaceState place)
        {
            var sum = 0f;
            foreach (var t in _run.Guests) sum += t.Weight;
            var r = place.Random.Value() * sum;
            var type = _run.Guests[_run.Guests.Count - 1];
            foreach (var t in _run.Guests)
            {
                if (r < t.Weight)
                {
                    type = t;
                    break;
                }

                r -= t.Weight;
            }

            var order = _run.Menu[place.Random.Range(0, _run.Menu.Count)];
            var sprite = type.Sprites[place.Random.Range(0, type.Sprites.Count)];
            var expectation = _hype.Band(place.Hype).StartExpectation + type.ExpectationBonus;
            var guest = new Guest(type, order, sprite, type.Patience, expectation);
            day.Queue.Add(guest);
            return guest;
        }

        public void TakeToCounter(DayState day, Guest guest)
        {
            if (!day.Queue.Remove(guest)) throw new InvalidOperationException("Guest is not in the line");
        }
    }
}
