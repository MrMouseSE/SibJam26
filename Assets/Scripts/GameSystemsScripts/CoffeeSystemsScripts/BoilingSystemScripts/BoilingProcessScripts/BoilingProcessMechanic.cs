using System.Threading;
using AnimationDescriptionsScripts;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts;
using SoundsComponentsScripts;
using UnityEngine;

namespace GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts
{
    public class BoilingProcessMechanic
    {
        public BoilingProcessComponent Component;
        private readonly CompleteBoilingComponent _completeBoiling;
        private readonly GameCameraMechanic _camera;
        private readonly AnimationsDescription _animations;
        private readonly FrameClock _clock;

        public BoilingProcessMechanic(BoilingProcessComponent component, CompleteBoilingComponent completeBoiling,
            GameCameraMechanic camera, AnimationsDescription animations, FrameClock clock)
        {
            Component = component;
            _completeBoiling = completeBoiling;
            _camera = camera;
            _animations = animations;
            _clock = clock;
        }

        public void SetButtonContainer(BoilCoffeeContainer container)
        {
            Component.Container = container;
            Component.Container.ProcessBoilTweenGroup.Duration = Component.BoilDescription.BoilProcessAnimationDuration;
        }

        /// <summary>
        /// Runs the boiling minigame until the button is pressed or the coffee overboils;
        /// result is in Component.BoilMultiplier.
        /// </summary>
        public async UniTask Boil(CancellationToken ct)
        {
            _completeBoiling.IsBoilingComplete = false; // presses before the boiling started don't count (bug #10)
            while (true)
            {
                var deltaTime = await _clock.NextFrame(ct);
                if (Tick(deltaTime)) return;
            }
        }

        private bool Tick(float deltaTime)
        {
            var boilingDescription = _animations.Boil;
            var container = Component.Container;
            if (Component.BoilValue > boilingDescription.BoilExtreemeValue)
            {
                _completeBoiling.IsBoilingComplete = true;
                Component.BoilValue = 0f;
            }
            if (_completeBoiling.IsBoilingComplete)
            {
                container.ProcessCancellationToken.Cancel();
                container.IndicatorDisplaySpriteRenderer.color = Color.white;
                container.IndicatorArrowSpriteRenderer.color = Color.white;
                container.IndicatorArrowTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
                container.IndicatorShakeTweenGroup.AnimateByUpdate = false;
                container.ProcessBoilTweenGroup.AnimateByUpdate = false;
                container.SoundContainer.Play(SoundType.DeathSound);
                _completeBoiling.CompleteBoilingButtonContainer.ExtremeButtonSprite.color = new Color(1f, 1f, 1f, 0f);
                _camera.AnimateCameraMovement(container.BoildFocusCameraPoint, container.NormalCameraPoint, _animations.Camera);
                var normalizeBoilValue = Component.BoilValue/ boilingDescription.BoilExtreemeValue;
                Component.BoilMultiplier = (boilingDescription.BoilMultiplyerCurve.Evaluate(normalizeBoilValue) + 1) * boilingDescription.MultValue;
                Component.BoilValue = 0f;
                return true;
            }
            if (!container.SoundContainer.IsPlaing)
            {
                container.SoundContainer.IsPlaing = true;
                PlayActionSound(container.SoundContainer).Forget();
            }
            Component.BoilingTime += deltaTime;
            Component.BoilValue += deltaTime * Random.Range(boilingDescription.BoilAddRangeMultiplier.x, boilingDescription.BoilAddRangeMultiplier.y);
            SetIndicatorValues(boilingDescription, _completeBoiling.CompleteBoilingButtonContainer.ExtremeButtonSprite);
            return false;
        }

        private async UniTaskVoid PlayActionSound(SoundContainer container)
        {
            var musicClip = container.ActionClips[Random.Range(0, container.ActionClips.Length)];
            var length = musicClip.Sound.length;
            container.CancelToken.Cancel();
            container.CancelToken = new CancellationTokenSource();
            container.Play(SoundType.ActionSound);
            await UniTask.WaitForSeconds(length, cancellationToken: container.CancelToken.Token);
            container.IsPlaing = false;
        }

        private void SetIndicatorValues(BoilDescription description, SpriteRenderer extremeButtonSprite)
        {
            var container = Component.Container;
            var normalizeBoilValue = Component.BoilValue / description.BoilExtreemeValue;
            var currentColor = Color.Lerp(description.NormalColor, description.ExtreemeColor, normalizeBoilValue);
            container.IndicatorDisplaySpriteRenderer.color = currentColor;
            container.IndicatorArrowSpriteRenderer.color = currentColor;
            var currentAngle = Vector3.Lerp(Vector3.zero, description.ArrowExtreemeAngle, normalizeBoilValue);
            container.IndicatorArrowTransform.localRotation = Quaternion.Euler(currentAngle);
            extremeButtonSprite.color = new Color(1f, 1f, 1f, normalizeBoilValue);
        }
    }
}
