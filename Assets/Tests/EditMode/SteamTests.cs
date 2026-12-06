using NUnit.Framework;
using StationScripts;
using StationScripts.SteamScripts;

namespace Tests.EditMode
{
    public class SteamTests
    {
        private static float MidPerfect(SteamSettings s) => (s.PerfectMin + s.PerfectMax) / 2f;

        [Test]
        public void Depth_MapsViewportY()
        {
            var s = new SteamSettings();

            Assert.AreEqual(0f, SteamMechanic.Depth(s, s.DepthLowY), 1e-4f);
            Assert.AreEqual(1f, SteamMechanic.Depth(s, s.DepthHighY), 1e-4f);
            Assert.AreEqual(0.5f, SteamMechanic.Depth(s, (s.DepthLowY + s.DepthHighY) / 2f), 1e-4f);
            Assert.AreEqual(0f, SteamMechanic.Depth(s, 0f), 1e-4f);
        }

        [Test]
        public void TempScore_PerfectEdgeAndOutside()
        {
            var s = new SteamSettings();

            Assert.AreEqual(1f, SteamMechanic.TempScore(s, MidPerfect(s)), 1e-4f);
            Assert.AreEqual(s.MinTempShare, SteamMechanic.TempScore(s, s.OkMin), 1e-4f);
            Assert.AreEqual(s.MinTempShare, SteamMechanic.TempScore(s, s.OkMax), 1e-4f);
            Assert.AreEqual(s.MinTempShare, SteamMechanic.TempScore(s, s.StartTemp), 1e-4f);
            Assert.AreEqual(s.MinTempShare, SteamMechanic.TempScore(s, s.MaxTemp), 1e-4f);
            Assert.Less(SteamMechanic.TempScore(s, s.PerfectMin - 2f), 1f);
            Assert.Greater(SteamMechanic.TempScore(s, s.PerfectMin - 2f), s.MinTempShare);
        }

        [Test]
        public void FoamShare_PerfectAndWorst()
        {
            var s = new SteamSettings();

            Assert.AreEqual(1f, SteamMechanic.FoamShare(s, s.FoamTarget + s.FoamPerfect), 1e-4f);
            Assert.AreEqual(s.MinFoamShare, SteamMechanic.FoamShare(s, s.FoamTarget + s.FoamWorst), 1e-4f);
            Assert.AreEqual(s.MinFoamShare, SteamMechanic.FoamShare(s, 0f), 1e-4f);
            Assert.Less(SteamMechanic.FoamShare(s, s.FoamTarget + 0.2f), 1f);
        }

        [Test]
        public void Evaluate_PerfectMilk_IsSilky()
        {
            var s = new SteamSettings();
            var result = SteamMechanic.Evaluate(s, MidPerfect(s), s.FoamTarget);

            Assert.AreEqual(1f, result.Values[DrinkValues.MilkTexture], 1e-4f);
            CollectionAssert.Contains(result.Tags, "Шёлковая пена");
            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
            Assert.AreEqual(s.PerfectMultiplier, result.Lines[result.Lines.Count - 1].Multiplier, 1e-4f);
        }

        [Test]
        public void Evaluate_Curdled_HalvesAndZeroTexture()
        {
            var s = new SteamSettings();
            var result = SteamMechanic.Evaluate(s, s.CurdleTemp + 1f, s.FoamTarget);

            Assert.AreEqual(0f, result.Values[DrinkValues.MilkTexture], 1e-4f);
            CollectionAssert.Contains(result.Tags, "Свернулось");
            Assert.AreEqual(s.CurdledMultiplier, result.Lines[result.Lines.Count - 1].Multiplier, 1e-4f);
        }

        [Test]
        public void Evaluate_FoamTags()
        {
            var s = new SteamSettings();

            CollectionAssert.Contains(SteamMechanic.Evaluate(s, MidPerfect(s), 0f).Tags, "Мало пены");
            CollectionAssert.Contains(SteamMechanic.Evaluate(s, MidPerfect(s), 1f).Tags, "Много пены");
        }

        [Test]
        public void Texture_Cases()
        {
            var s = new SteamSettings();

            Assert.AreEqual(SteamTexture.Curdled, SteamMechanic.Texture(s, s.CurdleTemp, s.FoamTarget));
            Assert.AreEqual(SteamTexture.Silky, SteamMechanic.Texture(s, MidPerfect(s), s.FoamTarget));
            Assert.AreEqual(SteamTexture.Bubbly, SteamMechanic.Texture(s, MidPerfect(s), 1f));
            Assert.AreEqual(SteamTexture.Raw, SteamMechanic.Texture(s, MidPerfect(s), 0f));
        }

        [Test]
        public void ResultText_ContainsTemperature()
        {
            var s = new SteamSettings();

            StringAssert.Contains("°C", SteamMechanic.ResultText(s, MidPerfect(s), s.FoamTarget));
            StringAssert.Contains("шёлковая пена", SteamMechanic.ResultText(s, MidPerfect(s), s.FoamTarget));
            StringAssert.Contains("свернулось", SteamMechanic.ResultText(s, 77f, s.FoamTarget));
        }
    }
}
