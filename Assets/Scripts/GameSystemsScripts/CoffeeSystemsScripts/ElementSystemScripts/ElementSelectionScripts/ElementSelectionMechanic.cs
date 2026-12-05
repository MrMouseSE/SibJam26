using AnimationDescriptionsScripts;
using SoundsComponentsScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementSelectionScripts
{
    public class ElementSelectionMechanic : IGameMechanic
    {
        public ElementSelectionComponent Component;
        private readonly AnimationsDescription _animations;

        public ElementSelectionMechanic(ElementSelectionComponent component, AnimationsDescription animations)
        {
            Component = component;
            _animations = animations;
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (Component.CurrentTouchedContainer == null) return;
            var container = Component.CurrentTouchedContainer;
            container.SoundContainer.Play(SoundType.ActionSound);
            float duration = _animations.ElementsAnimationDescription.ElementSelectionAnimationDuration;
            UniTaskAnimationLazyObject animObj = new(container.ElementSelectAnimation,
                ref container.CancelToken, duration, !container.IsSelected);
            animObj.Play().Forget();
            container.IsSelected = !container.IsSelected;
        }

        public void DisposeMechanic()
        {
        }
    }
}
