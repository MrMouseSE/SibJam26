using AnimationDescriptionsScripts;
using TweenScripts;

namespace GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts
{
    public class InterfaceScoreMechanic
    {
        public InterfaceScoreComponent Component;
        private readonly AnimationsDescription _animations;

        public InterfaceScoreMechanic(InterfaceScoreComponent component, AnimationsDescription animations)
        {
            Component = component;
            _animations = animations;
        }

        public void SetContainer(InterfaceScoreContainer c)
        {
            Component.Container = c;
            c.MaximumScoreText.ScoreText.text = string.Empty;
            c.PreviousScoreText.ScoreText.text = string.Empty;
            // old ingredient panel, removed when the counter scene is rebuilt
            foreach (var e in c.CurrentElements) e.gameObject.SetActive(false);
        }

        /// <summary>Animates the required score to the buyout price of the current place.</summary>
        public void ShowPlace(int buyoutPrice)
        {
            var containerRequireScore = Component.Container.RequireScore;
            containerRequireScore.SetScoreToAnimation(buyoutPrice);
            UniTaskAnimationLazyObject animObj = new(containerRequireScore.ScoreAnimation,
                ref containerRequireScore.CancToken, _animations.ScoreAnimationDuration, true);
            animObj.Play().Forget();
        }

        /// <summary>Interim view until the counter UI: required = buyout price, maximum = wallet, previous = last receipt.</summary>
        public void ShowWallet(int wallet, float lastReceipt, float duration)
        {
            var container = Component.Container;
            container.MaximumScoreText.SetScoreToAnimation(wallet);
            UniTaskAnimationLazyObject animMaxObj = new(container.MaximumScoreText.ScoreAnimation,
                ref container.MaximumScoreText.CancToken, duration, true);
            animMaxObj.Play().Forget();
            container.PreviousScoreText.SetScoreToAnimation(lastReceipt);
            UniTaskAnimationLazyObject animObj = new(container.PreviousScoreText.ScoreAnimation,
                ref container.PreviousScoreText.CancToken, duration, true);
            animObj.Play().Forget();
        }
    }
}
