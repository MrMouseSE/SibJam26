using AnimationDescriptionsScripts;
using CoffeeScripts;
using GameSystemsScripts.GameInputScripts;
using SoundsComponentsScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementSelectionScripts
{
    public class ElementSelectionMechanic
    {
        public ElementSelectionComponent Component;
        private readonly AnimationsDescription _animations;
        private readonly GameInputComponent _input;

        public ElementSelectionMechanic(ElementSelectionComponent component, AnimationsDescription animations,
            GameInputComponent input)
        {
            Component = component;
            _animations = animations;
            _input = input;
        }

        public void Tick()
        {
            Component.CurrentTouchedContainer = null; // only a click in this frame selects (bug #9)
            if (!_input.MouseWasPressedThisFrame) return;
            if (_input.MousePressedHitColliders.Count == 0) return;
            Component.CurrentTouchedContainer = _input.MousePressedHitColliders[0].GetComponent<ElementContainer>();
            if (Component.CurrentTouchedContainer == null) return;
            var container = Component.CurrentTouchedContainer;
            container.SoundContainer.Play(SoundType.ActionSound);
            float duration = _animations.ElementsAnimationDescription.ElementSelectionAnimationDuration;
            UniTaskAnimationLazyObject animObj = new(container.ElementSelectAnimation,
                ref container.CancelToken, duration, !container.IsSelected);
            animObj.Play().Forget();
            container.IsSelected = !container.IsSelected;
        }
    }
}
