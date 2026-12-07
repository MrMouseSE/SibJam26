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

        /// <summary>Glide in to the close-up of the station (it must have a frame).</summary>
        public async UniTask Enter(StationId id, CancellationToken ct)
        {
            var frame = Find(id);
            var root = _camera.CurrentCameraHolder.CameraRoot;
            if (!_component.IsFocused) _component.Home = root.position;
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
            while (t < seconds)
            {
                t += await _clock.NextFrame(ct);
                var k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / seconds));
                root.position = Vector3.Lerp(from, to, k);
                SetAlpha(Mathf.Lerp(alphaFrom, alphaTo, k));
            }
            root.position = to;
            SetAlpha(alphaTo);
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
