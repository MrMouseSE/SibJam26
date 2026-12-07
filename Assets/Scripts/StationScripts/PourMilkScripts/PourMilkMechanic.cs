using System.Globalization;
using UnityEngine;

namespace StationScripts.PourMilkScripts
{
    /// <summary>Pure rules of pouring the milk: how close the fill is to the green band.</summary>
    public static class PourMilkMechanic
    {
        /// <summary>1 inside the band [x, y], falling to 0 at Falloff away from it.</summary>
        public static float Score(PourMilkSettings s, float fill, Vector2 target)
        {
            if (fill >= target.x && fill <= target.y) return 1f;
            var distance = fill < target.x ? target.x - fill : fill - target.y;
            return Mathf.Clamp01(1f - distance / s.Falloff);
        }

        public static bool IsSpilled(float fill) => fill >= 1f;

        public static StationResult Evaluate(PourMilkSettings s, float fill, Vector2 target, float milkTexture)
        {
            var result = new StationResult();
            if (IsSpilled(fill))
            {
                result.Lines.Add(ReceiptLine.Multiply("Влить молоко: перелил", s.SpillMultiplier));
                result.Tags.Add("Перелил");
                return result;
            }

            var score = Score(s, fill, target);
            var plus = Mathf.Round(s.MaxPlus * score * Mathf.Lerp(s.MinTextureShare, 1f, milkTexture));
            var word = score >= 1f ? "ровно" : fill < target.x ? "мало" : "много";
            result.Lines.Add(ReceiptLine.Add("Влить молоко: " + word, plus));
            if (score >= 1f) result.Tags.Add("Ровный налив");
            return result;
        }

        public static string ResultText(PourMilkSettings s, float fill, Vector2 target)
        {
            if (IsSpilled(fill)) return "Налито " + (fill * 100f).ToString("0", CultureInfo.InvariantCulture) + " % — перелил";
            var text = "Налито " + (fill * 100f).ToString("0", CultureInfo.InvariantCulture) + " % — ";
            if (Score(s, fill, target) >= 1f) return text + "ровно";
            return text + (fill < target.x ? "мало" : "много");
        }
    }
}
