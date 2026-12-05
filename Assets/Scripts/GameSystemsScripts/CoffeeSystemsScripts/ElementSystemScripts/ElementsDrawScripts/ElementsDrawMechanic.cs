using System;
using System.Collections.Generic;
using System.Threading;
using CoffeeScripts.ElementsInventoryScripts;
using Cysharp.Threading.Tasks;
using AnimationDescriptionsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using SupportScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts
{
    public class ElementsDrawMechanic
    {
        public ElementsDrawComponent Component;
        private readonly ElementsHandComponent _hand;
        private readonly AnimationsDescription _animations;

        public ElementsDrawMechanic(ElementsDrawComponent component, ElementsHandComponent hand,
            AnimationsDescription animations)
        {
            Component = component;
            _hand = hand;
            _animations = animations;
        }

        public async UniTask Draw()
        {
            var inventory = ElementsStaticInventory.CurrentAvailableElements;
            int currentElementToDrawCount = Math.Min(_hand.CurrentHandSlotCapacity, ElementDeck.CountAvailable(inventory));
            var dealtSoFar = new List<string>();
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
                if (isUsed)
                {
                    string elementName = ElementDeck.PickAvailable(inventory, dealtSoFar);
                    dealtSoFar.Add(elementName);
                    StaticElementFactory.SetValuesToContainer(container,
                        StaticElementFactory.CoffeeDescription.GetElementDescription(elementName));
                    Component.DrawedElements.Add(container);
                }
            }
            Component.Container.AppearAnimation.SetForceState(true);
            CancellationTokenSource cts = new CancellationTokenSource();
            UniTaskAnimationLazyObject animObj = new (Component.Container.AppearAnimation, ref cts,
                _animations.ElementsAnimationDescription.ElementDrawAnimationDuration, true);
            await animObj.PlayAsync();
        }
    }
}
