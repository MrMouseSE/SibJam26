using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using GameSystemsScripts.CameraSystem;
using StationScripts;
using UnityEngine;

namespace FocusScripts
{
    /// <summary>Full-screen mini-game mode: the camera glides to a station close-up, the rest goes dark.</summary>
    public class FocusMechanic : IFocus
    {
        public const int LiftOrder = 40;

        private readonly FocusComponent _component;
        private readonly GameCameraComponent _camera;
        private readonly FrameClock _clock;

        public FocusMechanic(FocusComponent component, GameCameraComponent camera, FrameClock clock)
        {
            _component = component;
            _camera = camera;
            _clock = clock;
        }

        public void SetContainer(FocusContainer c)
        {
            _component.Container = c;
            SetAlpha(0f);
        }

        /// <summary>
        /// Every frame, before the camera copies its root (runner list): the general plan follows the window aspect, and in
        /// a close-up the frame and the way back follow it too (Audit 2026-12-15 § 2). Nothing while a glide owns the
        /// camera (it is fitted after) or while another scene's camera is current.
        /// </summary>
        public void Tick()
        {
            var c = _component.Container;
            if (c == null || _camera.CurrentCameraHolder != c.CameraHolder || _component.IsGliding) return;
            var cam = _camera.CurrentCamera.CameraObject;
            if (cam.aspect == _component.Aspect) return;
            _component.Aspect = cam.aspect;
            var overview = Overview(cam);
            var root = _camera.CurrentCameraHolder.CameraRoot;
            if (!_component.IsFocused)
            {
                root.position = overview;
                return;
            }

            _component.Home = overview;
            var frame = _component.Frame;
            root.position = Fit(frame.transform.position, frame.Size, cam.fieldOfView, cam.aspect, c.Fill);
        }

        private Vector3 Overview(Camera cam)
        {
            var c = _component.Container;
            return FitOverview(c.Overview, c.OverviewHome, cam.fieldOfView, cam.aspect, c.OverviewMargin);
        }

        /// <summary>
        /// The general plan at this aspect: home, pulled back along z until every corner of every box is on screen with
        /// the margin; never closer than home. A box nearer to the camera needs more room (perspective), so each corner
        /// is checked at its own depth.
        /// </summary>
        public static Vector3 FitOverview(System.Collections.Generic.IReadOnlyList<Bounds> boxes, Vector3 home,
            float fovDegrees, float aspect, float margin)
        {
            if (boxes == null || boxes.Count == 0)
                throw new System.InvalidOperationException("FocusContainer.Overview is empty: rebuild GameScene (SibJam26/Build Counter Scene)");
            var t = Mathf.Tan(fovDegrees * Mathf.Deg2Rad * 0.5f);
            var keep = 1f - 2f * margin;
            var z = home.z;
            foreach (var box in boxes)
            {
                var min = box.min;
                var max = box.max;
                for (var i = 0; i < 8; i++)
                {
                    var p = new Vector3((i & 1) == 0 ? min.x : max.x, (i & 2) == 0 ? min.y : max.y, (i & 4) == 0 ? min.z : max.z);
                    var need = Mathf.Max(Mathf.Abs(p.x - home.x) / (t * aspect), Mathf.Abs(p.y - home.y) / t) / keep;
                    z = Mathf.Min(z, p.z - need);
                }
            }

            return new Vector3(home.x, home.y, z);
        }

        /// <summary>Glide in to the close-up of the station (it must have a frame).</summary>
        public async UniTask Enter(StationId id, CancellationToken ct)
        {
            var frame = Find(id);
            var root = _camera.CurrentCameraHolder.CameraRoot;
            if (!_component.IsFocused) _component.Home = Overview(_camera.CurrentCamera.CameraObject); // the way back at this aspect
            _component.Frame = frame;
            RestoreLifted();
            foreach (var lift in frame.Lift)
            {
                foreach (var r in lift.GetComponentsInChildren<Renderer>(true))
                {
                    _component.Lifted[r] = r.sortingOrder;
                    r.sortingOrder += LiftOrder;
                }
            }

            var cam = _camera.CurrentCamera.CameraObject;
            var target = Fit(frame.transform.position, frame.Size, cam.fieldOfView, cam.aspect, _component.Container.Fill);
            _component.IsFocused = true;
            await Glide(root.position, target, _component.Container.Backdrop.color.a, _component.Container.BackdropAlpha, _component.Container.EnterSeconds, ct);
        }

        /// <summary>Glide back home and restore the lifted renderers.</summary>
        public async UniTask Exit(CancellationToken ct)
        {
            var root = _camera.CurrentCameraHolder.CameraRoot;
            var alpha = _component.Container.Backdrop.color.a;
            await Glide(root.position, _component.Home, alpha, 0f, _component.Container.ExitSeconds, ct);
            RestoreLifted();
            _component.IsFocused = false;
            _component.Frame = null;
        }

        public bool IsFocused => _component.IsFocused;

        private void RestoreLifted()
        {
            foreach (var pair in _component.Lifted) pair.Key.sortingOrder = pair.Value;
            _component.Lifted.Clear();
        }

        /// <summary>Camera position so that a frame of this size at center fills `fill` of the screen.</summary>
        public static Vector3 Fit(Vector3 center, Vector2 size, float fovDegrees, float aspect, float fill)
        {
            var t = Mathf.Tan(fovDegrees * Mathf.Deg2Rad * 0.5f);
            var dist = Mathf.Max(size.y / (2f * t), size.x / (2f * t * aspect)) / fill;
            return new Vector3(center.x, center.y, center.z - dist);
        }

        private async UniTask Glide(Vector3 from, Vector3 to, float alphaFrom, float alphaTo, float seconds,
            CancellationToken ct)
        {
            var root = _camera.CurrentCameraHolder.CameraRoot;
            var t = 0f;
            _component.IsGliding = true;
            while (t < seconds)
            {
                t += await _clock.NextFrame(ct);
                var k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / seconds));
                root.position = Vector3.Lerp(from, to, k);
                SetAlpha(Mathf.Lerp(alphaFrom, alphaTo, k));
            }
            root.position = to;
            SetAlpha(alphaTo);
            _component.IsGliding = false;
            _component.Aspect = 0f;   // a resize during the glide is fitted on the next tick
        }

        private FocusFrameContainer Find(StationId id) =>
            System.Linq.Enumerable.First(_component.Container.Frames, frame => frame.Station == id);

        private void SetAlpha(float a)
        {
            var backdrop = _component.Container.Backdrop;
            var c = backdrop.color;
            c.a = a;
            backdrop.color = c;
        }
    }
}
