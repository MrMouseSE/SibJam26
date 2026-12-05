using AnimationDescriptionsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using SupportScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsRedrawScripts
{
    public class ElementsRedrawMechanic : IGameMechanic
    {
        public ElementsRedrawComponent Component;
        private readonly ElementsHandComponent _hand;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly AnimationsDescription _animations;

        public ElementsRedrawMechanic(ElementsRedrawComponent component, ElementsHandComponent hand,
            FillRecipeComponent fillRecipe, AnimationsDescription animations)
        {
            Component = component;
            _hand = hand;
            _fillRecipe = fillRecipe;
            _animations = animations;
        }

        public void SetButtonContainer(GameButtonContainer buttonContainer)
        {
            Component.RedrawButtonContainer = buttonContainer;
            Component.RedrawButtonContainer.OnButtonPressed += RedrawButtonPushed;
            Component.RedrawButtonContainer.HoverAnimationDuration = _animations.HoverAnimationDuration;
            Component.RedrawButtonContainer.ClickAnimationDuration = _animations.ClickAnimationsDuration;
        }

        private void RedrawButtonPushed()
        {
            Component.IsRedrawButtonPressed = true;
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (!Component.IsRedrawButtonPressed) return;
            if (_fillRecipe.RecipeContainers.Count == 0) return;
            Component.IsRedrawButtonPressed = false;
            _hand.UnusedSwaps ++;
            if (_hand.UnusedSwaps == _hand.CurrentSwapCount)
            {
                var tooltipContainer = Component.RedrawButtonContainer.ButtonTooltipContainer;
                UniTaskAnimationLazyObject animTooltipObj = new(tooltipContainer.AppearAnimation, ref tooltipContainer.CancelToken,
                    _animations.ButtonTooltipAnimationDuration,true);
                animTooltipObj.Play().Forget();
                Component.RedrawButtonContainer.SetActive(false, _animations.ActivateAnimationDuration);
            }
            foreach (var recipeContainer in _fillRecipe.RecipeContainers)
            {
                StaticElementFactory.SetValuesToContainer(recipeContainer);
                float duration = _animations.ElementsAnimationDescription.ElementSelectionAnimationDuration;
                UniTaskAnimationLazyObject animObj = new(recipeContainer.ElementSelectAnimation, ref recipeContainer.CancelToken,
                    duration, !recipeContainer.IsSelected);
                animObj.Play().Forget();
                recipeContainer.IsSelected = false;
            }
            _fillRecipe.RecipeContainers.Clear();
        }

        public void DisposeMechanic()
        {
        }
    }
}
