using System.Globalization;
using UnityEngine;

namespace StationScripts.SteamScripts
{
    /// <summary>Pure evaluation of the steamed milk: temperature and foam.</summary>
    public static class SteamMechanic
    {
        /// <summary>
        /// The pitcher of the cafe makes the milk easier: it heats slower by half of ease, the perfect temperature band and
        /// the good foam are wider by ease.
        /// </summary>
        public static SteamSettings Eased(SteamSettings s, float ease)
        {
            var e = s.Clone();
            e.HeatRateMin *= 1f - ease / 2f;
            e.HeatRateMax *= 1f - ease / 2f;
            var half = (s.PerfectMax - s.PerfectMin) * ease / 2f;
            e.PerfectMin -= half;
            e.PerfectMax += half;
            e.FoamPerfect *= 1f + ease;
            e.FoamWorst *= 1f + ease;
            return e;
        }

        /// <summary>Wand depth 0..1 from the pointer viewport y.</summary>
        public static float Depth(SteamSettings s, float viewportY) =>
            Mathf.InverseLerp(s.DepthLowY, s.DepthHighY, viewportY);

        public static float TempScore(SteamSettings s, float temp)
        {
            if (temp >= s.PerfectMin && temp <= s.PerfectMax) return 1f;
            if (temp >= s.OkMin && temp < s.PerfectMin)
                return Mathf.Lerp(s.MinTempShare, 1f, Mathf.InverseLerp(s.OkMin, s.PerfectMin, temp));
            if (temp > s.PerfectMax && temp <= s.OkMax)
                return Mathf.Lerp(1f, s.MinTempShare, Mathf.InverseLerp(s.PerfectMax, s.OkMax, temp));
            return s.MinTempShare;
        }

        public static float FoamShare(SteamSettings s, float foam)
        {
            var error = Mathf.Abs(foam - s.FoamTarget);
            if (error <= s.FoamPerfect) return 1f;
            return Mathf.Lerp(1f, s.MinFoamShare, Mathf.InverseLerp(s.FoamPerfect, s.FoamWorst, error));
        }

        public static bool IsCurdled(SteamSettings s, float temp) => temp >= s.CurdleTemp;

        public static StationResult Evaluate(SteamSettings s, float temp, float foam)
        {
            var result = new StationResult();
            var tempScore = TempScore(s, temp);
            var foamShare = FoamShare(s, foam);
            var error = Mathf.Abs(foam - s.FoamTarget);

            result.Lines.Add(ReceiptLine.Add("Молоко паром: " + temp.ToString("0", CultureInfo.InvariantCulture) + " °C",
                s.MaxPlus * tempScore * foamShare));

            if (IsCurdled(s, temp))
            {
                result.Lines.Add(ReceiptLine.Multiply("Молоко паром: свернулось", s.CurdledMultiplier));
                result.Tags.Add("Свернулось");
                result.Defect = DrinkDefect.CurdledMilk;
                result.Values[DrinkValues.MilkTexture] = 0f;
                return result;
            }

            result.Values[DrinkValues.MilkTexture] = tempScore * foamShare;
            if (IsSilky(s, temp, foam))
            {
                result.Lines.Add(ReceiptLine.Multiply("Молоко паром: шёлковая пена", s.PerfectMultiplier));
                result.Tags.Add("Шёлковая пена");
            }
            else if (error > 2f * s.FoamPerfect)
            {
                result.Tags.Add(foam > s.FoamTarget ? "Много пены" : "Мало пены");
            }

            return result;
        }

        public static SteamTexture Texture(SteamSettings s, float temp, float foam)
        {
            if (IsCurdled(s, temp)) return SteamTexture.Curdled;
            if (Mathf.Abs(foam - s.FoamTarget) <= 2f * s.FoamPerfect) return SteamTexture.Silky;
            return foam > s.FoamTarget ? SteamTexture.Bubbly : SteamTexture.Raw;
        }

        public static string ResultText(SteamSettings s, float temp, float foam)
        {
            var text = temp.ToString("0", CultureInfo.InvariantCulture) + " °C";
            if (IsCurdled(s, temp))
                return text + " · свернулось ×" + s.CurdledMultiplier.ToString("0.##", CultureInfo.InvariantCulture);

            var error = Mathf.Abs(foam - s.FoamTarget);
            var plus = s.MaxPlus * TempScore(s, temp) * FoamShare(s, foam);
            text += " +" + plus.ToString("0", CultureInfo.InvariantCulture);
            if (IsSilky(s, temp, foam))
                text += " · шёлковая пена ×" + s.PerfectMultiplier.ToString("0.##", CultureInfo.InvariantCulture);
            else if (error > 2f * s.FoamPerfect)
                text += foam > s.FoamTarget ? " · много пены" : " · мало пены";
            return text;
        }

        private static bool IsSilky(SteamSettings s, float temp, float foam) =>
            temp >= s.PerfectMin && temp <= s.PerfectMax && Mathf.Abs(foam - s.FoamTarget) <= s.FoamPerfect;
    }
}
