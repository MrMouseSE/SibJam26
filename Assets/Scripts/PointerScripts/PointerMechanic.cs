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

        public void Tick()
        {
            Component.Held = Component.HeldOverride ?? Mouse.current.leftButton.isPressed;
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
