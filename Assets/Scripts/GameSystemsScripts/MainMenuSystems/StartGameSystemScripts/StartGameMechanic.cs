using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using GameScripts;
using GameStartupScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.GameStateScripts;
using MainMenuScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.MainMenuSystems.StartGameSystemScripts
{
    public class StartGameMechanic
    {
        public StartGameComponent Component;
        private readonly GameCameraComponent _camera;
        private readonly FrameClock _clock;

        public StartGameMechanic(StartGameComponent component, GameCameraComponent camera, FrameClock clock)
        {
            Component = component;
            _camera = camera;
            _clock = clock;
        }

        /// <summary>Called by the main menu scene container once its button exists.</summary>
        public void SetButtonContainer(MenuButtonContainer container)
        {
            Component.ButtonContainer = container;
            Component.ButtonContainer.OnButtonPushed += StartGameButtonPushed;
        }

        private void StartGameButtonPushed()
        {
            Component.IsStartGameButtonPushed = true;
        }

        public async UniTask WaitStartPressed(CancellationToken ct)
        {
            while (!Component.IsStartGameButtonPushed) await _clock.NextFrame(ct);
        }

        public void EnterGame()
        {
            var root = SceneLoadingHandler.SetSceneActive(SceneNamesConst.GameScene);
            _camera.CurrentCameraHolder = root.GetCameraHolder();
            _camera.IsCameraUpdating = true;
        }

        public void Dispose()
        {
            Component.ButtonContainer.OnButtonPushed -= StartGameButtonPushed;
        }
    }
}
