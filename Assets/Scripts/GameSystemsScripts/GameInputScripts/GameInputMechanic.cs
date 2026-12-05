using GameSystemsScripts.CameraSystem;
using SupportScripts;
using UnityEngine.InputSystem;

namespace GameSystemsScripts.GameInputScripts
{
    public class GameInputMechanic : IGameMechanic
    {
        public GameInputComponent Component;
        private readonly GameCameraComponent _camera;

        public GameInputMechanic(GameInputComponent component, GameCameraComponent camera)
        {
            Component = component;
            _camera = camera;
        }

        public void UpdateMechanic(float deltaTime)
        {
            Component.MouseWasPressedThisFrame = Mouse.current.leftButton.wasPressedThisFrame;
            if (Component.MouseWasPressedThisFrame)
            {
                Component.MousePressedPosition = Mouse.current.position.ReadValue();
                Component.MousePressedHitColliders = StaticSupportMethods.GetAllCollidersFromMouseCast(
                    _camera.CurrentCamera.CameraObject, Component.MousePressedPosition);
            }

            Component.MouseWasReleasedThisFrame = Mouse.current.rightButton.wasPressedThisFrame;
            if (Component.MouseWasReleasedThisFrame)
            {
                Component.MouseReleasedPosition = Mouse.current.position.ReadValue();
                Component.MousePressedHitColliders = StaticSupportMethods.GetAllCollidersFromMouseCast(
                    _camera.CurrentCamera.CameraObject, Component.MousePressedPosition);
            }
        }

        public void DisposeMechanic()
        {
        }
    }
}
