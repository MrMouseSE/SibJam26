using GameScripts;
using GameStartupScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.GameStateScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.MainMenuSystems.StartGameSystemScripts
{
    public class StartGameMechanic : IGameMechanic
    {
        public StartGameComponent Component;
        private readonly GameCameraComponent _camera;
        private readonly GameStateMechanic _gameState;

        public StartGameMechanic(StartGameComponent component, GameCameraComponent camera, GameStateMechanic gameState)
        {
            Component = component;
            _camera = camera;
            _gameState = gameState;
            Component.ButtonContainer.OnButtonPushed += StartGameButtonPushed;
        }

        private void StartGameButtonPushed()
        {
            Component.IsStartGameButtonPushed = true;
        }

        public void UpdateMechanic(float deltaTime)
        {
            var root = SceneLoadingHandler.SetSceneActive(SceneNamesConst.GameScene);
            _camera.CurrentCameraHolder = root.GetCameraHolder();
            _camera.IsCameraUpdating = true;
            _gameState.ChangeState(GameStates.DrawElements);
        }

        public void DisposeMechanic()
        {
            Component.ButtonContainer.OnButtonPushed -= StartGameButtonPushed;
        }
    }
}
