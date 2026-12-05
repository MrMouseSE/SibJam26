using AnimationDescriptionsScripts;
using GameScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts;
using GameSystemsScripts.GameStateScripts;
using SoundsComponentsScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.StartBoilingScripts
{
    public class StartBoilingMechanic : IGameMechanic
    {
        public StartBoilingComponent Component;
        private readonly CompleteBoilingMechanic _completeBoiling;
        private readonly BoilingProcessComponent _boilingProcess;
        private readonly GameCameraMechanic _camera;
        private readonly AnimationsDescription _animations;
        private readonly GameStateMechanic _gameState;

        public StartBoilingMechanic(StartBoilingComponent component, CompleteBoilingMechanic completeBoiling,
            BoilingProcessComponent boilingProcess, GameCameraMechanic camera, AnimationsDescription animations,
            GameStateMechanic gameState)
        {
            Component = component;
            _completeBoiling = completeBoiling;
            _boilingProcess = boilingProcess;
            _camera = camera;
            _animations = animations;
            _gameState = gameState;
        }

        public void UpdateMechanic(float deltaTime)
        {
            float duration = _animations.ClickAnimationsDuration;
            _completeBoiling.Component.CompleteBoilingButtonContainer.SetActive(true, duration);
            _completeBoiling.PlayTooltip();
            var boilCoffeeContainer = _boilingProcess.Container;
            boilCoffeeContainer.SoundContainer.Play(SoundType.AppearSound);
            boilCoffeeContainer.IndicatorShakeTweenGroup.AnimateByUpdate = true;
            boilCoffeeContainer.ProcessBoilTweenGroup.AnimateByUpdate = true;
            _camera.AnimateCameraMovement(boilCoffeeContainer.NormalCameraPoint, boilCoffeeContainer.BoildFocusCameraPoint,
                _animations.Camera);
            _gameState.ChangeState(GameStates.BoilingCoffee);
        }

        public void DisposeMechanic()
        {
        }
    }
}
