using AnimationDescriptionsScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts;
using SoundsComponentsScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.StartBoilingScripts
{
    public class StartBoilingMechanic
    {
        public StartBoilingComponent Component;
        private readonly CompleteBoilingMechanic _completeBoiling;
        private readonly BoilingProcessComponent _boilingProcess;
        private readonly GameCameraMechanic _camera;
        private readonly AnimationsDescription _animations;

        public StartBoilingMechanic(StartBoilingComponent component, CompleteBoilingMechanic completeBoiling,
            BoilingProcessComponent boilingProcess, GameCameraMechanic camera, AnimationsDescription animations)
        {
            Component = component;
            _completeBoiling = completeBoiling;
            _boilingProcess = boilingProcess;
            _camera = camera;
            _animations = animations;
        }

        public void Begin()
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
        }
    }
}
