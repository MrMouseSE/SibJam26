namespace GameSystemsScripts.CameraSystem
{
    public class GameCameraMechanic
    {
        public GameCameraComponent Component;

        public GameCameraMechanic(GameCameraComponent component)
        {
            Component = component;
        }

        public void Tick(float deltaTime)
        {
            Component.CurrentCamera.CameraTransform.position = Component.CurrentCameraHolder.CameraRoot.position;
            Component.CurrentCamera.CameraTransform.rotation = Component.CurrentCameraHolder.CameraRoot.rotation;
        }
    }
}
