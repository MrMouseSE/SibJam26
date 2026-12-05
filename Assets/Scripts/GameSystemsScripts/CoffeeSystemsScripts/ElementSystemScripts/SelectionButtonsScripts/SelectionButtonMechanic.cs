using AnimationDescriptionsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.SelectionButtonsScripts
{
    public class SelectionButtonMechanic : IGameMechanic
    {
        public SelectionButtonComponent Component;
        private readonly AnimationsDescription _animations;

        public SelectionButtonMechanic(SelectionButtonComponent component, AnimationsDescription animations)
        {
            Component = component;
            _animations = animations;
        }

        public void SetButtonsContainers(GameButtonContainer complete, GameButtonContainer redraw)
        {
            complete.ButtonTooltipContainer.AppearAnimation.SetForceState(true);
            redraw.ButtonTooltipContainer.AppearAnimation.SetForceState(true);
            Component.CompleteButton = complete;
            Component.RedrawButton = redraw;
            Component.CompleteButton.HoverAnimationDuration = _animations.HoverAnimationDuration;
            Component.CompleteButton.ClickAnimationDuration = _animations.ClickAnimationsDuration;
            Component.RedrawButton.HoverAnimationDuration = _animations.HoverAnimationDuration;
            Component.RedrawButton.ClickAnimationDuration = _animations.ClickAnimationsDuration;
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (!Component.IsSelectionStateStartedThisFrame) return;
            Component.IsSelectionStateStartedThisFrame = false;
            Component.CompleteButton.SetActive(true, _animations.ActivateAnimationDuration);
            Component.RedrawButton.SetActive(true, _animations.ActivateAnimationDuration);
        }

        public void DisposeMechanic()
        {
        }
    }
}
