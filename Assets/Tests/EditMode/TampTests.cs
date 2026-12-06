using NUnit.Framework;
using StationScripts;
using StationScripts.TampScripts;

namespace Tests.EditMode
{
    public class TampTests
    {
        private static float MidGreen(TampSettings s) => (s.GreenStart + s.GreenEnd) / 2f;

        [Test]
        public void Tilt_IsTriangleWave()
        {
            var s = new TampSettings { SwingPeriod = 2f };

            Assert.AreEqual(-1f, TampMechanic.Tilt(s, 0f, 0f), 1e-4f);
            Assert.AreEqual(0f, TampMechanic.Tilt(s, 0f, 0.5f), 1e-4f);
            Assert.AreEqual(1f, TampMechanic.Tilt(s, 0f, 1f), 1e-4f);
            Assert.AreEqual(-1f, TampMechanic.Tilt(s, 0f, 2f), 1e-4f);
        }

        [Test]
        public void PressureScore_InsideGreen_IsOne()
        {
            var s = new TampSettings();

            Assert.AreEqual(1f, TampMechanic.PressureScore(s, MidGreen(s)), 1e-4f);
        }

        [Test]
        public void PressureScore_OutsideGreen_FallsToMinimum()
        {
            var s = new TampSettings();

            Assert.AreEqual(s.MinPressureShare, TampMechanic.PressureScore(s, 0f), 1e-4f);
            Assert.AreEqual(s.MinPressureShare, TampMechanic.PressureScore(s, 1f), 1e-4f);
            Assert.Less(TampMechanic.PressureScore(s, s.GreenStart / 2f), 1f);
            Assert.Less(TampMechanic.PressureScore(s, (s.GreenEnd + 1f) / 2f), 1f);
        }

        [Test]
        public void Evaluate_GreenAndCentered_IsPerfect()
        {
            var s = new TampSettings();
            var result = TampMechanic.Evaluate(s, MidGreen(s), 0f);

            Assert.AreEqual(1f, result.Values[DrinkValues.TampAccuracy], 1e-4f);
            CollectionAssert.Contains(result.Tags, "Ровная таблетка");
            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
            Assert.AreEqual(s.PerfectMultiplier, result.Lines[result.Lines.Count - 1].Multiplier, 1e-4f);
        }

        [Test]
        public void Evaluate_StrongTilt_IsChannel()
        {
            var s = new TampSettings();
            var result = TampMechanic.Evaluate(s, MidGreen(s), 0.8f);

            CollectionAssert.Contains(result.Tags, "Канал");
            CollectionAssert.DoesNotContain(result.Tags, "Ровная таблетка");
            Assert.IsTrue(TampMechanic.IsChannel(s, 0.8f));
            Assert.IsFalse(TampMechanic.IsChannel(s, 0.1f));
        }

        [Test]
        public void Evaluate_Accuracy_IsScoreTimesEvenness()
        {
            var s = new TampSettings();
            var pressure = s.GreenStart / 2f;
            var result = TampMechanic.Evaluate(s, pressure, -0.3f);

            var expected = TampMechanic.PressureScore(s, pressure) * 0.7f;
            Assert.AreEqual(expected, result.Values[DrinkValues.TampAccuracy], 1e-4f);
        }

        [Test]
        public void ResultText_MentionsPressureAndChannel()
        {
            var s = new TampSettings();

            StringAssert.StartsWith("Недожал", TampMechanic.ResultText(s, 0.1f, 0f));
            StringAssert.StartsWith("Пережал", TampMechanic.ResultText(s, 1f, 0f));
            StringAssert.Contains("канал", TampMechanic.ResultText(s, MidGreen(s), 0.9f));
            StringAssert.Contains("ровная таблетка", TampMechanic.ResultText(s, MidGreen(s), 0f));
        }
    }
}
