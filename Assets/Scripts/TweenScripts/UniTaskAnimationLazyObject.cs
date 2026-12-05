using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TweenScripts
{
    public class UniTaskAnimationLazyObject
    {
        private readonly TweenAnimation _tweenAnimation;
        private readonly CancellationTokenSource _tokenSourceSource;
        private readonly float _time;
        private readonly bool _isForward;
        
        public UniTaskAnimationLazyObject(TweenAnimation tweenAnimation, ref CancellationTokenSource tokenSource, float time, bool isForward)
        {
            _tweenAnimation = tweenAnimation;
            tokenSource?.Cancel();
            tokenSource = new CancellationTokenSource();
            _tokenSourceSource = tokenSource;
            _time = time;
            _isForward = isForward;
        }
        
        /// <summary>Starts the animation without waiting. Completion is observed only by awaiting
        /// <see cref="PlayAsync"/> (bug #7).</summary>
        public UniTaskVoid Play(bool isForwardOverride = false)
        {
            PlayAsync(isForwardOverride).Forget();
            return default;
        }

        public async UniTask PlayAsync(bool isForwardOverride = false)
        {
            float animationTime = _time;
            isForwardOverride = !isForwardOverride && _isForward;
            float baseValue = isForwardOverride ? 1f : 0;
            float mult = isForwardOverride ? -1f : 1f;
            
            while (animationTime > 0f)
            {
                animationTime -= Time.deltaTime;
                float evaluateTime = baseValue + mult * animationTime / _time;
                
                _tweenAnimation.Evaluate(evaluateTime);
                await UniTask.Yield(cancellationToken: _tokenSourceSource.Token, true);
            }
        }
    }
}