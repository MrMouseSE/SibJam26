using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using AnimationDescriptionsScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts
{
    public class CompleteBoilingMechanic
    {
        public CompleteBoilingComponent Component;
        private readonly AnimationsDescription _animations;

        public CompleteBoilingMechanic(CompleteBoilingComponent component, AnimationsDescription animations)
        {
            Component = component;
            _animations = animations;
        }

        public void SetButtonContainer(BoilButtonContainer buttonContainer)
        {
            buttonContainer.ButtonTooltipContainer.AppearAnimation.SetForceState(true);
            Component.CompleteBoilingButtonContainer = buttonContainer;
            Component.CompleteBoilingButtonContainer.OnButtonPressed += OnButtonClicked;
            Component.CompleteBoilingButtonContainer.ButtonActivateAnimations.SetForceState(true);
        }

        public void PlayTooltip()
        {
            var cont = Component.CompleteBoilingButtonContainer.ButtonTooltipContainer;
            float duration = _animations.ButtonTooltipAnimationDuration;
            UniTaskAnimationLazyObject animObj = new(cont.AppearAnimation, ref cont.CancelToken, duration, true);
            animObj.Play().Forget();
        }

        public void Complete()
        {
            Component.IsBoilingComplete = false;
            float duration = _animations.ClickAnimationsDuration;
            Component.CompleteBoilingButtonContainer.SetActive(false, duration);
        }

        private void OnButtonClicked()
        {
            Component.IsBoilingComplete = true;
        }

        public void Dispose()
        {
            Component.CompleteBoilingButtonContainer.OnButtonPressed -= OnButtonClicked;
        }
    }
}
