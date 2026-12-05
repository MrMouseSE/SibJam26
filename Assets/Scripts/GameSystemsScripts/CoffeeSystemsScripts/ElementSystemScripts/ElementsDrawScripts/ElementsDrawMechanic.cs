using System.Threading;
using AnimationDescriptionsScripts;
using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.SelectionButtonsScripts;
using GameSystemsScripts.GameStateScripts;
using SupportScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts
{
    public class ElementsDrawMechanic : IGameMechanic
    {
        public ElementsDrawComponent Component;
        private readonly ElementsHandComponent _hand;
        private readonly SelectionButtonComponent _selectionButtons;
        private readonly AnimationsDescription _animations;
        private readonly GameStateMechanic _gameState;

        public ElementsDrawMechanic(ElementsDrawComponent component, ElementsHandComponent hand,
            SelectionButtonComponent selectionButtons, AnimationsDescription animations, GameStateMechanic gameState)
        {
            Component = component;
            _hand = hand;
            _selectionButtons = selectionButtons;
            _animations = animations;
            _gameState = gameState;
        }

        public void UpdateMechanic(float deltaTime)
        {
            int currentElementToDrawCount = _hand.CurrentHandSlotCapacity;
            Component.DrawedElements.Clear();
            for (var index = 0; index < Component.Container.ElementContainers.Count; index++)
            {
                var container = Component.Container.ElementContainers[index];
                bool isUsed = index < currentElementToDrawCount;
                container.ElementSelectAnimation.SetForceState(true);
                container.ElementDisappearAnimation.SetForceState(isUsed);
                var color = container.BackSpriteRenderer.color;
                color.a = isUsed ? 1f : 0f;
                container.BackSpriteRenderer.color = color;
                container.IsSelected = false;
                container.IsUsedInGame = isUsed;
                container.ElementCollider.enabled = isUsed;
                container.AnimationsDescription = _animations;
                StaticElementFactory.SetValuesToContainer(container);
                if (isUsed)
                    Component.DrawedElements.Add(container);
            }
            Component.Container.AppearAnimation.SetForceState(true);
            CancellationTokenSource cts = new CancellationTokenSource();
            UniTaskAnimationLazyObject animObj = new (Component.Container.AppearAnimation, ref cts,
                _animations.ElementsAnimationDescription.ElementDrawAnimationDuration, true);
            animObj.Play().Forget();
            animObj.AnimationCompleted += OnDrawAnimationFinished;
            _selectionButtons.IsSelectionStateStartedThisFrame = true;
            _gameState.ChangeState(GameStates.AwaitAnimation);
        }

        public void OnDrawAnimationFinished(UniTaskAnimationLazyObject animationObject)
        {
            animationObject.AnimationCompleted -= OnDrawAnimationFinished;
            _gameState.ChangeState(GameStates.SelectElements);
        }

        public void DisposeMechanic()
        {
        }
    }
}
