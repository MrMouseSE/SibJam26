using System.Linq;
using AnimationDescriptionsScripts;
using CoffeeScripts.ElementsInventoryScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using SupportScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsRedrawScripts
{
    public class ElementsRedrawMechanic
    {
        public ElementsRedrawComponent Component;
        private readonly ElementsHandComponent _hand;
        private readonly ElementsDrawComponent _draw;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly AnimationsDescription _animations;

        public ElementsRedrawMechanic(ElementsRedrawComponent component, ElementsHandComponent hand,
            ElementsDrawComponent draw, FillRecipeComponent fillRecipe, AnimationsDescription animations)
        {
            Component = component;
            _hand = hand;
            _draw = draw;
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

        public void Tick()
        {
            if (!Component.IsRedrawButtonPressed) return;
            Component.IsRedrawButtonPressed = false; // a press with nothing selected is consumed, not postponed (bug #6)
            if (_fillRecipe.RecipeContainers.Count == 0) return;
            _hand.UnusedSwaps ++;
            if (_hand.UnusedSwaps == _hand.CurrentSwapCount)
            {
                var tooltipContainer = Component.RedrawButtonContainer.ButtonTooltipContainer;
                UniTaskAnimationLazyObject animTooltipObj = new(tooltipContainer.AppearAnimation, ref tooltipContainer.CancelToken,
                    _animations.ButtonTooltipAnimationDuration,true);
                animTooltipObj.Play().Forget();
                Component.RedrawButtonContainer.SetActive(false, _animations.ActivateAnimationDuration);
            }
            var inHand = _draw.DrawedElements
                .Where(x => !_fillRecipe.RecipeContainers.Contains(x))
                .Select(x => x.ElementName)
                .ToList();
            foreach (var recipeContainer in _fillRecipe.RecipeContainers)
            {
                string elementName = ElementDeck.PickAvailable(ElementsStaticInventory.CurrentAvailableElements, inHand);
                inHand.Add(elementName);
                StaticElementFactory.SetValuesToContainer(recipeContainer,
                    StaticElementFactory.CoffeeDescription.GetElementDescription(elementName));
                float duration = _animations.ElementsAnimationDescription.ElementSelectionAnimationDuration;
                UniTaskAnimationLazyObject animObj = new(recipeContainer.ElementSelectAnimation, ref recipeContainer.CancelToken,
                    duration, !recipeContainer.IsSelected);
                animObj.Play().Forget();
                recipeContainer.IsSelected = false;
            }
            _fillRecipe.RecipeContainers.Clear();
        }
    }
}
