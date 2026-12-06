using UnityEngine;

namespace StationScripts.ExtractScripts
{
    /// <summary>Pure evaluation of the gauge value at the moment of release.</summary>
    public static class ExtractMechanic
    {
        public static StationResult Evaluate(ExtractSettings s, float v, float windowShare)
        {
            var result = new StationResult();
            var center = (s.PeakStart + s.PeakEnd) / 2f;
            var half = (s.PeakEnd - s.PeakStart) / 2f * windowShare;
            var peakStart = center - half;
            var peakEnd = center + half;
            if (v < peakStart)
            {
                result.Lines.Add(ReceiptLine.Add("Пролить: недоэкстракция", s.MaxPlus * s.UnderShare * v / peakStart));
            }
            else if (v <= peakEnd)
            {
                result.Lines.Add(ReceiptLine.Add("Пролить: ристретто", s.MaxPlus));
                result.Tags.Add("Ристретто");
            }
            else if (v < 1f)
            {
                var t = (v - peakEnd) / (1f - peakEnd);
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
