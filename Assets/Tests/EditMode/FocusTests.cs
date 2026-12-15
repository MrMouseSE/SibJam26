using System.Threading;
using Cysharp.Threading.Tasks;
using FocusScripts;
using NUnit.Framework;
using StationScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class FocusTests
    {
        /// <summary>Stations under test do not move the camera.</summary>
        public class NoFocus : IFocus
        {
            public UniTask Enter(StationId id, CancellationToken ct) => UniTask.CompletedTask;
            public UniTask Exit(CancellationToken ct) => UniTask.CompletedTask;
            public bool IsFocused => false;
        }

        [Test]
        public void Fit_TallFrame_DistanceByHeight()
        {
            var p = FocusMechanic.Fit(new Vector3(1f, 2f, -0.3f), new Vector2(2f, 6f), 60f, 16f / 9f, 1f);
            Assert.AreEqual(1f, p.x, 1e-4f);
            Assert.AreEqual(2f, p.y, 1e-4f);
            Assert.AreEqual(-0.3f - 6f / (2f * Mathf.Tan(30f * Mathf.Deg2Rad)), p.z, 1e-4f);
        }

        private static readonly Vector3 Home = new(0f, 0f, -13.3f);

        /// <summary>The counter's edge items from the audit (jars, serve, water) and the ticket / HUD corner.</summary>
        private static readonly Bounds[] Counter =
        {
            new(new Vector3(-11.72f, -6.0f, -0.2f), new Vector3(0.9f, 1.4f, 0.4f)),   // light roast jar
            new(new Vector3(-10.80f, -6.0f, -0.2f), new Vector3(0.9f, 1.4f, 0.4f)),   // medium roast jar
            new(new Vector3(10.80f, -6.5f, -0.2f), new Vector3(2.4f, 1.6f, 0.4f)),    // serve
            new(new Vector3(11.84f, -5.4f, -0.2f), new Vector3(0.9f, 1.6f, 0.4f)),    // water
            new(new Vector3(-8.6f, 6.3f, -0.1f), new Vector3(7.4f, 2.4f, 0f)),        // HUD
        };

        /// <summary>Viewport point of a world point for a camera at c looking along +z.</summary>
        private static Vector2 Viewport(Vector3 p, Vector3 c, float fov, float aspect)
        {
            var t = Mathf.Tan(fov * Mathf.Deg2Rad * 0.5f);
            var d = p.z - c.z;
            return new Vector2(0.5f + (p.x - c.x) / (2f * d * t * aspect), 0.5f + (p.y - c.y) / (2f * d * t));
        }

        /// <summary>Audit 2026-12-15 § 2: at 4:3 and 5:4 the jars, the serve and the water were off screen.</summary>
        [TestCase(1280f, 1024f)]   // 5:4
        [TestCase(1024f, 768f)]    // 4:3
        [TestCase(1280f, 800f)]    // 16:10
        [TestCase(1920f, 1080f)]   // 16:9
        [TestCase(2560f, 1080f)]   // 21:9
        public void FitOverview_EveryEdgeCornerOnScreen(float width, float height)
        {
            var aspect = width / height;
            const float margin = 0.02f;
            var cam = FocusMechanic.FitOverview(Counter, Home, 60f, aspect, margin);
            Assert.LessOrEqual(cam.z, Home.z, "never closer than the composed plan");
            Assert.AreEqual(Home.x, cam.x);
            foreach (var box in Counter)
            {
                foreach (var p in new[] { box.min, box.max, new Vector3(box.min.x, box.max.y, box.min.z), new Vector3(box.max.x, box.min.y, box.max.z) })
                {
                    var v = Viewport(p, cam, 60f, aspect);
                    Assert.That(v.x, Is.InRange(margin - 1e-4f, 1f - margin + 1e-4f), $"{width}x{height} x of {p}");
                    Assert.That(v.y, Is.InRange(margin - 1e-4f, 1f - margin + 1e-4f), $"{width}x{height} y of {p}");
                }
            }
        }

        [Test]
        public void FitOverview_WideScreen_KeepsTheComposition_NarrowPullsBack()
        {
            var inner = new[] { new Bounds(new Vector3(0f, -4f, 0f), new Vector3(10f, 2f, 0f)) };
            Assert.AreEqual(Home, FocusMechanic.FitOverview(inner, Home, 60f, 16f / 9f, 0.02f));
            Assert.Less(FocusMechanic.FitOverview(Counter, Home, 60f, 4f / 3f, 0.02f).z,
                FocusMechanic.FitOverview(Counter, Home, 60f, 16f / 10f, 0.02f).z);
        }

        [Test]
        public void FitOverview_ABoxNearerTheCameraNeedsMoreRoom()
        {
            var far = new[] { new Bounds(new Vector3(12f, 0f, 0f), Vector3.zero) };
            var near = new[] { new Bounds(new Vector3(12f, 0f, -3f), Vector3.zero) };
            var farZ = FocusMechanic.FitOverview(far, Home, 60f, 4f / 3f, 0f).z;
            var nearZ = FocusMechanic.FitOverview(near, Home, 60f, 4f / 3f, 0f).z;
            Assert.AreEqual(farZ - 3f, nearZ, 1e-3f, "the same width 3 units nearer: the camera 3 units further back");
        }

        [Test]
        public void FitOverview_NoBoxes_AsksForTheSceneRebuild()
        {
            Assert.Throws<System.InvalidOperationException>(() => FocusMechanic.FitOverview(new Bounds[0], Home, 60f, 1f, 0f));
        }

        [Test]
        public void Fit_WideFrame_DistanceByWidth()
        {
            var p = FocusMechanic.Fit(new Vector3(1f, 2f, -0.3f), new Vector2(16f, 2f), 60f, 16f / 9f, 0.5f);
            var expected = -0.3f - 16f / (2f * Mathf.Tan(30f * Mathf.Deg2Rad) * 16f / 9f) / 0.5f;
            Assert.AreEqual(expected, p.z, 1e-4f);
        }
    }
}
