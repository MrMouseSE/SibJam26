using RunScripts;
using UnityEngine;

namespace HypeScripts
{
    /// <summary>Hype of the cafe: band lookup and every hype change (always clamped to 0..100).</summary>
    public class HypeMechanic
    {
        private readonly HypeSettings _settings;

        public HypeMechanic(HypeSettings settings)
        {
            _settings = settings;
        }

        /// <summary>The last band with MinHype at most hype.</summary>
        public HypeBand Band(float hype)
        {
            var result = _settings.Bands[0];
            foreach (var band in _settings.Bands)
            {
                if (band.MinHype <= hype) result = band;
            }

            return result;
        }

        public void OnTick(PlaceState place, int queueLength)
        {
            if (queueLength == 0) place.Hype += _settings.EmptyHallPerTick;
            else place.Hype += Mathf.Max(0, queueLength - _settings.FreeQueue) * _settings.QueueAdPerGuest;
            place.Hype = Mathf.Clamp(place.Hype, 0f, 100f);
        }

        public void OnServed(PlaceState place, bool satisfied)
        {
            place.Hype += satisfied ? _settings.Satisfied : _settings.Disappointed;
            place.Hype = Mathf.Clamp(place.Hype, 0f, 100f);
        }

        /// <summary>A bonus (a regular's perk), clamped like every change.</summary>
        public void Add(PlaceState place, float amount)
        {
            place.Hype = Mathf.Clamp(place.Hype + amount, 0f, 100f);
        }

        public void OnRefused(PlaceState place)
        {
            place.Hype = Mathf.Clamp(place.Hype + _settings.Refused, 0f, 100f);
        }

        public void OnGuestLeft(PlaceState place)
        {
            if (Band(place.Hype).LeaveCrashes) place.Hype = Mathf.Min(place.Hype, _settings.CrashTo);
            else place.Hype += _settings.GuestLeft;
            place.Hype = Mathf.Clamp(place.Hype, 0f, 100f);
        }
    }
}
