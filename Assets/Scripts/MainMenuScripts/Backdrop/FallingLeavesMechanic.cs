using System;
using UnityEngine;

namespace MainMenuScripts.Backdrop
{
    /// <summary>All values in backdrop image pixels (origin top-left, y down) and seconds.</summary>
    [Serializable]
    public class FallingLeavesSettings
    {
        [Tooltip("Where leaves appear: lower part of the tree crown")]
        public Rect SpawnRect;
        [Tooltip("Leaves fade out between these y and disappear after the second one")]
        public Vector2 FadeY;
        public Vector2 IntervalSeconds = new(6f, 16f);
        public Vector2 FallSpeed = new(55f, 85f);
        [Tooltip("Sideways drift, px/s. Keep it >= 0 so leaves do not cross the window frame on the left")]
        public Vector2 Drift = new(0f, 25f);
        public Vector2 SwayAmplitude = new(25f, 55f);
        public Vector2 SwayFrequency = new(1.4f, 2.4f);
        public Vector2 TumbleFps = new(12f, 18f);
        public float FadeInSeconds = 0.4f;
    }

    public struct FallingLeaf
    {
        public Vector2 Start;
        public float StartTime;
        public float FallSpeed;
        public float Drift;
        public float SwayAmplitude;
        public float SwayFrequency;
        public float SwayPhase;
        public float TumbleFps;
        public int Kind;
    }

    /// <summary>When the next leaf falls and where a falling leaf is.</summary>
    public class FallingLeavesMechanic
    {
        private readonly FallingLeavesSettings _settings;
        private readonly int _kinds;
        private readonly System.Random _random;
        private float _nextSpawn;

        public FallingLeavesMechanic(FallingLeavesSettings settings, int kinds, System.Random random, float now)
        {
            _settings = settings;
            _kinds = kinds;
            _random = random;
            _nextSpawn = now + Range(settings.IntervalSeconds);
        }

        public float NextSpawn => _nextSpawn;

        /// <summary>True once per interval; schedules the next spawn.</summary>
        public bool TrySpawn(float now, out FallingLeaf leaf)
        {
            leaf = default;
            if (now < _nextSpawn) return false;

            _nextSpawn = now + Range(_settings.IntervalSeconds);
            var rect = _settings.SpawnRect;
            leaf = new FallingLeaf
            {
                Start = new Vector2(Mathf.Lerp(rect.xMin, rect.xMax, Next()), Mathf.Lerp(rect.yMin, rect.yMax, Next())),
                StartTime = now,
                FallSpeed = Range(_settings.FallSpeed),
                Drift = Range(_settings.Drift),
                SwayAmplitude = Range(_settings.SwayAmplitude),
                SwayFrequency = Range(_settings.SwayFrequency),
                SwayPhase = Next() * Mathf.PI * 2f,
                TumbleFps = Range(_settings.TumbleFps),
                Kind = _random.Next(_kinds),
            };
            return true;
        }

        public static Vector2 Position(in FallingLeaf leaf, float now)
        {
            float t = now - leaf.StartTime;
            return new Vector2(
                leaf.Start.x + leaf.Drift * t + leaf.SwayAmplitude * Mathf.Sin(leaf.SwayFrequency * t + leaf.SwayPhase),
                leaf.Start.y + leaf.FallSpeed * t);
        }

        public float Alpha(in FallingLeaf leaf, float now)
        {
            float fadeIn = Mathf.Clamp01((now - leaf.StartTime) / _settings.FadeInSeconds);
            float y = Position(leaf, now).y;
            float fadeOut = 1f - Mathf.Clamp01((y - _settings.FadeY.x) / (_settings.FadeY.y - _settings.FadeY.x));
            return fadeIn * fadeOut;
        }

        public bool IsFinished(in FallingLeaf leaf, float now)
        {
            return Position(leaf, now).y >= _settings.FadeY.y;
        }

        private float Next() => (float)_random.NextDouble();
        private float Range(Vector2 range) => Mathf.Lerp(range.x, range.y, Next());
    }
}
