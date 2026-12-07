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

        [Test]
        public void Fit_WideFrame_DistanceByWidth()
        {
            var p = FocusMechanic.Fit(new Vector3(1f, 2f, -0.3f), new Vector2(16f, 2f), 60f, 16f / 9f, 0.5f);
            var expected = -0.3f - 16f / (2f * Mathf.Tan(30f * Mathf.Deg2Rad) * 16f / 9f) / 0.5f;
            Assert.AreEqual(expected, p.z, 1e-4f);
        }
    }
}
