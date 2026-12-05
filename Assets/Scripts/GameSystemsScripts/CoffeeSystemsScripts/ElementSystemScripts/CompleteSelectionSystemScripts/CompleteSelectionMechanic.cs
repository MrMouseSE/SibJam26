using System.Threading;
using Cysharp.Threading.Tasks;
using AnimationDescriptionsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.SelectionButtonsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using SoundsComponentsScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts
{
    public class CompleteSelectionMechanic
    {
        public CompleteSelectionComponent Component;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly ElementsHandComponent _hand;
        private readonly SelectionButtonComponent _selectionButtons;
        private readonly ElementsDrawComponent _draw;
        private readonly AnimationsDescription _animations;

        public CompleteSelectionMechanic(CompleteSelectionComponent component, FillRecipeComponent fillRecipe,
            ElementsHandComponent hand, SelectionButtonComponent selectionButtons, ElementsDrawComponent draw,
            AnimationsDescription animations)
        {
            Component = component;
            _fillRecipe = fillRecipe;
            _hand = hand;
            _selectionButtons = selectionButtons;
            _draw = draw;
            _animations = animations;
        }

        public void SetButtonContainer(GameButtonContainer buttonContainer)
        {
            Component.CompleteButtonContainer = buttonContainer;
            Component.CompleteButtonContainer.OnButtonPressed += OnSelectionComplete;
        }

        private void OnSelectionComplete()
        {
            Component.IsButtonPressedThisFrame = true;
        }

        public bool TryConfirm()
        {
            if (!Component.IsButtonPressedThisFrame) return false;
            if (_fillRecipe.RecipeContainers.Count < 1)
            {
                var tooltipContainer = Component.CompleteButtonContainer.ButtonTooltipContainer;
                UniTaskAnimationLazyObject animTooltipObj = new(tooltipContainer.AppearAnimation, ref tooltipContainer.CancelToken,
                    _animations.ButtonTooltipAnimationDuration,true);
                animTooltipObj.Play().Forget();
                Component.IsButtonPressedThisFrame = false;
                return false;
            }
            Component.IsButtonPressedThisFrame = false;
            return true;
        }

        public async UniTask Complete()
        {
            _hand.UnusedSwaps = 0;
            _selectionButtons.CompleteButton.SetActive(false, _animations.ActivateAnimationDuration);
            _selectionButtons.RedrawButton.SetActive(false, _animations.ActivateAnimationDuration);
            var cancelToken = new CancellationTokenSource();
            var animationObject = new UniTaskAnimationLazyObject(Component.CompleteButtonContainer.ButtonActivateAnimations,
                ref cancelToken, _animations.ActivateAnimationDuration, false);
            //TODO: FillRecipeComponent to animate Selected containers ?????? mb same animation like disappear
            foreach (var container in _draw.Container.ElementContainers)
            {
                float duration = container.IsSelected
                    ? _animations.ElementsAnimationDescription.ElementSelectedDisappearDuration :
                    _animations.ElementsAnimationDescription.ElementUnselectedDisappearDuration;
                if (container.IsUsedInGame)
                {
                    CancellationTokenSource cts = new CancellationTokenSource();
                    UniTaskAnimationLazyObject animObj = new UniTaskAnimationLazyObject(container.ElementDisappearAnimation, ref cts, duration, true);
                    animObj.Play().Forget();
                    container.SoundContainer.Play(SoundType.DeathSound);
                }
                container.ElementCollider.enabled = false;
                container.IsUsedInGame = false;
            }
            await animationObject.PlayAsync();
        }

        public void Dispose()
        {
            Component.CompleteButtonContainer.OnButtonPressed -= OnSelectionComplete;
        }
    }
}
