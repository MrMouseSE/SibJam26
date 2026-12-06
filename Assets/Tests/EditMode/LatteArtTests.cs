using NUnit.Framework;
using StationScripts;
using StationScripts.LatteArtScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class LatteArtTests
    {
        [Test]
        public void Dots_StartAndEndAtPathEnds_WithSpacing()
        {
            var s = new LatteArtSettings();
            foreach (LattePattern p in System.Enum.GetValues(typeof(LattePattern)))
            {
                var path = LatteArtMechanic.Path(p);
                var dots = LatteArtMechanic.Dots(s, p);

                Assert.AreEqual(0f, Vector2.Distance(dots[0], path[0]), 1e-4f);
                Assert.AreEqual(0f, Vector2.Distance(dots[dots.Count - 1], path[path.Count - 1]), 1e-4f);
                for (var i = 1; i < dots.Count - 1; i++)
                    Assert.LessOrEqual(Vector2.Distance(dots[i - 1], dots[i]), s.DotSpacing + 1e-4f);
            }
        }

        [Test]
        public void DistanceToPath_OnVertexIsZero_OffPathPositive()
        {
            var path = LatteArtMechanic.Path(LattePattern.Heart);

            Assert.AreEqual(0f, LatteArtMechanic.DistanceToPath(LattePattern.Heart, path[3]), 1e-4f);
            Assert.AreEqual(0.5f, LatteArtMechanic.DistanceToPath(LattePattern.Rosetta, new Vector2(0f, 1.1f)), 1e-4f);
        }

        [Test]
        public void Quality_AndTier_Thresholds()
        {
            var s = new LatteArtSettings();

            Assert.AreEqual(1f, LatteArtMechanic.Quality(s, 1f, 0f, 1f), 1e-4f);
            Assert.AreEqual(0f, LatteArtMechanic.Quality(s, 1f, s.Tolerance, 1f), 1e-4f);
            Assert.AreEqual(LatteTier.Perfect, LatteArtMechanic.Tier(s, s.PerfectQuality));
            Assert.AreEqual(LatteTier.Ok, LatteArtMechanic.Tier(s, s.PerfectQuality - 0.01f));
            Assert.AreEqual(LatteTier.Ok, LatteArtMechanic.Tier(s, s.OkQuality));
            Assert.AreEqual(LatteTier.Bad, LatteArtMechanic.Tier(s, s.OkQuality - 0.01f));
        }

        [Test]
        public void Quality_ZeroMilkTexture_ScalesByMinTextureShare()
        {
            var s = new LatteArtSettings();

            Assert.AreEqual(s.MinTextureShare, LatteArtMechanic.Quality(s, 1f, 0f, 0f), 1e-4f);
        }

        [Test]
        public void Evaluate_Perfect_HasMultiplierAndTag()
        {
            var s = new LatteArtSettings();
            var result = LatteArtMechanic.Evaluate(s, LattePattern.Rosetta, 1f, 0f, 1f);

            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
            Assert.AreEqual(s.RosettaMultiplier, result.Lines[result.Lines.Count - 1].Multiplier, 1e-4f);
            CollectionAssert.Contains(result.Tags, "Эстетика");
        }

        [Test]
        public void Evaluate_Bad_NoTagNoMultiplier()
        {
            var s = new LatteArtSettings();
            var result = LatteArtMechanic.Evaluate(s, LattePattern.Heart, 0.2f, 0.2f, 1f);

            Assert.AreEqual(1, result.Lines.Count);
            Assert.AreEqual(1f, result.Lines[0].Multiplier, 1e-4f);
            CollectionAssert.IsEmpty(result.Tags);
        }

        [Test]
        public void ResultText_Variants()
        {
            var s = new LatteArtSettings();

            StringAssert.Contains("идеально", LatteArtMechanic.ResultText(s, LattePattern.Tulip, 1f, 0f, 1f));
            StringAssert.Contains("×1.2", LatteArtMechanic.ResultText(s, LattePattern.Tulip, 1f, 0f, 1f));
            StringAssert.Contains("криво", LatteArtMechanic.ResultText(s, LattePattern.Rosetta, 0.2f, 0.2f, 1f));
            Assert.AreEqual("Сердце +3", LatteArtMechanic.ResultText(s, LattePattern.Heart, 0.5f, 0f, 1f));
        }
    }
}
