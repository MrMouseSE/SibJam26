using AnimationDescriptionsScripts;
using CoffeeScripts;
using CoffeeScripts.ElementsInventoryScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;
using TweenScripts;
using UnityEngine;

namespace GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts
{
    public class InterfaceScoreMechanic
    {
        private const string MaxScoreKey = "MaxScore";

        public InterfaceScoreComponent Component;
        private readonly LevelHandlerComponent _levelHandler;
        private readonly CoffeeDescription _coffee;
        private readonly AnimationsDescription _animations;

        public InterfaceScoreMechanic(InterfaceScoreComponent component, LevelHandlerComponent levelHandler,
            CoffeeDescription coffee, AnimationsDescription animations)
        {
            Component = component;
            _levelHandler = levelHandler;
            _coffee = coffee;
            _animations = animations;
        }

        public void SetContainer(InterfaceScoreContainer interfaceScoreContainer)
        {
            Component.Container = interfaceScoreContainer;
            var maxScoreText = Component.Container.MaximumScoreText;
            Component.MaximumReachedScore = PlayerPrefs.GetFloat(MaxScoreKey, 0f);
            maxScoreText.CurrentValue = Component.MaximumReachedScore; // the next score animation starts from the saved value
            // "0" is the format CountTweenAnimation uses for score texts
            maxScoreText.ScoreText.text = Component.MaximumReachedScore > 0f
                ? Component.MaximumReachedScore.ToString("0")
                : string.Empty;
            Component.Container.PreviousScoreText.ScoreText.text = string.Empty; // previous score is per launch
            ShowRequiredScore();
        }

        public void ShowRequiredScore()
        {
            var score =
                _levelHandler.DaysDescription.DaysAchievementsDescriptions[_levelHandler.Day].
                    LevelsAchievements[_levelHandler.Level].LevelScoreToAchieve;
            var containerRequireScore = Component.Container.RequireScore;
            containerRequireScore.SetScoreToAnimation(score);
            UniTaskAnimationLazyObject animMaxObj = new(containerRequireScore.ScoreAnimation,
                ref containerRequireScore.CancToken, _animations.ScoreAnimationDuration, true);
            animMaxObj.Play().Forget();
        }

        public void UpdateScore(float resultValue, float duration)
        {
            var container = Component.Container;
            if (Component.MaximumReachedScore < resultValue)
            {
                Component.MaximumReachedScore = resultValue;
                PlayerPrefs.SetFloat(MaxScoreKey, resultValue);
                PlayerPrefs.Save();
                container.MaximumScoreText.SetScoreToAnimation(resultValue);
                UniTaskAnimationLazyObject animMaxObj = new(container.MaximumScoreText.ScoreAnimation,
                    ref container.MaximumScoreText.CancToken, duration, true);
                animMaxObj.Play().Forget();
            }
            Component.PreviousReachedScore = Component.CurrentReachedScore;
            Component.CurrentReachedScore = resultValue;
            container.PreviousScoreText.SetScoreToAnimation(resultValue);
            UniTaskAnimationLazyObject animObj = new(container.PreviousScoreText.ScoreAnimation,
                ref container.PreviousScoreText.CancToken, duration, true);
            animObj.Play().Forget();
        }

        public void Tick(float deltaTime)
        {
            int index = 0;
            foreach (var element in ElementsStaticInventory.CurrentAvailableElements)
            {
                var elementContainer = Component.Container.CurrentElements[index];
                elementContainer.ElementRenderer.enabled = element.Value > 0;
                var emenetDesc = _coffee.Elements.Find(x=>x.ElementName == element.Key);
                elementContainer.ElementSprite = emenetDesc.Sprite;
                elementContainer.ElementRenderer.sprite = emenetDesc.Sprite;
                elementContainer.CountText.enabled = element.Value > 0;
                elementContainer.CountText.text = element.Value.ToString();
                elementContainer.BackRenderer.enabled = element.Value > 0;
                elementContainer.BackRenderer.color = emenetDesc.BackColor;
                index++;
            }
        }
    }
}
