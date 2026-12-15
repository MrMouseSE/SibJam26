using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using NUnit.Framework;
using PointerScripts;
using RunScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.ServeScripts;
using UnityEngine;

namespace Tests.EditMode
{
    /// <summary>
    /// Audit 2026-12-15 § 4: the cup on the saucer was scored by the carried sprite, which lags behind a fast hand
    /// (DragMechanic.Follow): released exactly over the center, a flick scored 0.25–0.57, a slow carry 0.81–0.92,
    /// and the same flick differed between 30 and 60 frames per second.
    /// </summary>
    public class ServeDropTests
    {
        // the serve panel of the scene: the cup spot and the tray center, reach = half the saucer width × 0.8
        private static readonly Vector3 CupSpot = new(-1.6f, 0.35f, 0f);
        private static readonly Vector3 Tray = new(0.75f, -0.3f, 0f);
        private const float Reach = 0.68f;

        /// <summary>The cursor moves from the cup spot to `to` in `seconds` and is released on arrival.</summary>
        private static (Vector3 sprite, Vector3 point) Carry(Vector3 grabOffset, Vector3 to, float seconds, int fps)
        {
            var dt = 1f / fps;
            var sprite = CupSpot + grabOffset;
            var cursor = CupSpot;
            for (var t = dt; ; t += dt)
            {
                cursor = Vector3.Lerp(CupSpot, to, Mathf.Min(t / seconds, 1f));
                sprite = DragMechanic.Follow(sprite, cursor + grabOffset, dt);
                if (t >= seconds) break;
            }

            return (sprite, cursor + grabOffset); // ItemDrop.Point: the cursor on the plane plus the grab offset
        }

        [TestCase(0.15f, 30)]
        [TestCase(0.15f, 60)]
        [TestCase(0.6f, 30)]
        [TestCase(1.2f, 60)]
        public void ReleasedOverTheCenter_IsPerfect_AtAnySpeedAndFrameRate(float seconds, int fps)
        {
            var (_, point) = Carry(Vector3.zero, Tray, seconds, fps);

            Assert.IsTrue(PresentationMechanic.OnSaucer(point, Tray, Reach, out var accuracy));
            Assert.AreEqual(1f, accuracy, 1e-4f);
        }

        [Test]
        public void TheLaggingSprite_WouldHaveScoredByTheHandsSpeed_TheBugReproduced()
        {
            var flick = Carry(Vector3.zero, Tray, 0.15f, 60).sprite;
            var slow = Carry(Vector3.zero, Tray, 1.2f, 60).sprite;
            PresentationMechanic.OnSaucer(flick, Tray, Reach, out var flickAccuracy);
            PresentationMechanic.OnSaucer(slow, Tray, Reach, out var slowAccuracy);

            Assert.Greater(slowAccuracy - flickAccuracy, 0.3f, "the old rule: the same release, a different score");
        }

        [Test]
        public void GrabbedOffCenter_ReleasedOffCenter_SameScoreFastOrSlow()
        {
            var offset = new Vector3(0.2f, -0.1f, 0f); // the cup was taken by its edge
            var cursor = Tray + new Vector3(0.1f, 0.25f, 0f) - offset; // the cup itself ends 0.27 from the center
            var scores = new List<float>();
            foreach (var (seconds, fps) in new[] { (0.15f, 30), (0.15f, 60), (1.2f, 30), (1.2f, 60) })
            {
                var (_, point) = Carry(offset, cursor, seconds, fps);
                Assert.IsTrue(PresentationMechanic.OnSaucer(point, Tray, Reach, out var accuracy));
                scores.Add(accuracy);
            }

            foreach (var score in scores) Assert.AreEqual(scores[0], score, 1e-4f);
            Assert.AreEqual(1f - Mathf.Sqrt(0.1f * 0.1f + 0.25f * 0.25f) / Reach, scores[0], 1e-4f);
        }

        [Test]
        public void OnSaucer_TheEdgeCounts_BeyondItMisses_DepthIgnored()
        {
            Assert.IsTrue(PresentationMechanic.OnSaucer(Tray + new Vector3(Reach - 1e-4f, 0f, 5f), Tray, Reach, out var edge));
            Assert.AreEqual(0f, edge, 1e-3f);
            Assert.IsFalse(PresentationMechanic.OnSaucer(Tray + new Vector3(0f, Reach + 0.01f, 0f), Tray, Reach, out _));
        }

        // ── the station: the cup is scored and stands where it was released, not where the sprite was ──

        private class FakeServeView : IServeView
        {
            public readonly List<string> Calls = new();
            public Vector3? CupAt;
            public void Open(DrinkRecipe recipe, int cookies, int chocolates, IReadOnlyList<int> additives) => Calls.Add("Open");
            public void BringCup(Sprite sprite) => Calls.Add("BringCup");
            public Vector3 TrayPoint => Tray;
            public float SaucerReach => Reach;
            public void PlaceSaucer(DragItem saucer) => Calls.Add("PlaceSaucer");
            public void PlaceCup(DragItem cup, Vector3 at) => CupAt = at;
            public void PlaceSpoon(DragItem spoon) => Calls.Add("PlaceSpoon");
            public void PlaceCompliment(DragItem item) => Calls.Add("PlaceCompliment");
            public void PlaceAdditive(DragItem item) => Calls.Add("PlaceAdditive");
            public void ShowHint(string text) => Calls.Add("Hint:" + text);
            public UniTask HandOver(DragItem saucer, ServeSettings s, CancellationToken ct) => UniTask.CompletedTask;
            public void Close() => Calls.Add("Close");
        }

        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private void Drop(DragMechanic drag, DragItemKind kind, ControlId slot, Vector3 spritePosition, Vector3 point)
        {
            var item = PortafilterTests.SetDrop(drag, kind, slot, _created);
            item.transform.position = spritePosition;
            drag.Component.Drop.Point = point;
        }

        [Test]
        public void Station_FastReleaseOverTheCenter_ScoredAndPlacedAtTheReleasePoint()
        {
            var drag = PortafilterTests.NewDrag();
            var clock = new FrameClock();
            var view = new FakeServeView();
            var settings = new ServeSettings();
            var place = new PlaceState(0, 1, 100);
            var station = new ServeStation(clock, drag, () => place, settings, new AdditiveSettings(), view, new FocusTests.NoFocus());
            var drink = new DrinkInProgress(new DrinkRecipe { Name = "Test", BasePrice = 10, Steps = { StationId.Serve } });

            var task = station.Use(drink, CancellationToken.None);
            Drop(drag, DragItemKind.Saucer, ControlId.ServeTray, Tray, Tray);
            clock.Tick(0.016f);
            // the sprite is still 0.5 behind a fast hand, out of reach; the cursor let go over the center
            var lagging = Tray + new Vector3(-0.5f, 0.2f, 0f);
            Drop(drag, DragItemKind.Cup, ControlId.ServeTray, lagging, Tray);
            clock.Tick(0.016f);
            CollectionAssert.DoesNotContain(view.Calls, "Hint:Мимо блюдца");
            Assert.AreEqual(Tray, view.CupAt, "the cup stands where it was released");
            Drop(drag, DragItemKind.Saucer, ControlId.ServeGuest, Tray, Tray);
            clock.Tick(0.016f);

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            var result = task.GetAwaiter().GetResult();
            Assert.AreEqual("Подача: аккуратно", result.Lines[0].Label);
            Assert.AreEqual(settings.MaxPlus, result.Lines[0].Plus, 1e-4f);
        }

        [Test]
        public void Station_SpriteOverTheSaucer_ReleasedOutside_Misses()
        {
            var drag = PortafilterTests.NewDrag();
            var clock = new FrameClock();
            var view = new FakeServeView();
            var place = new PlaceState(0, 1, 100);
            var station = new ServeStation(clock, drag, () => place, new ServeSettings(), new AdditiveSettings(), view, new FocusTests.NoFocus());
            var drink = new DrinkInProgress(new DrinkRecipe { Name = "Test", BasePrice = 10, Steps = { StationId.Serve } });

            station.Use(drink, CancellationToken.None);
            Drop(drag, DragItemKind.Saucer, ControlId.ServeTray, Tray, Tray);
            clock.Tick(0.016f);
            Drop(drag, DragItemKind.Cup, ControlId.ServeTray, Tray, Tray + new Vector3(Reach + 0.1f, 0f, 0f));
            clock.Tick(0.016f);

            CollectionAssert.Contains(view.Calls, "Hint:Мимо блюдца");
            Assert.IsNull(view.CupAt);
        }
    }
}
