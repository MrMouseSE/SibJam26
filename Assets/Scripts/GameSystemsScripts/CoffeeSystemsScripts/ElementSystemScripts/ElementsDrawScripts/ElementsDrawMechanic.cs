using System.Threading;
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
            await animObj.PlayAsync();
        }
    }
}
