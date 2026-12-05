using AnimationDescriptionsScripts;
using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using GameSystemsScripts.GameStateScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts
{
    public class CompleteBoilingMechanic : IGameMechanic
    {
        public CompleteBoilingComponent Component;
        private readonly AnimationsDescription _animations;
        private readonly GameStateMechanic _gameState;

        public CompleteBoilingMechanic(CompleteBoilingComponent component, AnimationsDescription animations, GameStateMechanic gameState)
        {
            Component = component;
            _animations = animations;
            _gameState = gameState;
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

        public void UpdateMechanic(float deltaTime)
        {
            if (!Component.IsBoilingComplete) return;
            Component.IsBoilingComplete = false;
            float duration = _animations.ClickAnimationsDuration;
            Component.CompleteBoilingButtonContainer.SetActive(false, duration);
            _gameState.ChangeState(GameStates.CalculateValue);
        }

        private void OnButtonClicked()
        {
            Component.IsBoilingComplete = true;
        }

        public void DisposeMechanic()
        {
            Component.CompleteBoilingButtonContainer.OnButtonPressed -= OnButtonClicked;
        }
    }
}
