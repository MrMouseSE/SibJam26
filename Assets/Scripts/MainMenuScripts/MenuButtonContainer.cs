using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SoundsComponentsScripts;
using TweenScripts;
using UnityEngine;

namespace MainMenuScripts
{
    public class MenuButtonContainer : MonoBehaviour
    {
        public float IdleAnimationTime;
        public TweenGroupAnimation AnimationIdleGroup;
        public float PushAnimationTime;
        public TweenGroupAnimation AnimationPushGroup;

        [Space] public AudioContainer ButtonSounds;

        public Action OnButtonPushed;

        private bool _isButtonPushed;

        private CancellationTokenSource _animationCancellationToken = new();

        private void OnMouseEnter()
        {
            if (_isButtonPushed) return;
            ButtonSounds.Play(SoundType.ActionSound);
            var animationObject = CreateAnimation(AnimationIdleGroup, IdleAnimationTime, true);
            LoopIdleAnimationAsync(animationObject).Forget();
        }

        private void OnMouseExit()
        {
            _animationCancellationToken?.Cancel();
            AnimationIdleGroup.SetForceState(true);
        }

        private void OnMouseDown()
        {
            _isButtonPushed = true;
            ButtonSounds.Play(SoundType.AppearSound);
            CreateAnimation(AnimationPushGroup, PushAnimationTime, true).Play().Forget();
        }

        private void OnMouseUp()
        {
            _isButtonPushed = false;
            ButtonSounds.Play(SoundType.DeathSound);
            var animationObject = CreateAnimation(AnimationPushGroup, PushAnimationTime, false);
            PlayPushReleaseAsync(animationObject).Forget();
        }

        private async UniTaskVoid PlayPushReleaseAsync(UniTaskAnimationLazyObject animationObject)
        {
            await animationObject.PlayAsync();
            OnButtonPushed?.Invoke();
        }

        private UniTaskAnimationLazyObject CreateAnimation(TweenGroupAnimation animations, float time, bool isForward)
        {
            return new UniTaskAnimationLazyObject(animations, ref _animationCancellationToken, time, isForward);
        }

        private async UniTaskVoid LoopIdleAnimationAsync(UniTaskAnimationLazyObject animationObject)
        {
            while (true)
            {
                await animationObject.PlayAsync();
            }
        }
    }
}