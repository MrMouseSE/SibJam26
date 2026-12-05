using MainMenuScripts.Backdrop;
using NUnit.Framework;
using UnityEngine;

namespace SibJam26.Tests.EditMode
{
    public class MenuBackdropTests
    {
        private static readonly Vector2 BackdropSize = new(27.52f, 15.36f);

        [TestCase(16f / 9f)]
        [TestCase(21f / 9f)]
        [TestCase(4f / 3f)]
        public void CoverScale_FillsViewWithoutEmptyEdges(float aspect)
        {
            float scale = MenuBackdropMath.CoverScale(BackdropSize, 26f, 60f, aspect);

            float viewHeight = 2f * 26f * Mathf.Tan(30f * Mathf.Deg2Rad);
            float viewWidth = viewHeight * aspect;
            Assert.That(BackdropSize.x * scale, Is.GreaterThanOrEqualTo(viewWidth - 1e-3f));
            Assert.That(BackdropSize.y * scale, Is.GreaterThanOrEqualTo(viewHeight - 1e-3f));
            // one side fits exactly: no needless zoom
            bool widthFits = Mathf.Abs(BackdropSize.x * scale - viewWidth) < 1e-3f;
            bool heightFits = Mathf.Abs(BackdropSize.y * scale - viewHeight) < 1e-3f;
            Assert.That(widthFits || heightFits);
        }

        [Test]
        public void LoopFrame_WrapsAround()
        {
            Assert.That(MenuBackdropMath.LoopFrame(0f, 16f, 48), Is.EqualTo(0));
            Assert.That(MenuBackdropMath.LoopFrame(47f / 16f + 0.01f, 16f, 48), Is.EqualTo(47));
            Assert.That(MenuBackdropMath.LoopFrame(3f, 16f, 48), Is.EqualTo(0));
            Assert.That(MenuBackdropMath.LoopFrame(3.5f, 16f, 48), Is.EqualTo(8));
        }

        [Test]
        public void PixelToLocal_CenterAndCorners()
        {
            var size = new Vector2(2752f, 1536f);
            Assert.That(MenuBackdropMath.PixelToLocal(size * 0.5f, size, 100f), Is.EqualTo(Vector2.zero));
            Assert.That(MenuBackdropMath.PixelToLocal(Vector2.zero, size, 100f), Is.EqualTo(new Vector2(-13.76f, 7.68f)));
            Assert.That(MenuBackdropMath.PixelToLocal(size, size, 100f), Is.EqualTo(new Vector2(13.76f, -7.68f)));
        }

        private static FlickerPattern Blink() => new()
        {
            Name = "blink",
            Weight = 1f,
            Intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.04f, 0.25f), new Keyframe(0.1f, 1f)),
        };

        [Test]
        public void LampFlicker_FullIntensityUntilScheduledStart()
        {
            var lamp = new LampFlickerMechanic(new[] { Blink() }, new Vector2(8f, 20f), new System.Random(1), 0f);

            Assert.That(lamp.NextStart, Is.InRange(8f, 20f));
            Assert.That(lamp.Evaluate(lamp.NextStart - 0.01f), Is.EqualTo(1f));
            Assert.That(lamp.Current, Is.Null);
        }

        [Test]
        public void LampFlicker_PlaysPatternThenReturnsToFullAndReschedules()
        {
            var lamp = new LampFlickerMechanic(new[] { Blink() }, new Vector2(8f, 20f), new System.Random(2), 0f);
            float start = lamp.NextStart;

            lamp.Evaluate(start);
            Assert.That(lamp.Current, Is.Not.Null);
            Assert.That(lamp.Evaluate(start + 0.04f), Is.EqualTo(0.25f).Within(1e-4f));

            Assert.That(lamp.Evaluate(start + 0.2f), Is.EqualTo(1f));
            Assert.That(lamp.Current, Is.Null);
            Assert.That(lamp.NextStart, Is.InRange(start + 0.2f + 8f, start + 0.2f + 20f));
        }

        [Test]
        public void LampFlicker_PicksPatternsByWeight()
        {
            var heavy = Blink();
            heavy.Name = "heavy";
            heavy.Weight = 9f;
            var light = Blink();
            light.Name = "light";
            light.Weight = 1f;
            var lamp = new LampFlickerMechanic(new[] { heavy, light }, new Vector2(1f, 1f), new System.Random(3), 0f);

            int heavyCount = 0;
            float now = 0f;
            for (int i = 0; i < 1000; i++)
            {
                now = lamp.NextStart;
                lamp.Evaluate(now);
                if (lamp.Current == heavy) heavyCount++;
                lamp.Evaluate(now + 0.5f);
            }
            Assert.That(heavyCount, Is.InRange(850, 950));
        }

        private static FallingLeavesSettings LeafSettings() => new()
        {
            SpawnRect = new Rect(1980f, 470f, 380f, 190f),
            FadeY = new Vector2(880f, 960f),
        };

        [Test]
        public void Leaves_SpawnOncePerIntervalInsideSpawnRect()
        {
            var settings = LeafSettings();
            var leaves = new FallingLeavesMechanic(settings, 8, new System.Random(4), 0f);
            float first = leaves.NextSpawn;

            Assert.That(first, Is.InRange(settings.IntervalSeconds.x, settings.IntervalSeconds.y));
            Assert.That(leaves.TrySpawn(first - 0.01f, out _), Is.False);
            Assert.That(leaves.TrySpawn(first, out var leaf), Is.True);
            Assert.That(leaves.TrySpawn(first, out _), Is.False);

            Assert.That(settings.SpawnRect.Contains(leaf.Start));
            Assert.That(leaf.Kind, Is.InRange(0, 7));
            Assert.That(leaves.NextSpawn, Is.InRange(first + settings.IntervalSeconds.x, first + settings.IntervalSeconds.y));
        }

        [Test]
        public void Leaves_FadeInThenFadeOutAndFinishBelowFadeY()
        {
            var settings = LeafSettings();
            var leaves = new FallingLeavesMechanic(settings, 8, new System.Random(5), 0f);
            leaves.TrySpawn(leaves.NextSpawn, out var leaf);
            float t0 = leaf.StartTime;

            Assert.That(leaves.Alpha(leaf, t0), Is.EqualTo(0f));
            Assert.That(leaves.Alpha(leaf, t0 + settings.FadeInSeconds), Is.EqualTo(1f).Within(1e-4f));

            float toFadeStart = (settings.FadeY.x - leaf.Start.y) / leaf.FallSpeed;
            float toFadeEnd = (settings.FadeY.y - leaf.Start.y) / leaf.FallSpeed;
            float midFade = t0 + (toFadeStart + toFadeEnd) * 0.5f;
            Assert.That(leaves.Alpha(leaf, midFade), Is.EqualTo(0.5f).Within(1e-3f));
            Assert.That(leaves.IsFinished(leaf, t0 + toFadeEnd - 0.01f), Is.False);
            Assert.That(leaves.IsFinished(leaf, t0 + toFadeEnd + 0.01f), Is.True);
        }
    }
}
