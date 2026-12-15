using UnityEngine;

namespace StationScripts.ExtractScripts
{
    /// <summary>Pure evaluation of the gauge value at the moment of release.</summary>
    public static class ExtractMechanic
    {
        /// <summary>
        /// The machine of the cafe makes the shot easier: the needle fills slower by half of ease, the green zone is wider
        /// by ease, and a bad grind or tamp narrows it less.
        /// </summary>
        public static ExtractSettings Eased(ExtractSettings s, float ease)
        {
            var e = s.Clone();
            e.FillSpeedMin *= 1f - ease / 2f;
            e.FillSpeedMax *= 1f - ease / 2f;
            var half = (s.PeakEnd - s.PeakStart) * ease / 2f;
            e.PeakStart -= half;
            e.PeakEnd += half;
            e.MinWindowShare += (1f - s.MinWindowShare) * ease;
            return e;
        }

        /// <summary>The drink's own shot: the green zone moved by DrinkRecipe.ShotShift (ristretto earlier, lungo later), on a copy.</summary>
        public static ExtractSettings ForRecipe(ExtractSettings s, DrinkRecipe recipe)
        {
            var r = s.Clone();
            r.PeakStart += recipe.ShotShift;
            r.PeakEnd += recipe.ShotShift;
            return r;
        }

        /// <summary>
        /// The quality of the previous steps: a bad grind or tamp shrinks the green zone down to MinWindowShare of its width.
        /// The game and the balance simulator both take it from here.
        /// </summary>
        public static float WindowShare(ExtractSettings s, float grindAccuracy, float tampAccuracy, float doseAccuracy) =>
            Mathf.Lerp(s.MinWindowShare, 1f, grindAccuracy * tampAccuracy * doseAccuracy);

        /// <summary>
        /// The shot as the game and the simulator judge it: an empty basket (below EmptyShotDose grams) is an empty shot
        /// whatever the gauge says; otherwise Evaluate.
        /// </summary>
        public static StationResult Shot(ExtractSettings s, float v, float windowShare, float dose)
        {
            if (dose >= s.EmptyShotDose) return Evaluate(s, v, windowShare);
            var result = new StationResult { Defect = DrinkDefect.EmptyShot };
            result.Lines.Add(ReceiptLine.Multiply("Пролить: пустой шот", s.BurntMultiplier));
            result.Tags.Add(BurntTag);
            return result;
        }

        /// <summary>
        /// The zone bounds of the gauge, the only place they are computed: the view draws them, Evaluate judges by them.
        /// s is already eased by the equipment and the difficulty (Eased).
        /// </summary>
        public static ExtractZones Zones(ExtractSettings s, float windowShare)
        {
            var center = (s.PeakStart + s.PeakEnd) / 2f;
            var half = (s.PeakEnd - s.PeakStart) / 2f * windowShare;
            return new ExtractZones(center - half, center + half, s.WarningStart);
        }

        public static ExtractZone ZoneOf(ExtractZones z, float v) =>
            v < z.PeakStart ? ExtractZone.Under
            : v <= z.PeakEnd ? ExtractZone.Peak
            : v < z.WarningStart ? ExtractZone.Over
            : v < ExtractZones.Burnt ? ExtractZone.Warning
            : ExtractZone.Burnt;

        public static StationResult Evaluate(ExtractSettings s, float v, float windowShare)
        {
            var result = new StationResult();
            var z = Zones(s, windowShare);
            switch (ZoneOf(z, v))
            {
                case ExtractZone.Under:
                    result.Lines.Add(ReceiptLine.Add("Пролить: недоэкстракция", s.MaxPlus * s.UnderShare * v / z.PeakStart));
                    break;
                case ExtractZone.Peak:
                    result.Lines.Add(ReceiptLine.Add("Пролить: в норме", s.MaxPlus));
                    result.Tags.Add(PeakTag);
                    break;
                case ExtractZone.Over:
                case ExtractZone.Warning: // the warning is a hint on the gauge, the shot is not burnt until 1
                    var t = (v - z.PeakEnd) / (ExtractZones.Burnt - z.PeakEnd);
                    result.Lines.Add(ReceiptLine.Add("Пролить: переэкстракция",
                        s.MaxPlus * Mathf.Lerp(s.OverStartShare, s.OverEndShare, t)));
                    break;
                default:
                    result.Lines.Add(ReceiptLine.Multiply("Пролить: брак", s.BurntMultiplier));
                    result.Tags.Add(BurntTag);
                    result.Defect = DrinkDefect.BurntShot;
                    break;
            }

            return result;
        }

        /// <summary>Tag of a shot in the green zone: the same for every recipe (not «ристретто»).</summary>
        public const string PeakTag = "В норме";
        public const string BurntTag = "Брак";

        /// <summary>The text on the gauge after release: the receipt line's own label and number («Пролив: в норме +8»).</summary>
        public static string ResultText(StationResult result)
        {
            var line = result.Lines[0];
            var text = "Пролив: " + line.Label.Substring(line.Label.IndexOf(": ", System.StringComparison.Ordinal) + 2);
            if (line.Plus > 0f) text += " +" + line.Plus.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
            if (line.Multiplier != 1f) text += " ×" + line.Multiplier.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            return text;
        }
    }

    public enum ExtractZone { Under, Peak, Over, Warning, Burnt }

    /// <summary>Gauge bounds 0..1: green zone PeakStart..PeakEnd, warning WarningStart..Burnt, burnt at Burnt.</summary>
    public readonly struct ExtractZones
    {
        public const float Burnt = 1f;
        public readonly float PeakStart;
        public readonly float PeakEnd;
        public readonly float WarningStart;

        public ExtractZones(float peakStart, float peakEnd, float warningStart)
        {
            PeakStart = peakStart;
            PeakEnd = peakEnd;
            WarningStart = warningStart;
        }
    }
}
