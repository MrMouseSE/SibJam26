using CameraScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.CameraSystem
{
    public class GameCameraSystem : IGameSystem
    {
        public GameCameraMechanic Mechanic;
        public GameCameraComponent Component;

        public GameCameraSystem(GameCameraMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (!Component.IsCameraUpdating) return;
            Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
            Mechanic.DisposeMechanic();
        }
    }
}