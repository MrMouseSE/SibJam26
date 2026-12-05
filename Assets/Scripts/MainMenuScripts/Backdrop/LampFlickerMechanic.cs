using System;
using UnityEngine;

namespace MainMenuScripts.Backdrop
{
    [Serializable]
    public class FlickerPattern
    {
        public string Name;
        public float Weight = 1f;
        [Tooltip("Lamp glow intensity (alpha) over time, seconds from the start of the flicker")]
        public AnimationCurve Intensity;

        public float Duration => Intensity.keys[Intensity.length - 1].time;
    }

    /// <summary>Lamp glow intensity over time: 1 most of the time, a random weighted pattern
    /// after a random pause from IntervalSeconds.</summary>
    public class LampFlickerMechanic
    {
        private readonly FlickerPattern[] _patterns;
        private readonly Vector2 _intervalSeconds;
        private readonly System.Random _random;

        private FlickerPattern _current;
        private float _currentStart;
        private float _nextStart;

        public LampFlickerMechanic(FlickerPattern[] patterns, Vector2 intervalSeconds, System.Random random, float now)
        {
            _patterns = patterns;
            _intervalSeconds = intervalSeconds;
            _random = random;
            ScheduleNext(now);
        }

        public float NextStart => _nextStart;
        public FlickerPattern Current => _current;

        public float Evaluate(float now)
        {
            if (_current != null)
            {
                float t = now - _currentStart;
                if (t < _current.Duration) return _current.Intensity.Evaluate(t);
                _current = null;
                ScheduleNext(now);
            }

            if (now < _nextStart) return 1f;

            _current = Pick();
            _currentStart = now;
            return _current.Intensity.Evaluate(0f);
        }

        private void ScheduleNext(float now)
        {
            _nextStart = now + Mathf.Lerp(_intervalSeconds.x, _intervalSeconds.y, (float)_random.NextDouble());
        }

        private FlickerPattern Pick()
        {
            float total = 0f;
            foreach (var pattern in _patterns) total += pattern.Weight;

            float roll = (float)_random.NextDouble() * total;
            foreach (var pattern in _patterns)
            {
                roll -= pattern.Weight;
                if (roll < 0f) return pattern;
            }
            return _patterns[_patterns.Length - 1];
        }
    }
}
