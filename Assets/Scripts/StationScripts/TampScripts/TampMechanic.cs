using System.Globalization;
using UnityEngine;

namespace StationScripts.TampScripts
{
    /// <summary>Pure evaluation of the tamp: bubble tilt and pressure.</summary>
    public static class TampMechanic
    {
        /// <summary>
        /// The tamper of the cafe makes the tamp easier: the bubble swings and the pressure grows slower, a perfect puck and
        /// no channel forgive a bigger tilt. The green zone stays: it is drawn on the gauge art.
        /// </summary>
        public static TampSettings Eased(TampSettings s, float ease)
        {
            var e = s.Clone();
            e.SwingPeriod *= 1f + ease;
            e.PressureRateMin *= 1f - ease / 2f;
            e.PressureRateMax *= 1f - ease / 2f;
            e.PerfectEvenness = 1f - (1f - s.PerfectEvenness) * (1f + ease);
            e.ChannelEvenness *= 1f - ease;
            return e;
        }

        /// <summary>Bubble position -1..1 as a triangle wave of time.</summary>
        public static float Tilt(TampSettings s, float phase, float time)
        {
            var x = Mathf.Repeat(phase + time / s.SwingPeriod, 1f);
            return x < 0.5f ? -1f + 4f * x : 3f - 4f * x;
        }

        public static float PressureScore(TampSettings s, float pressure)
        {
            if (pressure < s.GreenStart) return Mathf.Lerp(s.MinPressureShare, 1f, pressure / s.GreenStart);
            if (pressure > s.GreenEnd)
                return Mathf.Lerp(1f, s.MinPressureShare, (pressure - s.GreenEnd) / (1f - s.GreenEnd));
            return 1f;
        }

        public static StationResult Evaluate(TampSettings s, float pressure, float tilt)
        {
            var result = new StationResult();
            var evenness = Evenness(tilt);
            var score = PressureScore(s, pressure);
            result.Values[DrinkValues.TampAccuracy] = score * evenness;

            result.Lines.Add(ReceiptLine.Add("Спрессовать: " + PressureLabel(s, pressure, false),
                s.MaxPlus * score * Mathf.Lerp(s.MinEvenShare, 1f, evenness)));

            if (IsPerfect(s, pressure, tilt))
            {
                result.Lines.Add(ReceiptLine.Multiply("Спрессовать: ровная таблетка", s.PerfectMultiplier));
                result.Tags.Add("Ровная таблетка");
            }

            if (IsChannel(s, tilt)) result.Tags.Add("Канал");
            return result;
        }

        public static bool IsChannel(TampSettings s, float tilt) => Evenness(tilt) < s.ChannelEvenness;

        public static string ResultText(TampSettings s, float pressure, float tilt)
        {
            var plus = s.MaxPlus * PressureScore(s, pressure) * Mathf.Lerp(s.MinEvenShare, 1f, Evenness(tilt));
            var text = PressureLabel(s, pressure, true) + " +" + plus.ToString("0", CultureInfo.InvariantCulture);
            if (IsPerfect(s, pressure, tilt))
                text += " · ровная таблетка ×" + s.PerfectMultiplier.ToString("0.##", CultureInfo.InvariantCulture);
            if (IsChannel(s, tilt)) text += " · канал";
            return text;
        }

        private static float Evenness(float tilt) => Mathf.Clamp01(1f - Mathf.Abs(tilt));

        private static bool IsPerfect(TampSettings s, float pressure, float tilt) =>
            pressure >= s.GreenStart && pressure <= s.GreenEnd && Evenness(tilt) >= s.PerfectEvenness;

        private static string PressureLabel(TampSettings s, float pressure, bool capital)
        {
            if (pressure < s.GreenStart) return capital ? "Недожал" : "недожал";
            if (pressure > s.GreenEnd) return capital ? "Пережал" : "пережал";
            return capital ? "Давление в норме" : "давление в норме";
        }
    }
}
