using NUnit.Framework;
using StationScripts;
using StationScripts.PourMilkScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class PourMilkTests
    {
        private static readonly Vector2 Band = new(0.75f, 0.92f);

        [Test]
        public void Score_InsideBandIsOne_OutsideFalls_FarIsZero()
        {
            var s = new PourMilkSettings();
            Assert.AreEqual(1f, PourMilkMechanic.Score(s, 0.8f, Band), 1e-4f);
            Assert.AreEqual(1f, PourMilkMechanic.Score(s, 0.92f, Band), 1e-4f);
            Assert.AreEqual(0.5f, PourMilkMechanic.Score(s, 0.75f - s.Falloff / 2f, Band), 1e-4f);
            Assert.AreEqual(0f, PourMilkMechanic.Score(s, 0.1f, Band), 1e-4f);
        }

        [Test]
        public void Evaluate_Perfect_TagAndFullPlus()
        {
            var s = new PourMilkSettings();
            var result = PourMilkMechanic.Evaluate(s, 0.8f, Band, 1f);
            CollectionAssert.Contains(result.Tags, "Ровный налив");
            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
        }

        [Test]
        public void Evaluate_Spilled_MultiplierAndTag()
        {
            var s = new PourMilkSettings();
            var result = PourMilkMechanic.Evaluate(s, 1.05f, Band, 1f);
            CollectionAssert.Contains(result.Tags, "Перелил");
            Assert.AreEqual(s.SpillMultiplier, result.Lines[0].Multiplier, 1e-4f);
        }

        [Test]
        public void Evaluate_ZeroTexture_PlusIsScaledByMinTextureShare()
        {
            var s = new PourMilkSettings { MaxPlus = 10f, MinTextureShare = 0.5f };
            var result = PourMilkMechanic.Evaluate(s, 0.8f, Band, 0f);
            Assert.AreEqual(5f, result.Lines[0].Plus, 1e-4f);
        }
    }
}
