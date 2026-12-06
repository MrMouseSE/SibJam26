using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace StationScripts.LatteArtScripts
{
    /// <summary>Pure rules of the latte art station: pattern paths, guide dots, quality and receipt.</summary>
    public static class LatteArtMechanic
    {
        private static readonly Vector2[] Heart =
        {
            new(0f, 0.35f), new(-0.3f, 0.55f), new(-0.55f, 0.3f), new(-0.4f, -0.05f), new(0f, -0.45f),
            new(0.4f, -0.05f), new(0.55f, 0.3f), new(0.3f, 0.55f), new(0f, 0.35f)
        };

        private static readonly Vector2[] Tulip =
        {
            new(-0.2f, 0.55f), new(0f, 0.65f), new(0.2f, 0.55f), new(0f, 0.35f), new(-0.35f, 0.25f),
            new(0f, 0.4f), new(0.35f, 0.25f), new(0f, 0f), new(-0.5f, -0.05f), new(0f, 0.1f),
            new(0.5f, -0.05f), new(0f, -0.3f), new(0f, -0.75f)
        };

        private static readonly Vector2[] Rosetta =
        {
            new(-0.35f, 0.5f), new(0.35f, 0.42f), new(-0.4f, 0.3f), new(0.4f, 0.2f), new(-0.42f, 0.08f),
            new(0.42f, -0.04f), new(-0.38f, -0.16f), new(0.38f, -0.28f), new(-0.3f, -0.4f), new(0.3f, -0.5f),
            new(0f, -0.62f), new(0f, 0.6f)
        };

        /// <summary>The pattern polyline in cup units, y up.</summary>
        public static IReadOnlyList<Vector2> Path(LattePattern p) => p switch
        {
            LattePattern.Heart => Heart,
            LattePattern.Tulip => Tulip,
            _ => Rosetta
        };

        /// <summary>Guide dots every DotSpacing along the path, including its first and last point.</summary>
        public static List<Vector2> Dots(LatteArtSettings s, LattePattern p)
        {
            var path = Path(p);
            var dots = new List<Vector2> { path[0] };
            var sinceLast = 0f;
            for (var i = 1; i < path.Count; i++)
            {
                var a = path[i - 1];
                var b = path[i];
                var length = Vector2.Distance(a, b);
                var at = s.DotSpacing - sinceLast;
                while (at <= length)
                {
                    dots.Add(Vector2.Lerp(a, b, at / length));
                    at += s.DotSpacing;
                }

                sinceLast = length - (at - s.DotSpacing);
            }

            if (Vector2.Distance(dots[dots.Count - 1], path[path.Count - 1]) > 1e-4f) dots.Add(path[path.Count - 1]);
            return dots;
        }

        /// <summary>Minimum distance from the point to the path segments.</summary>
        public static float DistanceToPath(LattePattern p, Vector2 point)
        {
            var path = Path(p);
            var best = float.MaxValue;
            for (var i = 1; i < path.Count; i++)
            {
                var a = path[i - 1];
                var ab = path[i] - a;
                var t = Mathf.Clamp01(Vector2.Dot(point - a, ab) / ab.sqrMagnitude);
                best = Mathf.Min(best, Vector2.Distance(point, a + ab * t));
            }

            return best;
        }

        public static float Multiplier(LatteArtSettings s, LattePattern p) => p switch
        {
            LattePattern.Heart => s.HeartMultiplier,
            LattePattern.Tulip => s.TulipMultiplier,
            _ => s.RosettaMultiplier
        };

        public static string Name(LattePattern p) => p switch
        {
            LattePattern.Heart => "сердце",
            LattePattern.Tulip => "тюльпан",
            _ => "розетта"
        };

        /// <summary>Coverage times accuracy times a share set by the milk texture.</summary>
        public static float Quality(LatteArtSettings s, float coverage, float meanDistance, float milkTexture)
        {
            var accuracy = Mathf.Clamp01(1f - meanDistance / s.Tolerance);
            return coverage * accuracy * Mathf.Lerp(s.MinTextureShare, 1f, milkTexture);
        }

        public static LatteTier Tier(LatteArtSettings s, float quality)
        {
            if (quality >= s.PerfectQuality) return LatteTier.Perfect;
            return quality >= s.OkQuality ? LatteTier.Ok : LatteTier.Bad;
        }

        public static StationResult Evaluate(LatteArtSettings s, LattePattern p, float coverage, float meanDistance,
            float milkTexture)
        {
            var q = Quality(s, coverage, meanDistance, milkTexture);
            var tier = Tier(s, q);
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"Латте-арт: {Name(p)}", s.MaxPlus * q));
            if (tier != LatteTier.Bad) result.Tags.Add("Эстетика");
            if (tier == LatteTier.Perfect)
                result.Lines.Add(ReceiptLine.Multiply($"Латте-арт: {Name(p)} идеально", Multiplier(s, p)));
            return result;
        }

        public static string ResultText(LatteArtSettings s, LattePattern p, float coverage, float meanDistance,
            float milkTexture)
        {
            var q = Quality(s, coverage, meanDistance, milkTexture);
            var tier = Tier(s, q);
            var name = Name(p);
            var text = char.ToUpperInvariant(name[0]) + name.Substring(1);
            if (tier == LatteTier.Bad) text += " криво";
            if (tier == LatteTier.Perfect) text += " идеально";
            text += " +" + (s.MaxPlus * q).ToString("0", CultureInfo.InvariantCulture);
            if (tier == LatteTier.Perfect)
                text += " ×" + Multiplier(s, p).ToString("0.##", CultureInfo.InvariantCulture);
            return text;
        }
    }
}
