using GameSystemsScripts.CameraSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointerScripts
{
    /// <summary>Mouse clicks on ClickTargets through a raycast from the current camera.</summary>
    public class PointerMechanic
    {
        public PointerComponent Component;
        private readonly GameCameraComponent _camera;

        public PointerMechanic(PointerComponent component, GameCameraComponent camera)
        {
            Component = component;
            _camera = camera;
        }

        /// <summary>CLI scripts and tests click a target without a mouse; it is seen on the next Tick.</summary>
        public void InjectClick(ClickTarget target) => Component.PendingClick = target;

        /// <summary>CLI scripts and tests hold the button without a mouse; null returns the real mouse.</summary>
        public void InjectHold(bool? held) => Component.HeldOverride = held;

        /// <summary>CLI scripts and tests place the pointer without a mouse; null returns the real mouse.</summary>
        public void InjectViewport(Vector2? viewport) => Component.ViewportOverride = viewport;

        /// <summary>
        /// The target under the pointer now (the real mouse or InjectViewport), or null. Asked on demand by a view that shows
        /// hover (the shop tooltip), so nothing raycasts every frame and the answer is never a frame old.
        /// </summary>
        public ClickTarget HoveredTarget()
        {
            var ray = _camera.CurrentCamera.CameraObject.ViewportPointToRay(Component.Viewport);
            return Physics.Raycast(ray, out var hit, 100f) ? hit.collider.GetComponent<ClickTarget>() : null;
        }

        public void Tick()
        {
            Component.Held = Component.HeldOverride ?? Mouse.current.leftButton.isPressed;
            Component.Viewport = Component.ViewportOverride ??
                                 Mouse.current.position.ReadValue() / new Vector2(Screen.width, Screen.height);
            Component.Clicked = null; // a click lives exactly one frame (audit: stale data between frames)
            if (Component.PendingClick != null)
            {
                Component.Clicked = Component.PendingClick;
                Component.PendingClick = null;
                return;
            }

            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            var ray = _camera.CurrentCamera.CameraObject.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out var hit, 100f)) Component.Clicked = hit.collider.GetComponent<ClickTarget>();
        }
    }
}
