using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementSelectionScripts;
using GameSystemsScripts.GameInputScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts
{
    public class FillRecipeMechanic
    {
        public FillRecipeComponent Component;
        private readonly ElementSelectionComponent _elementSelection;
        private readonly GameInputComponent _input;

        public FillRecipeMechanic(FillRecipeComponent component, ElementSelectionComponent elementSelection,
            GameInputComponent input)
        {
            Component = component;
            _elementSelection = elementSelection;
            _input = input;
        }

        public void Tick()
        {
            if (!_input.MouseWasPressedThisFrame) return;
            if (_elementSelection.CurrentTouchedContainer == null) return;
            if (Component.RecipeContainers.Contains(_elementSelection.CurrentTouchedContainer))
            {
                Component.RecipeContainers.Remove(_elementSelection.CurrentTouchedContainer);
            }
            else
            {
                Component.RecipeContainers.Add(_elementSelection.CurrentTouchedContainer);
            }
        }
    }
}
