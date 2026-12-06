using UnityEngine;

namespace StationScripts.ExtractScripts
{
    /// <summary>Pure evaluation of the gauge value at the moment of release.</summary>
    public static class ExtractMechanic
    {
        public static StationResult Evaluate(ExtractSettings s, float v)
        {
            var result = new StationResult();
            if (v < s.PeakStart)
            {
                result.Lines.Add(ReceiptLine.Add("Пролить: недоэкстракция", s.MaxPlus * s.UnderShare * v / s.PeakStart));
            }
            else if (v <= s.PeakEnd)
            {
                result.Lines.Add(ReceiptLine.Add("Пролить: ристретто", s.MaxPlus));
                result.Tags.Add("Ристретто");
            }
            else if (v < 1f)
            {
                var t = (v - s.PeakEnd) / (1f - s.PeakEnd);
                result.Lines.Add(ReceiptLine.Add("Пролить: переэкстракция",
                    s.MaxPlus * Mathf.Lerp(s.OverStartShare, s.OverEndShare, t)));
            }
            else
            {
                result.Lines.Add(ReceiptLine.Multiply("Пролить: брак", s.BurntMultiplier));
                result.Tags.Add("Брак");
            }

            return result;
        }
    }
}
